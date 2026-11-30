using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using QRCoder;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public class SecurityOptions
{
    public const string Section = "Security";

    /// <summary>Si es verdadero, un administrador sin MFA solo puede entrar a configurarlo.</summary>
    public bool RequireMfaForAdmins { get; set; }

    /// <summary>Nombre que verá la persona en su app de autenticación.</summary>
    public string MfaIssuer { get; set; } = "Tribu Máquinas 360";
}

/// <summary>Datos para enrolar una app de autenticación: clave en grupos de 4 y QR con el sello del 360.</summary>
public record MfaSetup(string SharedKey, string AuthenticatorUri, string QrSvg);

/// <summary>
/// Autenticación de dos factores con apps TOTP (Google Authenticator, Microsoft Authenticator, Authy, 2FAS…).
/// El QR lleva el sello Evolution 360 en el centro con corrección de errores alta (nivel H), que tolera
/// cubrir hasta ~30 % del código sin perder la lectura.
/// </summary>
public class MfaService(UserManager<ApplicationUser> users, IWebHostEnvironment env, Microsoft.Extensions.Options.IOptions<SecurityOptions> options,
    Data.AppDbContext db, NotificationService notifications)
{
    public const string LogoPath = "img/brand/evolution360-badge.png";
    public const int RecoveryCodeCount = 10;
    private static byte[]? _logo;

    public SecurityOptions Options => options.Value;

    /// <summary>
    /// Clave y QR para enrolar. <paramref name="newKey"/> genera una clave nueva (al iniciar la activación);
    /// al reintentar tras un código equivocado se conserva la misma, así el QR ya escaneado sigue sirviendo.
    /// </summary>
    public async Task<MfaSetup> BeginSetupAsync(ApplicationUser user, string logoUrl, bool newKey = true)
    {
        if (user.TwoFactorEnabled) throw new InvalidOperationException("La verificación en dos pasos ya está activa.");
        if (newKey || string.IsNullOrEmpty(await users.GetAuthenticatorKeyAsync(user)))
            await users.ResetAuthenticatorKeyAsync(user);
        var key = (await users.GetAuthenticatorKeyAsync(user))!;
        var uri = BuildUri(Options.MfaIssuer, user.Email!, key, logoUrl);
        return new MfaSetup(FormatKey(key), uri, RenderQr(uri));
    }

    /// <summary>Activa MFA si el código de la app coincide y devuelve los códigos de recuperación (se muestran una sola vez).</summary>
    public async Task<Result<IReadOnlyList<string>>> EnableAsync(ApplicationUser user, string? code)
    {
        if (!await VerifyAsync(user, code)) return Result<IReadOnlyList<string>>.Fail("El código no coincide. Revisa que la hora del teléfono esté al día y escribe el código actual.");
        await users.SetTwoFactorEnabledAsync(user, true);
        var codes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
        return Result<IReadOnlyList<string>>.Ok(codes!.ToList());
    }

    public async Task<Result<IReadOnlyList<string>>> RegenerateRecoveryCodesAsync(ApplicationUser user, string? code)
    {
        if (!user.TwoFactorEnabled) return Result<IReadOnlyList<string>>.Fail("Primero activa la verificación en dos pasos.");
        if (!await VerifyAsync(user, code)) return Result<IReadOnlyList<string>>.Fail("El código de la app no coincide.");
        var codes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
        return Result<IReadOnlyList<string>>.Ok(codes!.ToList());
    }

    /// <summary>Desactiva MFA con un código vigente. Un administrador no puede si la configuración lo exige.</summary>
    public async Task<Result> DisableAsync(ApplicationUser user, string? code)
    {
        if (!user.TwoFactorEnabled) return Result.Fail("La verificación en dos pasos no está activa.");
        if (Options.RequireMfaForAdmins && await users.IsInRoleAsync(user, Roles.Admin))
            return Result.Fail("La configuración exige verificación en dos pasos a la administración.");
        if (!await VerifyAsync(user, code)) return Result.Fail("El código de la app no coincide.");
        await users.SetTwoFactorEnabledAsync(user, false);
        await users.ResetAuthenticatorKeyAsync(user);
        return Result.Ok();
    }

    /// <summary>
    /// La administración quita el MFA a quien perdió su teléfono y sus códigos de recuperación. Nadie puede
    /// quitárselo a sí mismo por esta vía, y la persona recibe un aviso en el portal.
    /// </summary>
    public async Task<Result> ResetByAdminAsync(string adminId, ApplicationUser user)
    {
        if (user.Id == adminId) return Result.Fail("No puedes quitarte la verificación a ti mismo desde aquí; usa Tu cuenta → Seguridad.");
        if (!user.TwoFactorEnabled) return Result.Fail("Esa cuenta no tiene verificación en dos pasos.");
        await users.SetTwoFactorEnabledAsync(user, false);
        await users.ResetAuthenticatorKeyAsync(user);
        notifications.Queue(user.Id, "Verificación en dos pasos desactivada",
            "La administración quitó la verificación en dos pasos de tu cuenta. Vuelve a activarla en Tu cuenta → Seguridad.", "/Cuenta/Seguridad");
        await db.SaveChangesAsync();
        return Result.Ok();
    }

    public Task<int> RecoveryCodesLeftAsync(ApplicationUser user) => users.CountRecoveryCodesAsync(user);

    private Task<bool> VerifyAsync(ApplicationUser user, string? code)
    {
        var clean = Clean(code);
        return clean.Length == 6
            ? users.VerifyTwoFactorTokenAsync(user, users.Options.Tokens.AuthenticatorTokenProvider, clean)
            : Task.FromResult(false);
    }

    public static string Clean(string? code) => (code ?? "").Replace(" ", "").Replace("-", "").Trim();

    public static string FormatKey(string key)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < key.Length; i += 4) sb.Append(key.AsSpan(i, Math.Min(4, key.Length - i))).Append(' ');
        return sb.ToString().TrimEnd().ToLowerInvariant();
    }

    /// <summary>
    /// URI otpauth estándar. El parámetro image lo usan algunas apps (2FAS, FreeOTP+, Aegis) para mostrar el
    /// logo junto a la cuenta; las demás lo ignoran.
    /// </summary>
    public static string BuildUri(string issuer, string email, string key, string? logoUrl)
    {
        var e = UrlEncoder.Default;
        var uri = $"otpauth://totp/{e.Encode(issuer)}:{e.Encode(email)}?secret={key}&issuer={e.Encode(issuer)}&digits=6&period=30";
        return logoUrl is null ? uri : uri + "&image=" + e.Encode(logoUrl);
    }

    private string RenderQr(string uri)
    {
        _logo ??= ReadLogo(env.WebRootFileProvider);
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(uri, QRCodeGenerator.ECCLevel.H);
        var svg = new SvgQRCode(data).GetGraphic(8, "#0a0908", "#ffffff", true, SvgQRCode.SizingMode.ViewBoxAttribute,
            new SvgQRCode.SvgLogo(_logo, iconSizePercent: 22, fillLogoBackground: true));
        // Texto accesible para lectores de pantalla.
        return svg.Replace("<svg ", "<svg role=\"img\" aria-label=\"Código QR para la app de autenticación\" ", StringComparison.Ordinal);
    }

    private static byte[] ReadLogo(IFileProvider files)
    {
        var file = files.GetFileInfo(LogoPath);
        if (!file.Exists) throw new FileNotFoundException("No se encontró el sello del 360 para el QR.", LogoPath);
        using var stream = file.CreateReadStream();
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }
}

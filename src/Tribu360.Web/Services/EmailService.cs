using System.ComponentModel.DataAnnotations;
using System.Net;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Tribu360.Web.Services;

public enum EmailMode
{
    /// <summary>Sin correo: las funciones que lo usan lo indican y ofrecen el enlace para compartirlo por otra vía.</summary>
    None = 0,
    /// <summary>Envío real por un servidor SMTP.</summary>
    Smtp = 1,
    /// <summary>Guarda cada mensaje como .eml en una carpeta. Para desarrollo y pruebas.</summary>
    Pickup = 2
}

public class EmailOptions
{
    public const string Section = "Email";

    public EmailMode Mode { get; set; } = EmailMode.None;

    [EmailAddress] public string? FromAddress { get; set; }
    [StringLength(80)] public string FromName { get; set; } = "Tribu Máquinas 360";

    public string? Host { get; set; }
    [Range(1, 65535)] public int Port { get; set; } = 587;

    /// <summary>Auto, StartTls, SslOnConnect o None (valores de MailKit).</summary>
    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;

    public string? User { get; set; }
    public string? Password { get; set; }

    /// <summary>Carpeta para el modo Pickup, relativa a la raíz de la app si no es absoluta.</summary>
    public string PickupDirectory { get; set; } = "App_Data/mail";
}

public sealed class EmailOptionsValidator : IValidateOptions<EmailOptions>
{
    public ValidateOptionsResult Validate(string? name, EmailOptions o)
    {
        var errors = new List<string>();
        if (o.Mode != EmailMode.None && string.IsNullOrWhiteSpace(o.FromAddress))
            errors.Add("Email:FromAddress es obligatorio para enviar correo.");
        if (o.Mode == EmailMode.Smtp)
        {
            if (string.IsNullOrWhiteSpace(o.Host)) errors.Add("Email:Host es obligatorio en modo Smtp.");
            if (!string.IsNullOrEmpty(o.User) && string.IsNullOrEmpty(o.Password)) errors.Add("Email:Password falta para el usuario SMTP indicado.");
            if (o.Password is { } p && p.Contains("__PON_AQUI", StringComparison.Ordinal)) errors.Add("Email:Password aún tiene el marcador; escribe la contraseña real.");
        }
        if (o.Mode == EmailMode.Pickup && string.IsNullOrWhiteSpace(o.PickupDirectory))
            errors.Add("Email:PickupDirectory es obligatorio en modo Pickup.");
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}

public interface IEmailSender
{
    bool IsConfigured { get; }
    Task<Result> SendAsync(string to, string toName, string subject, string html, string text, CancellationToken ct = default);
}

public sealed class EmailSender(IOptions<EmailOptions> options, IHostEnvironment env, ILogger<EmailSender> log) : IEmailSender
{
    private readonly EmailOptions _o = options.Value;

    public bool IsConfigured => _o.Mode != EmailMode.None;

    public async Task<Result> SendAsync(string to, string toName, string subject, string html, string text, CancellationToken ct = default)
    {
        if (!IsConfigured) return Result.Fail("El envío de correo no está configurado.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_o.FromName, _o.FromAddress!));
        message.To.Add(new MailboxAddress(toName, to));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = html, TextBody = text }.ToMessageBody();

        try
        {
            if (_o.Mode == EmailMode.Pickup)
            {
                var dir = Path.IsPathRooted(_o.PickupDirectory) ? _o.PickupDirectory : Path.Combine(env.ContentRootPath, _o.PickupDirectory);
                Directory.CreateDirectory(dir);
                var file = Path.Combine(dir, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.eml");
                await message.WriteToAsync(file, ct);
                log.LogInformation("Correo para {To} guardado en {File}", to, file);
                return Result.Ok();
            }

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_o.Host!, _o.Port, _o.Security, ct);
            if (!string.IsNullOrEmpty(_o.User))
                await smtp.AuthenticateAsync(new NetworkCredential(_o.User, _o.Password), ct);
            await smtp.SendAsync(message, ct);
            await smtp.DisconnectAsync(quit: true, ct);
            log.LogInformation("Correo \"{Subject}\" enviado a {To}", subject, to);
            return Result.Ok();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogError(ex, "No se pudo enviar el correo \"{Subject}\" a {To}", subject, to);
            return Result.Fail("No se pudo enviar el correo. Revisa la configuración SMTP o inténtalo más tarde.");
        }
    }
}

/// <summary>Plantillas de los correos de cuenta, en texto y HTML con los colores de la marca.</summary>
public static class AccountEmails
{
    public static (string Subject, string Html, string Text) Invitation(string name, string link, int days) => Build(
        "Tu cuenta en Tribu Máquinas 360",
        $"Hola {name}, la administración creó tu cuenta en el portal de la tribu. Crea tu contraseña para apartar clases, ver tu solvencia y pedir citas con tu entrenador.",
        "Crear mi contraseña", link,
        $"El enlace vence en {days} día(s). Si vence, pide uno nuevo en la recepción o usa «¿Olvidaste tu contraseña?».");

    public static (string Subject, string Html, string Text) Reset(string name, string link, int days) => Build(
        "Restablece tu contraseña",
        $"Hola {name}, recibimos una solicitud para restablecer tu contraseña del portal de Tribu Máquinas 360.",
        "Elegir una contraseña nueva", link,
        $"El enlace vence en {days} día(s). Si no lo pediste, ignora este correo: tu contraseña no cambia.");

    public static (string Subject, string Html, string Text) TemporaryPassword(string name, string password, string loginLink) => Build(
        "Tu contraseña fue restablecida",
        $"Hola {name}, la administración de Tribu Máquinas 360 restableció tu contraseña del portal. Ingresa con esta contraseña temporal; el portal te pedirá elegir una nueva.",
        "Ingresar al portal", loginLink,
        "Por seguridad, nadie más conoce esta contraseña y deja de servir en cuanto elijas la tuya. Si no pediste este cambio, avisa en la recepción.",
        code: password);

    private static (string, string, string) Build(string subject, string intro, string action, string link, string footer, string? code = null)
    {
        static string e(string value) => WebUtility.HtmlEncode(value);
        var html = $"""
            <!DOCTYPE html><html lang="es"><body style="margin:0;background:#f6f3f0;font-family:Arial,Helvetica,sans-serif;color:#302b29">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0"><tr><td align="center" style="padding:32px 16px">
            <table role="presentation" width="560" cellpadding="0" cellspacing="0" style="max-width:560px;background:#ffffff;border-radius:12px;overflow:hidden">
            <tr><td style="background:#0a0908;padding:20px 28px;color:#ffffff;font-size:20px;font-weight:bold">Tribu<span style="color:#fc5f00">_</span>360</td></tr>
            <tr><td style="padding:28px">
            <h1 style="margin:0 0 14px;font-size:22px;color:#0a0908">{e(subject)}</h1>
            <p style="margin:0 0 22px;font-size:16px;line-height:1.5">{e(intro)}</p>
            {(code is null ? "" : $"<p style=\"margin:0 0 22px;padding:14px 18px;background:#f6f3f0;border-left:4px solid #fc5f00;font-family:Consolas,monospace;font-size:20px;letter-spacing:1px;color:#0a0908\">{e(code)}</p>")}
            <p style="margin:0 0 22px"><a href="{e(link)}" style="display:inline-block;background:#fc5f00;color:#0a0908;text-decoration:none;font-weight:bold;padding:14px 22px;border-radius:8px">{e(action)}</a></p>
            <p style="margin:0 0 8px;font-size:13px;color:#6b6460">Si el botón no funciona, copia este enlace en tu navegador:</p>
            <p style="margin:0 0 22px;font-size:13px;word-break:break-all"><a href="{e(link)}" style="color:#f05535">{e(link)}</a></p>
            <p style="margin:0;font-size:13px;color:#6b6460">{e(footer)}</p>
            </td></tr></table></td></tr></table></body></html>
            """;
        var text = $"{subject}\n\n{intro}\n\n" + (code is null ? "" : $"Contraseña temporal: {code}\n\n") + $"{action}: {link}\n\n{footer}\n";
        return (subject, html, text);
    }
}

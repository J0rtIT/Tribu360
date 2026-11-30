using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

/// <summary>Verificación en dos pasos (MFA) del propio usuario: activar, códigos de recuperación y desactivar.</summary>
public class SeguridadModel(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, MfaService mfa) : AppPageModel
{
    public bool Enabled { get; private set; }
    public int CodesLeft { get; private set; }
    public bool MachineRemembered { get; private set; }
    public bool Required => User.HasClaim(AccountClaims.MfaRequired, "1");
    public bool RequiredForMe { get; private set; }
    public MfaSetup? Setup { get; private set; }
    public IReadOnlyList<string>? RecoveryCodes { get; private set; }

    public async Task<IActionResult> OnGetAsync() => await LoadAsync() is { } user ? Page() : Challenge();

    public async Task<IActionResult> OnPostIniciarAsync()
    {
        if (await LoadAsync() is not { } user) return Challenge();
        if (Enabled) return RedirectToPage();
        Setup = await mfa.BeginSetupAsync(user, LogoUrl());
        NoStore();
        return Page();
    }

    public async Task<IActionResult> OnPostActivarAsync(string? code)
    {
        if (await LoadAsync() is not { } user) return Challenge();
        if (Enabled) return RedirectToPage();
        var r = await mfa.EnableAsync(user, code);
        if (!r.Succeeded)
        {
            ModelState.AddModelError(string.Empty, r.Error!);
            Setup = await mfa.BeginSetupAsync(user, LogoUrl(), newKey: false);
            NoStore();
            return Page();
        }
        await signIn.RefreshSignInAsync(user);
        RecoveryCodes = r.Value;
        await LoadAsync();
        NoStore();
        return Page();
    }

    public async Task<IActionResult> OnPostCodigosAsync(string? code)
    {
        if (await LoadAsync() is not { } user) return Challenge();
        var r = await mfa.RegenerateRecoveryCodesAsync(user, code);
        if (!r.Succeeded) { Flash(r.Error!, false); return RedirectToPage(); }
        RecoveryCodes = r.Value;
        await LoadAsync();
        NoStore();
        return Page();
    }

    public async Task<IActionResult> OnPostDesactivarAsync(string? code)
    {
        if (await LoadAsync() is not { } user) return Challenge();
        var r = await mfa.DisableAsync(user, code);
        if (r.Succeeded) await signIn.RefreshSignInAsync(user);
        Flash(r.Succeeded ? "Verificación en dos pasos desactivada." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostOlvidarAsync()
    {
        await signIn.ForgetTwoFactorClientAsync();
        Flash("Este dispositivo volverá a pedir el código al ingresar.");
        return RedirectToPage();
    }

    private async Task<ApplicationUser?> LoadAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return null;
        Enabled = user.TwoFactorEnabled;
        CodesLeft = Enabled ? await mfa.RecoveryCodesLeftAsync(user) : 0;
        MachineRemembered = await signIn.IsTwoFactorClientRememberedAsync(user);
        RequiredForMe = mfa.Options.RequireMfaForAdmins && await users.IsInRoleAsync(user, Roles.Admin);
        return user;
    }

    private string LogoUrl() => $"{Request.Scheme}://{Request.Host}/{MfaService.LogoPath}";

    /// <summary>La respuesta lleva la clave o los códigos de recuperación: que el navegador no la guarde.</summary>
    private void NoStore() => Response.Headers.CacheControl = "no-store";
}

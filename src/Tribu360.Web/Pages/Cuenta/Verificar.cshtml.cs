using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

/// <summary>Segundo paso del ingreso: código de la app de autenticación o un código de recuperación.</summary>
public class VerificarModel(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users, ILogger<VerificarModel> logger) : PageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe el código."), StringLength(20), Display(Name = "Código")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "No pedir el código en este dispositivo por 30 días")]
        public bool RememberMachine { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    [BindProperty(SupportsGet = true)] public bool Remember { get; set; }
    [BindProperty(SupportsGet = true)] public bool Recovery { get; set; }

    public async Task<IActionResult> OnGetAsync() =>
        await signIn.GetTwoFactorAuthenticationUserAsync() is null ? RedirectToPage("/Cuenta/Ingresar") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await signIn.GetTwoFactorAuthenticationUserAsync();
        if (user is null) return RedirectToPage("/Cuenta/Ingresar");
        if (!ModelState.IsValid) return Page();

        // Los códigos de recuperación llevan guion (XXXXX-XXXXX): solo se quitan los espacios.
        var result = Recovery
            ? await signIn.TwoFactorRecoveryCodeSignInAsync(Input.Code.Replace(" ", "").Trim())
            : await signIn.TwoFactorAuthenticatorSignInAsync(MfaService.Clean(Input.Code), Remember, Input.RememberMachine);

        if (result.Succeeded)
        {
            if (Recovery)
            {
                var left = await users.CountRecoveryCodesAsync(user);
                logger.LogWarning("{UserId} ingresó con un código de recuperación; le quedan {Left}.", user.Id, left);
            }
            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)) return LocalRedirect(ReturnUrl);
            return RedirectToPage(AccountRedirects.HomeFor(await users.GetRolesAsync(user)));
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Cuenta bloqueada por varios intentos fallidos. Intenta en 15 minutos."
            : Recovery ? "Ese código de recuperación no es válido o ya se usó." : "El código no coincide. Escribe el que muestra la app en este momento.");
        return Page();
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;

namespace Tribu360.Web.Pages.Cuenta;

public class IngresarModel(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users, ILogger<IngresarModel> logger) : PageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe tu correo."), EmailAddress(ErrorMessage = "Correo no válido."), Display(Name = "Correo")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tu contraseña."), DataType(DataType.Password), Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Mantener la sesión")]
        public bool Remember { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public string? ReturnUrl { get; set; }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return Page();

        var user = await users.FindByEmailAsync(Input.Email);
        if (user is { IsActive: false })
        {
            ModelState.AddModelError(string.Empty, "Tu cuenta está inactiva. Escribe a la administración.");
            return Page();
        }

        var result = await signIn.PasswordSignInAsync(Input.Email, Input.Password, Input.Remember, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            logger.LogInformation("Inicio de sesión de {Email}", Input.Email);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToPage(AccountRedirects.HomeFor(user is null ? [] : await users.GetRolesAsync(user)));
        }

        // Contraseña correcta y MFA activo: falta el código de la app.
        if (result.RequiresTwoFactor)
            return RedirectToPage("/Cuenta/Verificar", new { returnUrl, remember = Input.Remember });

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Cuenta bloqueada por varios intentos fallidos. Intenta en 15 minutos."
            : "Correo o contraseña incorrectos.");
        return Page();
    }
}

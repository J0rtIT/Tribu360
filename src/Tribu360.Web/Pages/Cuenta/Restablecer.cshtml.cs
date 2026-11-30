using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

/// <summary>Crear la contraseña (invitación) o restablecerla con el enlace enviado por correo.</summary>
/// <remarks>El límite va en la clase: Razor Pages no toma atributos de endpoint de los métodos handler.</remarks>
[EnableRateLimiting(RateLimits.Account)]
public class RestablecerModel(UserManager<ApplicationUser> users) : PageModel
{
    public class InputModel
    {
        [Required] public string Email { get; set; } = string.Empty;
        [Required] public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe una contraseña."), StringLength(100, MinimumLength = 10, ErrorMessage = "Mínimo 10 caracteres."), DataType(DataType.Password), Display(Name = "Contraseña nueva")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden."), Display(Name = "Repite la contraseña")]
        public string Confirm { get; set; } = string.Empty;
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public bool Done { get; private set; }
    public bool InvalidLink { get; private set; }

    public void OnGet(string? email, string? code)
    {
        InvalidLink = string.IsNullOrWhiteSpace(email) || AthleteOnboardingService.DecodeCode(code) is null;
        Input.Email = email ?? "";
        Input.Code = code ?? "";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var token = AthleteOnboardingService.DecodeCode(Input.Code);
        var user = await users.FindByEmailAsync(Input.Email);
        if (token is null || user is not { IsActive: true })
        {
            ModelState.AddModelError(string.Empty, "El enlace no es válido o ya venció. Pide uno nuevo.");
            return Page();
        }

        var result = await users.ResetPasswordAsync(user, token, Input.Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, AthleteOnboardingService.Describe(result));
            return Page();
        }

        // Quien recibió el enlace en su correo demostró que el correo es suyo.
        if (!user.EmailConfirmed) { user.EmailConfirmed = true; await users.UpdateAsync(user); }
        await users.ResetAccessFailedCountAsync(user);
        await users.SetLockoutEndDateAsync(user, null);
        Done = true;
        return Page();
    }
}

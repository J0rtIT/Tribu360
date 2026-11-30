using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

/// <summary>Cambio de contraseña. Obligatorio tras un restablecimiento hecho por la administración.</summary>
public class CambiarClaveModel(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : PageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe tu contraseña actual."), DataType(DataType.Password), Display(Name = "Contraseña actual")]
        public string Current { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe una contraseña nueva."), StringLength(100, MinimumLength = 10, ErrorMessage = "Mínimo 10 caracteres."), DataType(DataType.Password), Display(Name = "Contraseña nueva")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden."), Display(Name = "Repite la contraseña nueva")]
        public string Confirm { get; set; } = string.Empty;
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public bool Required => User.HasClaim(AccountClaims.MustChangePassword, "1");
    public bool Done { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.Password == Input.Current) ModelState.AddModelError("Input.Password", "La contraseña nueva debe ser distinta de la actual.");
        if (!ModelState.IsValid) return Page();

        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        var changed = await users.ChangePasswordAsync(user, Input.Current, Input.Password);
        if (!changed.Succeeded)
        {
            ModelState.AddModelError(string.Empty, changed.Errors.Any(e => e.Code == "PasswordMismatch")
                ? "La contraseña actual no es correcta." : AthleteOnboardingService.Describe(changed));
            return Page();
        }

        if (user.MustChangePassword)
        {
            user.MustChangePassword = false;
            await users.UpdateAsync(user);
        }
        await signIn.RefreshSignInAsync(user);
        Done = true;
        return Page();
    }
}

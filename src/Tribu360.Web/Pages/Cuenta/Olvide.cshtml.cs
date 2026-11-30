using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

[EnableRateLimiting(RateLimits.Account)]
public class OlvideModel(UserManager<ApplicationUser> users, AthleteOnboardingService onboarding, IEmailSender email, ILogger<OlvideModel> log) : PageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe tu correo."), EmailAddress(ErrorMessage = "Correo no válido."), Display(Name = "Correo")]
        public string Email { get; set; } = string.Empty;
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public bool EmailEnabled => email.IsConfigured;
    public bool Sent { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!EmailEnabled) return Page();
        if (!ModelState.IsValid) return Page();

        // La respuesta es la misma exista o no la cuenta, para no revelar qué correos están registrados.
        var user = await users.FindByEmailAsync(Input.Email.Trim());
        if (user is { IsActive: true })
        {
            var access = await onboarding.DeliverAccessLinkAsync(user, this.PasswordLinks(), invitation: false, ct);
            if (!access.Emailed) log.LogWarning("No se pudo enviar el correo de restablecimiento a {UserId}: {Error}", user.Id, access.EmailError);
        }
        Sent = true;
        return Page();
    }
}

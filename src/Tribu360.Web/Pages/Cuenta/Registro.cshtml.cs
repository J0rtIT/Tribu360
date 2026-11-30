using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Cuenta;

/// <summary>Autoregistro de atletas. Entrenadores y administradores los crea la administración.</summary>
public class RegistroModel(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IBusinessClock clock) : PageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe tu nombre."), StringLength(120, MinimumLength = 3), Display(Name = "Nombre y apellido")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe tu correo."), EmailAddress(ErrorMessage = "Correo no válido."), Display(Name = "Correo")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Teléfono no válido."), Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [DataType(DataType.Date), Display(Name = "Fecha de nacimiento")]
        public DateOnly? BirthDate { get; set; }

        [Display(Name = "Mostrar mi cumpleaños en la comunidad")]
        public bool ShowBirthday { get; set; }

        [Required(ErrorMessage = "Crea una contraseña."), StringLength(100, MinimumLength = 10, ErrorMessage = "Mínimo 10 caracteres."), DataType(DataType.Password), Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden."), Display(Name = "Repite la contraseña")]
        public string Confirm { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "Debes aceptar el uso de tus datos.")]
        public bool AcceptsPrivacy { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.BirthDate is { } b && (b > clock.Today || b < clock.Today.AddYears(-100)))
            ModelState.AddModelError("Input.BirthDate", "Fecha de nacimiento no válida.");
        if (!ModelState.IsValid) return Page();

        var user = new ApplicationUser
        {
            UserName = Input.Email, Email = Input.Email, FullName = Input.FullName.Trim(),
            PhoneNumber = Input.Phone, JoinedOn = clock.Today,
            BirthDate = Input.BirthDate, ShowBirthday = Input.ShowBirthday && Input.BirthDate is not null
        };
        var created = await users.CreateAsync(user, Input.Password);
        if (!created.Succeeded)
        {
            foreach (var e in created.Errors)
                ModelState.AddModelError(string.Empty, e.Code switch
                {
                    "DuplicateUserName" or "DuplicateEmail" => "Ya existe una cuenta con ese correo.",
                    "PasswordRequiresDigit" => "La contraseña debe tener al menos un número.",
                    "PasswordRequiresUpper" => "La contraseña debe tener al menos una mayúscula.",
                    "PasswordRequiresLower" => "La contraseña debe tener al menos una minúscula.",
                    _ => e.Description
                });
            return Page();
        }

        await users.AddToRoleAsync(user, Roles.Athlete);
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToPage("/Atleta/Index");
    }
}

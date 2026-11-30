using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

/// <summary>Alta del personal: entrenadores y administradores, con su tarifa por hora.</summary>
public class EntrenadoresModel(AppDbContext db, UserManager<ApplicationUser> users, IBusinessClock clock, MfaService mfa) : AppPageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe el nombre."), StringLength(120)] public string FullName { get; set; } = "";
        [Required(ErrorMessage = "Escribe el correo."), EmailAddress] public string Email { get; set; } = "";
        [Required, StringLength(100, MinimumLength = 10, ErrorMessage = "Contraseña de al menos 10 caracteres.")] public string Password { get; set; } = "";
        public string Role { get; set; } = Roles.Trainer;
        [StringLength(80)] public string? Specialty { get; set; }
        [Range(0, 1000)] public decimal? HourlyRate { get; set; }
    }

    public record StaffRow(ApplicationUser User, string Role, TrainerProfile? Profile);

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<StaffRow> Staff { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct) => await LoadAsync(ct);

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (Input.Role is not (Roles.Trainer or Roles.Admin)) ModelState.AddModelError("Input.Role", "Rol no válido.");
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        var user = new ApplicationUser
        {
            UserName = Input.Email, Email = Input.Email, EmailConfirmed = true, FullName = Input.FullName.Trim(),
            JoinedOn = clock.Today, HourlyRate = Input.HourlyRate
        };
        var created = await users.CreateAsync(user, Input.Password);
        if (!created.Succeeded)
        {
            foreach (var e in created.Errors) ModelState.AddModelError(string.Empty, e.Description);
            await LoadAsync(ct);
            return Page();
        }
        await users.AddToRoleAsync(user, Input.Role);
        if (Input.Role == Roles.Trainer)
        {
            db.Trainers.Add(new TrainerProfile { UserId = user.Id, Specialty = Input.Specialty?.Trim() ?? "Entrenamiento funcional" });
            await db.SaveChangesAsync(ct);
        }
        Flash($"{Input.Role} {user.FullName} creado. Comparte la contraseña temporal por un canal seguro.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRateAsync(string userId, decimal? rate, CancellationToken ct)
    {
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (u is null) return NotFound();
        if (rate is < 0) { Flash("La tarifa no puede ser negativa.", false); return RedirectToPage(); }
        u.HourlyRate = rate;
        await db.SaveChangesAsync(ct);
        Flash("Tarifa actualizada.");
        return RedirectToPage();
    }

    /// <summary>Quita la verificación en dos pasos a una persona del personal (nunca a uno mismo).</summary>
    public async Task<IActionResult> OnPostMfaAsync(string userId)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !(await users.IsInRoleAsync(u, Roles.Trainer) || await users.IsInRoleAsync(u, Roles.Admin))) return NotFound();
        var r = await mfa.ResetByAdminAsync(UserId, u);
        Flash(r.Succeeded ? $"Quitamos la verificación en dos pasos de {u.FullName}." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        var rows = await (from u in db.Users
                          join ur in db.UserRoles on u.Id equals ur.UserId
                          join r in db.Roles on ur.RoleId equals r.Id
                          where r.Name == Roles.Trainer || r.Name == Roles.Admin
                          select new { u, Role = r.Name! }).AsNoTracking().ToListAsync(ct);
        var profiles = await db.Trainers.AsNoTracking().Include(t => t.Availability).ToDictionaryAsync(t => t.UserId, ct);
        Staff = rows.OrderBy(x => x.Role).ThenBy(x => x.u.FullName)
            .Select(x => new StaffRow(x.u, x.Role, profiles.GetValueOrDefault(x.u.Id))).ToList();
    }
}

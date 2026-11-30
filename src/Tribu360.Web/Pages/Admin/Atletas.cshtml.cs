using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class AtletasModel(AppDbContext db, IBusinessClock clock, UserManager<ApplicationUser> users, AthleteOnboardingService onboarding, IEmailSender email, MfaService mfa) : AppPageModel
{
    public bool EmailEnabled => email.IsConfigured;
    public (string Name, AccessLink Access, int Days)? Delivered { get; private set; }

    public record Row(ApplicationUser User, Membership? Membership, int Pending);

    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    public List<Row> Items { get; private set; } = [];
    public List<MembershipPlan> Plans { get; private set; } = [];
    public DateOnly Today { get; private set; }

    public Task OnGetAsync(CancellationToken ct) => LoadAsync(ct);

    /// <summary>Reenvía la invitación a un atleta que aún no creó su contraseña (muestra el enlace si no salió por correo).</summary>
    public async Task<IActionResult> OnPostAccesoAsync(string userId, CancellationToken ct)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !await users.IsInRoleAsync(u, Roles.Athlete)) return NotFound();
        if (!u.IsActive) { Flash("Reactiva al atleta antes de enviarle un enlace.", false); return RedirectToPage(new { Q }); }

        if (await users.HasPasswordAsync(u))
        {
            Flash("Ese atleta ya tiene contraseña: usa «Restablecer contraseña».", false);
            return RedirectToPage(new { Q });
        }

        Delivered = (u.FullName, await onboarding.DeliverAccessLinkAsync(u, this.PasswordLinks(), invitation: true, ct), onboarding.LinkValidDays);
        Response.Headers.CacheControl = "no-store";
        await LoadAsync(ct);
        return Page();
    }

    /// <summary>Genera una contraseña temporal y la envía por SMTP al atleta; la administración no la ve.</summary>
    public async Task<IActionResult> OnPostResetAsync(string userId, CancellationToken ct)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !await users.IsInRoleAsync(u, Roles.Athlete)) return NotFound();

        var login = Url.Page("/Cuenta/Ingresar", pageHandler: null, values: null, protocol: Request.Scheme)!;
        var r = await onboarding.ResetPasswordByAdminAsync(u.Id, login, ct);
        Flash(r.Succeeded ? $"Enviamos a {u.FullName} ({u.Email}) una contraseña temporal. Deberá cambiarla al ingresar." : r.Error!, r.Succeeded);
        return RedirectToPage(new { Q });
    }

    /// <summary>Quita la verificación en dos pasos a un atleta que perdió el teléfono y los códigos.</summary>
    public async Task<IActionResult> OnPostMfaAsync(string userId)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !await users.IsInRoleAsync(u, Roles.Athlete)) return NotFound();
        var r = await mfa.ResetByAdminAsync(UserId, u);
        Flash(r.Succeeded ? $"Quitamos la verificación en dos pasos de {u.FullName}." : r.Error!, r.Succeeded);
        return RedirectToPage(new { Q });
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        Today = clock.Today;
        Plans = await db.MembershipPlans.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(ct);

        var users = db.UsersInRole(Roles.Athlete).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Q))
        {
            var term = Q.Trim();
            users = users.Where(u => u.FullName.Contains(term) || (u.Email != null && u.Email.Contains(term)));
        }
        var list = await users.OrderBy(u => u.FullName).Take(200).ToListAsync(ct);
        var ids = list.Select(u => u.Id).ToList();
        var memberships = await db.Memberships.AsNoTracking().Include(m => m.Plan).Where(m => ids.Contains(m.AthleteId)).ToListAsync(ct);
        var pending = await db.Payments.Where(p => ids.Contains(p.AthleteId) && p.Status == PaymentStatus.Pendiente)
            .GroupBy(p => p.AthleteId).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N, ct);

        Items = list.Select(u => new Row(u,
            memberships.Where(m => m.AthleteId == u.Id).OrderByDescending(m => m.PaidThrough).FirstOrDefault(),
            pending.GetValueOrDefault(u.Id))).ToList();
    }

    public async Task<IActionResult> OnPostPlanAsync(string userId, int planId, DateOnly paidThrough, CancellationToken ct)
    {
        if (!await db.MembershipPlans.AnyAsync(p => p.Id == planId && p.IsActive, ct))
        {
            Flash("Ese plan no está activo. Revisa la sección Plans de la configuración.", false);
            return RedirectToPage(new { Q });
        }
        var m = await db.Memberships.Where(x => x.AthleteId == userId).OrderByDescending(x => x.PaidThrough).FirstOrDefaultAsync(ct);
        if (m is null)
            db.Memberships.Add(new Membership { AthleteId = userId, MembershipPlanId = planId, StartDate = clock.Today, PaidThrough = paidThrough });
        else
        {
            m.MembershipPlanId = planId;
            m.PaidThrough = paidThrough;
        }
        await db.SaveChangesAsync(ct);
        Flash("Plan y solvencia actualizados.");
        return RedirectToPage(new { Q });
    }

    public async Task<IActionResult> OnPostToggleAsync(string userId, CancellationToken ct)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !await users.IsInRoleAsync(u, Roles.Athlete)) return NotFound();
        u.IsActive = !u.IsActive;
        await users.UpdateAsync(u);
        // Cambiar el sello invalida las sesiones abiertas: un atleta desactivado sale en menos de 5 minutos.
        if (!u.IsActive) await users.UpdateSecurityStampAsync(u);
        Flash(u.IsActive ? "Atleta reactivado." : "Atleta desactivado. Ya no podrá ingresar.");
        return RedirectToPage(new { Q });
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class AtletasModel(AppDbContext db, IBusinessClock clock, UserManager<ApplicationUser> users, AthleteOnboardingService onboarding) : AppPageModel
{
    public (string Name, AccessLink Access, int Days)? Delivered { get; private set; }

    public record Row(ApplicationUser User, Membership? Membership, int Pending);

    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    public List<Row> Items { get; private set; } = [];
    public List<MembershipPlan> Plans { get; private set; } = [];
    public DateOnly Today { get; private set; }

    public Task OnGetAsync(CancellationToken ct) => LoadAsync(ct);

    /// <summary>Envía (o muestra) un enlace para crear o restablecer la contraseña del atleta.</summary>
    public async Task<IActionResult> OnPostAccesoAsync(string userId, CancellationToken ct)
    {
        var u = await users.FindByIdAsync(userId);
        if (u is null || !await users.IsInRoleAsync(u, Roles.Athlete)) return NotFound();
        if (!u.IsActive) { Flash("Reactiva al atleta antes de enviarle un enlace.", false); return RedirectToPage(new { Q }); }

        var invitation = !await users.HasPasswordAsync(u);
        Delivered = (u.FullName, await onboarding.DeliverAccessLinkAsync(u, this.PasswordLinks(), invitation, ct), onboarding.LinkValidDays);
        Response.Headers.CacheControl = "no-store";
        await LoadAsync(ct);
        return Page();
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
        var u = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (u is null) return NotFound();
        u.IsActive = !u.IsActive;
        await db.SaveChangesAsync(ct);
        Flash(u.IsActive ? "Atleta reactivado." : "Atleta desactivado. Ya no podrá ingresar.");
        return RedirectToPage(new { Q });
    }
}

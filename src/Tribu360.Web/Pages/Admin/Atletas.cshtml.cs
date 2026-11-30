using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class AtletasModel(AppDbContext db, IBusinessClock clock) : AppPageModel
{
    public record Row(ApplicationUser User, Membership? Membership, int Pending);

    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    public List<Row> Items { get; private set; } = [];
    public List<MembershipPlan> Plans { get; private set; } = [];
    public DateOnly Today { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Today = clock.Today;
        Plans = await db.MembershipPlans.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(ct);

        var athleteIds = from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where r.Name == Roles.Athlete select ur.UserId;
        var users = db.Users.AsNoTracking().Where(u => athleteIds.Contains(u.Id));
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
        if (!await db.MembershipPlans.AnyAsync(p => p.Id == planId, ct)) return NotFound();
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

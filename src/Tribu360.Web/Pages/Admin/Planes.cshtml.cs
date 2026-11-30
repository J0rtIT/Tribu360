using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

/// <summary>Consulta de los planes vigentes. Se editan en appsettings.json y se sincronizan solos.</summary>
public class PlanesModel(AppDbContext db, ExchangeRateService rates, IBusinessClock clock) : AppPageModel
{
    public record Row(MembershipPlan Plan, decimal? Ves, int Athletes, int Solvent);

    public List<Row> Items { get; private set; } = [];
    public RateQuote? Rate { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var today = clock.Today;
        Rate = await rates.GetCurrentAsync(ct);
        var plans = await db.MembershipPlans.AsNoTracking().OrderByDescending(p => p.IsActive).ThenBy(p => p.MonthlyFee).ToListAsync(ct);

        // La membresía vigente de cada atleta es la de mayor PaidThrough.
        var current = await db.Memberships.AsNoTracking()
            .GroupBy(m => m.AthleteId)
            .Select(g => g.OrderByDescending(m => m.PaidThrough).Select(m => new { m.MembershipPlanId, m.PaidThrough }).First())
            .ToListAsync(ct);

        Items = plans.Select(p => new Row(p,
            ExchangeRateService.ToVes(p.MonthlyFee, p.Currency, Rate?.VesPerUsd),
            current.Count(c => c.MembershipPlanId == p.Id),
            current.Count(c => c.MembershipPlanId == p.Id && c.PaidThrough >= today))).ToList();
    }
}

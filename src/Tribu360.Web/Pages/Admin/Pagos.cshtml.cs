using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class PagosModel(AppDbContext db, FinanceService finance, ExchangeRateService rates, IBusinessClock clock) : AppPageModel
{
    /// <summary>Tasas para mostrar el equivalente en dólares de los pagos pendientes en bolívares.</summary>
    public RateTable Rates { get; private set; } = new([]);
    [BindProperty(SupportsGet = true)] public PaymentStatus? Status { get; set; } = PaymentStatus.Pendiente;
    public List<Payment> Items { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        var q = db.Payments.AsNoTracking().Include(p => p.Athlete).AsQueryable();
        if (Status is { } s) q = q.Where(p => p.Status == s);
        Items = await q.OrderByDescending(p => p.CreatedAt).Take(100).ToListAsync(ct);
        Rates = await rates.LoadTableAsync(clock.Today, ct);
    }

    public async Task<IActionResult> OnPostReviewAsync(int id, bool approve, string? note, CancellationToken ct)
    {
        var r = await finance.ReconcileAsync(id, UserId, approve, note, ct);
        Flash(r.Succeeded ? r.Value! : r.Error!, r.Succeeded);
        return RedirectToPage(new { Status });
    }
}

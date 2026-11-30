using Microsoft.AspNetCore.Mvc;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Atleta;

public class ClasesModel(ClassBookingService classes, FinanceService finance, IBusinessClock clock) : AppPageModel
{
    public DateOnly From { get; private set; }
    public DateOnly Today { get; private set; }
    public int? Moving { get; private set; }
    public IReadOnlyList<ClassOccurrence> Items { get; private set; } = [];
    public AthleteAccount Account { get; private set; } = null!;

    public async Task OnGetAsync(DateOnly? from, int? move, CancellationToken ct)
    {
        Today = clock.Today;
        From = from is { } f && f >= Today.AddDays(-6) ? f : Today;
        Items = await classes.GetOccurrencesAsync(From, 7, UserId, ct);
        Account = await finance.GetAthleteAccountAsync(UserId, ct);
        Moving = move is { } m && Items.Any(i => i.MyBookingId == m) ? m : null;
    }

    public async Task<IActionResult> OnPostBookAsync(int scheduleId, DateOnly date, DateOnly? from, CancellationToken ct)
    {
        var r = await classes.BookAsync(UserId, scheduleId, date, ct);
        Flash(r.Succeeded ? "Cupo apartado. Te esperamos." : r.Error!, r.Succeeded);
        return RedirectToPage(new { from = from?.ToString("yyyy-MM-dd") });
    }

    public async Task<IActionResult> OnPostCancelAsync(int id, DateOnly? from, CancellationToken ct)
    {
        var r = await classes.CancelAsync(id, UserId, ct);
        Flash(r.Succeeded ? "Cupo liberado." : r.Error!, r.Succeeded);
        return RedirectToPage(new { from = from?.ToString("yyyy-MM-dd") });
    }

    public async Task<IActionResult> OnPostMoveAsync(int id, int scheduleId, DateOnly date, DateOnly? from, CancellationToken ct)
    {
        var r = await classes.MoveAsync(id, UserId, scheduleId, date, ct);
        Flash(r.Succeeded ? "Reserva cambiada." : r.Error!, r.Succeeded);
        return r.Succeeded
            ? RedirectToPage(new { from = from?.ToString("yyyy-MM-dd") })
            : RedirectToPage(new { from = from?.ToString("yyyy-MM-dd"), move = id });
    }
}

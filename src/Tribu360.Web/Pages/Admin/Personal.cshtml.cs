using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class PersonalModel(AppDbContext db, TimeTrackingService time, IBusinessClock clock) : AppPageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? To { get; set; }

    public IReadOnlyList<StaffHours> Summary { get; private set; } = [];
    public List<TimeEntry> Entries { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        var today = clock.Today;
        From ??= today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        To ??= From.Value.AddDays(6);
        if (To < From) To = From;

        Summary = await time.GetSummaryAsync(From.Value, To.Value, ct);
        var start = From.Value.ToDateTime(TimeOnly.MinValue);
        var end = To.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
        Entries = await db.TimeEntries.AsNoTracking().Include(t => t.User)
            .Where(t => t.ClockIn >= start && t.ClockIn < end).OrderByDescending(t => t.ClockIn).ToListAsync(ct);
    }

    public async Task<IActionResult> OnPostApproveAsync(int id, bool approved, CancellationToken ct)
    {
        var r = await time.SetApprovalAsync(id, approved, ct);
        Flash(r.Succeeded ? (approved ? "Horas aprobadas." : "Aprobación retirada.") : r.Error!, r.Succeeded);
        return RedirectToPage(new { From, To });
    }

    public async Task<IActionResult> OnPostApproveAllAsync(CancellationToken ct)
    {
        if (From is null || To is null) return RedirectToPage();
        var start = From.Value.ToDateTime(TimeOnly.MinValue);
        var end = To.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var n = await db.TimeEntries.Where(t => !t.Approved && t.ClockOut != null && t.ClockIn >= start && t.ClockIn < end)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Approved, true), ct);
        Flash($"{n} registros aprobados.");
        return RedirectToPage(new { From, To });
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Personal;

/// <summary>Marcaje de entrada y salida del personal (entrenadores y administración).</summary>
public class JornadaModel(AppDbContext db, TimeTrackingService time, IBusinessClock clock, IConfiguration config) : AppPageModel
{
    public TimeEntry? Open { get; private set; }
    public List<TimeEntry> Recent { get; private set; } = [];
    public double WeekHours { get; private set; }
    public string TimeZone => config["Business:TimeZone"] ?? "America/Caracas";
    public DateTime Now { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Now = clock.Now;
        Open = await time.GetOpenEntryAsync(UserId, ct);
        Recent = await db.TimeEntries.AsNoTracking().Where(t => t.UserId == UserId)
            .OrderByDescending(t => t.ClockIn).Take(14).ToListAsync(ct);
        var monday = clock.Today.AddDays(-(((int)clock.Today.DayOfWeek + 6) % 7)).ToDateTime(TimeOnly.MinValue);
        WeekHours = Math.Round(Recent.Where(t => t.ClockIn >= monday).Sum(t => t.Hours), 2);
    }

    public async Task<IActionResult> OnPostInAsync(string? notes, CancellationToken ct)
    {
        var r = await time.ClockInAsync(UserId, notes, ct);
        Flash(r.Succeeded ? "Entrada registrada." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostOutAsync(CancellationToken ct)
    {
        var r = await time.ClockOutAsync(UserId, ct);
        Flash(r.Succeeded ? "Salida registrada." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }
}

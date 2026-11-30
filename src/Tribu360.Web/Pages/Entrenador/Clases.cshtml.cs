using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;
using RosterClass = Tribu360.Web.Pages.Admin.ClasesModel.RosterClass;

namespace Tribu360.Web.Pages.Entrenador;

/// <summary>Clases que dicta el entrenador en una fecha, con la lista para marcar asistencia.</summary>
public class ClasesModel(AppDbContext db, ClassBookingService classes, IBusinessClock clock) : AppPageModel
{
    [BindProperty(SupportsGet = true)] public DateOnly? Date { get; set; }
    public List<RosterClass> Roster { get; private set; } = [];
    public DateTime Now { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Now = clock.Now;
        Date ??= clock.Today;
        var day = Date.Value;
        var schedules = await db.ClassSchedules.AsNoTracking().Include(c => c.Discipline).Include(c => c.TrainerProfile).ThenInclude(t => t!.User)
            .Where(c => c.IsActive && c.TrainerProfile != null && c.TrainerProfile.UserId == UserId && c.DayOfWeek == day.DayOfWeek)
            .ToListAsync(ct);
        var ids = schedules.Select(s => s.Id).ToList();
        var bookings = await db.ClassBookings.AsNoTracking().Include(b => b.Athlete)
            .Where(b => ids.Contains(b.ClassScheduleId) && b.Date == day && b.Status != BookingStatus.Cancelada).ToListAsync(ct);
        Roster = schedules.OrderBy(s => s.StartTime)
            .Select(s => new RosterClass(s, bookings.Where(b => b.ClassScheduleId == s.Id).OrderBy(b => b.Athlete.FullName).ToList())).ToList();
    }

    public async Task<IActionResult> OnPostAttendanceAsync(int bookingId, bool attended, CancellationToken ct)
    {
        var own = await db.ClassBookings.AnyAsync(b => b.Id == bookingId && b.ClassSchedule.TrainerProfile != null
            && b.ClassSchedule.TrainerProfile.UserId == UserId, ct);
        if (!own) return Forbid();
        var r = await classes.MarkAttendanceAsync(bookingId, attended, ct);
        Flash(r.Succeeded ? "Asistencia registrada." : r.Error!, r.Succeeded);
        return RedirectToPage(new { Date = Date?.ToString("yyyy-MM-dd") });
    }
}

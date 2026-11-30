using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Entrenador;

public class IndexModel(AppDbContext db, SchedulingService scheduling, IBusinessClock clock) : AppPageModel
{
    public TrainerProfile? Profile { get; private set; }
    public List<Appointment> Items { get; private set; } = [];
    public int PendingCount { get; private set; }
    public int TodayCount { get; private set; }
    public DateTime Now { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        Profile = await db.Trainers.AsNoTracking().Include(t => t.User).FirstOrDefaultAsync(t => t.UserId == UserId, ct);
        if (Profile is null) return Page();

        Now = clock.Now;
        var from = clock.Today.ToDateTime(TimeOnly.MinValue);
        var to = from.AddDays(8);
        Items = await db.Appointments.AsNoTracking().Include(a => a.Athlete)
            .Where(a => a.TrainerProfileId == Profile.Id && a.Start >= from && a.Start < to && a.Status != AppointmentStatus.Cancelada)
            .OrderBy(a => a.Start).ToListAsync(ct);
        PendingCount = Items.Count(a => a.Status == AppointmentStatus.Solicitada);
        TodayCount = Items.Count(a => a.Start < from.AddDays(1));
        return Page();
    }

    public async Task<IActionResult> OnPostStatusAsync(int id, AppointmentStatus status, string? reason, CancellationToken ct)
    {
        var trainerId = await db.Trainers.Where(t => t.UserId == UserId).Select(t => (int?)t.Id).FirstOrDefaultAsync(ct);
        if (trainerId is null) return Forbid();
        var r = await scheduling.UpdateByTrainerAsync(id, trainerId.Value, status, reason, ct);
        Flash(r.Succeeded ? $"Cita marcada como {status.Label().ToLowerInvariant()}." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }
}

using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Atleta;

public class IndexModel(AppDbContext db, FinanceService finance, IBusinessClock clock) : AppPageModel
{
    public string Name { get; private set; } = "";
    public AthleteAccount Account { get; private set; } = null!;
    public List<Appointment> Upcoming { get; private set; } = [];
    public List<Payment> RecentPayments { get; private set; } = [];
    public List<ClassBooking> Classes { get; private set; } = [];
    public Post? Pinned { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var id = UserId;
        Name = (await db.Users.AsNoTracking().Where(u => u.Id == id).Select(u => u.FullName).FirstOrDefaultAsync(ct)) ?? "";
        Account = await finance.GetAthleteAccountAsync(id, ct);
        var now = clock.Now;
        Upcoming = await db.Appointments.AsNoTracking().Include(a => a.TrainerProfile).ThenInclude(t => t.User)
            .Where(a => a.AthleteId == id && a.End >= now && (a.Status == AppointmentStatus.Solicitada || a.Status == AppointmentStatus.Confirmada))
            .OrderBy(a => a.Start).Take(5).ToListAsync(ct);
        var today = clock.Today;
        Classes = await db.ClassBookings.AsNoTracking().Include(b => b.ClassSchedule).ThenInclude(c => c.Discipline)
            .Where(b => b.AthleteId == id && b.Date >= today && b.Status == BookingStatus.Reservada)
            .OrderBy(b => b.Date).ThenBy(b => b.ClassSchedule.StartTime).Take(6).ToListAsync(ct);
        Pinned = await db.Posts.AsNoTracking().Where(p => p.IsPublished && p.IsPinned)
            .OrderByDescending(p => p.PublishedAt).FirstOrDefaultAsync(ct);
        RecentPayments = await db.Payments.AsNoTracking().Where(p => p.AthleteId == id)
            .OrderByDescending(p => p.CreatedAt).Take(4).ToListAsync(ct);
    }
}

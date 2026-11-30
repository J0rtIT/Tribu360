using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class IndexModel(AppDbContext db, FinanceService finance, TimeTrackingService time, IBusinessClock clock) : AppPageModel
{
    public MonthlySummary Summary { get; private set; } = null!;
    public int ActiveAthletes { get; private set; }
    public int SolventAthletes { get; private set; }
    public int WeekAppointments { get; private set; }
    public int WeekClassBookings { get; private set; }
    public int OpenShifts { get; private set; }
    public List<Payment> Pending { get; private set; } = [];
    public IReadOnlyList<StaffHours> Staff { get; private set; } = [];
    public string MonthName { get; private set; } = "";

    public async Task OnGetAsync(int? year, int? month, CancellationToken ct)
    {
        var today = clock.Today;
        var y = year ?? today.Year;
        var m = month is >= 1 and <= 12 ? month.Value : today.Month;
        Summary = await finance.GetMonthlySummaryAsync(y, m, ct);
        MonthName = new DateOnly(y, m, 1).ToString("MMMM yyyy", Display.Es);

        var athleteIds = from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where r.Name == Roles.Athlete select ur.UserId;
        ActiveAthletes = await db.Users.CountAsync(u => u.IsActive && athleteIds.Contains(u.Id), ct);
        SolventAthletes = await db.Memberships.Where(x => x.PaidThrough >= today).Select(x => x.AthleteId).Distinct().CountAsync(ct);

        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)).ToDateTime(TimeOnly.MinValue);
        WeekAppointments = await db.Appointments.CountAsync(a => a.Start >= monday && a.Start < monday.AddDays(7)
            && a.Status != AppointmentStatus.Cancelada, ct);
        var weekFrom = DateOnly.FromDateTime(monday);
        WeekClassBookings = await db.ClassBookings.CountAsync(b => b.Date >= weekFrom && b.Date < weekFrom.AddDays(7)
            && b.Status != BookingStatus.Cancelada, ct);
        OpenShifts = await db.TimeEntries.CountAsync(t => t.ClockOut == null, ct);

        Pending = await db.Payments.AsNoTracking().Include(p => p.Athlete)
            .Where(p => p.Status == PaymentStatus.Pendiente).OrderBy(p => p.CreatedAt).Take(5).ToListAsync(ct);
        Staff = await time.GetSummaryAsync(new DateOnly(y, m, 1), new DateOnly(y, m, 1).AddMonths(1).AddDays(-1), ct);
    }
}

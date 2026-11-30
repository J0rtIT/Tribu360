using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages;

public class EntrenadoresModel(AppDbContext db, SchedulingService scheduling, IBusinessClock clock) : PageModel
{
    public record TrainerCard(TrainerProfile Trainer, IReadOnlySet<DayOfWeek> Days, SlotOption? Next);

    public List<TrainerCard> Trainers { get; private set; } = [];
    public DateOnly Today { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Today = clock.Today;
        var trainers = await db.Trainers.AsNoTracking().Include(t => t.User).Include(t => t.Availability)
            .Where(t => t.AcceptsBookings && t.User.IsActive).OrderBy(t => t.User.FullName).ToListAsync(ct);

        foreach (var t in trainers)
        {
            SlotOption? next = null;
            for (var i = 0; i < 7 && next is null; i++)
                next = (await scheduling.GetAvailableSlotsAsync(t.Id, Today.AddDays(i), ct)).FirstOrDefault();
            Trainers.Add(new TrainerCard(t, t.Availability.Select(a => a.DayOfWeek).ToHashSet(), next));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class CitasModel(AppDbContext db, IBusinessClock clock) : AppPageModel
{
    [BindProperty(SupportsGet = true)] public int? TrainerId { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? From { get; set; }

    public List<Appointment> Items { get; private set; } = [];
    public List<SelectListItem> Trainers { get; private set; } = [];
    public Dictionary<AppointmentStatus, int> Counts { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        From ??= clock.Today;
        var start = From.Value.ToDateTime(TimeOnly.MinValue);
        var end = start.AddDays(14);

        Trainers = await db.Trainers.AsNoTracking().OrderBy(t => t.User.FullName)
            .Select(t => new SelectListItem(t.User.FullName, t.Id.ToString())).ToListAsync(ct);

        var q = db.Appointments.AsNoTracking().Include(a => a.Athlete).Include(a => a.TrainerProfile).ThenInclude(t => t.User)
            .Where(a => a.Start >= start && a.Start < end);
        if (TrainerId is { } id) q = q.Where(a => a.TrainerProfileId == id);
        Items = await q.OrderBy(a => a.Start).ToListAsync(ct);
        Counts = Items.GroupBy(a => a.Status).ToDictionary(g => g.Key, g => g.Count());
    }
}

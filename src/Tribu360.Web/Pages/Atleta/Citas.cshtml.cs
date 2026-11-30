using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Atleta;

public class CitasModel(AppDbContext db, SchedulingService scheduling) : AppPageModel
{
    public List<Appointment> Items { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct) =>
        Items = await db.Appointments.AsNoTracking().Include(a => a.TrainerProfile).ThenInclude(t => t.User)
            .Where(a => a.AthleteId == UserId).OrderByDescending(a => a.Start).Take(50).ToListAsync(ct);

    public async Task<IActionResult> OnPostCancelAsync(int id, CancellationToken ct)
    {
        var r = await scheduling.CancelByAthleteAsync(id, UserId, ct);
        Flash(r.Succeeded ? "Cita cancelada." : r.Error!, r.Succeeded);
        return RedirectToPage();
    }
}

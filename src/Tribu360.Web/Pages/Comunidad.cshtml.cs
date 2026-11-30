using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages;

/// <summary>Intranet de la comunidad: anuncios fijados, cumpleaños del mes y próximos eventos.</summary>
public class ComunidadModel(AppDbContext db, IBusinessClock clock) : PageModel
{
    public record Birthday(string Name, DateOnly Date, bool IsToday);

    public List<Post> Announcements { get; private set; } = [];
    public List<Post> Events { get; private set; } = [];
    public List<Birthday> Birthdays { get; private set; } = [];
    public DateOnly Today { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Today = clock.Today;
        Announcements = await db.Posts.AsNoTracking().Where(p => p.IsPublished && p.Kind == PostKind.Anuncio)
            .OrderByDescending(p => p.IsPinned).ThenByDescending(p => p.PublishedAt).Take(10).ToListAsync(ct);
        var now = clock.Now;
        Events = await db.Posts.AsNoTracking().Where(p => p.IsPublished && p.Kind == PostKind.Evento && p.EventDate >= now)
            .OrderBy(p => p.EventDate).Take(6).ToListAsync(ct);

        // Solo quienes aceptaron mostrarlo; se muestra día y mes, nunca el año.
        var people = await db.Users.AsNoTracking().Where(u => u.IsActive && u.ShowBirthday && u.BirthDate != null)
            .Select(u => new { u.FullName, u.BirthDate }).ToListAsync(ct);
        Birthdays = people.Where(p => p.BirthDate!.Value.Month == Today.Month)
            .Select(p => new Birthday(p.FullName.Split(' ')[0] + (p.FullName.Contains(' ') ? " " + p.FullName.Split(' ')[1][0] + "." : ""),
                new DateOnly(Today.Year, Today.Month, Math.Min(p.BirthDate!.Value.Day, DateTime.DaysInMonth(Today.Year, Today.Month))),
                p.BirthDate!.Value.Day == Today.Day))
            .OrderBy(b => b.Date).ToList();
    }
}

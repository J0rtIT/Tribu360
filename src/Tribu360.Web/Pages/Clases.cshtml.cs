using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages;

/// <summary>Horario público de clases por disciplina, con los cupos libres de la semana.</summary>
public class ClasesModel(ClassBookingService classes, IBusinessClock clock) : PageModel
{
    public DateOnly From { get; private set; }
    public DateOnly Today { get; private set; }
    public IReadOnlyList<ClassOccurrence> Items { get; private set; } = [];

    public async Task OnGetAsync(DateOnly? from, CancellationToken ct)
    {
        Today = clock.Today;
        From = from is { } f && f >= Today.AddDays(-6) ? f : Today;
        Items = await classes.GetOccurrencesAsync(From, 7, null, ct);
    }
}

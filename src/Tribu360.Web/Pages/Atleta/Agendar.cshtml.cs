using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Atleta;

public class AgendarModel(AppDbContext db, SchedulingService scheduling, IBusinessClock clock, IOptions<SchedulingOptions> options) : AppPageModel
{
    [BindProperty(SupportsGet = true)] public int? TrainerId { get; set; }
    [BindProperty(SupportsGet = true)] public DateOnly? Date { get; set; }

    [BindProperty, Required(ErrorMessage = "Elige un horario.")] public DateTime? Start { get; set; }
    [BindProperty, StringLength(400)] public string? Notes { get; set; }

    public List<SelectListItem> TrainerOptions { get; private set; } = [];
    public List<DateOnly> Days { get; private set; } = [];
    public IReadOnlyList<SlotOption> Slots { get; private set; } = [];
    public string? TrainerName { get; private set; }

    public async Task OnGetAsync(CancellationToken ct) => await LoadAsync(ct);

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (TrainerId is null || Start is null)
        {
            ModelState.AddModelError(string.Empty, "Elige entrenador y horario.");
            await LoadAsync(ct);
            return Page();
        }

        var result = await scheduling.RequestAsync(UserId, TrainerId.Value, Start.Value, Notes, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadAsync(ct);
            return Page();
        }

        Flash($"Cita solicitada para el {Display.Day(Start.Value)} a las {Display.Time(Start.Value)}. Tu entrenador la confirmará.");
        return RedirectToPage("/Atleta/Citas");
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        var trainers = await db.Trainers.AsNoTracking().Where(t => t.AcceptsBookings && t.User.IsActive)
            .Select(t => new { t.Id, t.User.FullName, t.Specialty }).OrderBy(t => t.FullName).ToListAsync(ct);
        TrainerOptions = trainers.Select(t => new SelectListItem($"{t.FullName} · {t.Specialty}", t.Id.ToString(), t.Id == TrainerId)).ToList();
        TrainerId ??= trainers.FirstOrDefault()?.Id;
        TrainerName = trainers.FirstOrDefault(t => t.Id == TrainerId)?.FullName;

        var today = clock.Today;
        var span = Math.Min(14, options.Value.MaxDaysAhead + 1);
        Days = Enumerable.Range(0, span).Select(today.AddDays).ToList();
        if (Date is null || Date < today || Date > Days[^1]) Date = today;

        if (TrainerId is { } id)
            Slots = await scheduling.GetAvailableSlotsAsync(id, Date.Value, ct);
    }
}

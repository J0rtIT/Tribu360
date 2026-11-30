using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

/// <summary>Disciplinas, horario semanal de clases y lista de asistencia por fecha.</summary>
public class ClasesModel(AppDbContext db, ClassBookingService classes, IBusinessClock clock) : AppPageModel
{
    public class ScheduleInput
    {
        [Required] public int DisciplineId { get; set; }
        public int? TrainerProfileId { get; set; }
        public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
        public TimeOnly StartTime { get; set; } = new(18, 0);
        [Range(15, 240, ErrorMessage = "Duración entre 15 y 240 minutos.")] public int DurationMinutes { get; set; } = 60;
        [Range(1, 200, ErrorMessage = "Cupo entre 1 y 200.")] public int Capacity { get; set; } = 12;
        [StringLength(80)] public string? Location { get; set; }

        public ScheduleChange ToChange() => new(DisciplineId, TrainerProfileId, DayOfWeek, StartTime, DurationMinutes, Capacity, Location);
    }


    [BindProperty] public ScheduleInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public DateOnly? Date { get; set; }

    /// <summary>Clase del horario que se está editando (si no, el formulario agrega una nueva).</summary>
    [BindProperty(SupportsGet = true)] public int? Edit { get; set; }

    public List<Discipline> Disciplines { get; private set; } = [];
    public List<ClassSchedule> Schedules { get; private set; } = [];
    public List<SelectListItem> Trainers { get; private set; } = [];
    public List<RosterClass> Roster { get; private set; } = [];
    public DateTime Now { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        await LoadAsync(ct);
        if (Edit is { } id && Schedules.FirstOrDefault(s => s.Id == id) is { } c)
            Input = new ScheduleInput
            {
                DisciplineId = c.DisciplineId, TrainerProfileId = c.TrainerProfileId, DayOfWeek = c.DayOfWeek, StartTime = c.StartTime,
                DurationMinutes = c.DurationMinutes, Capacity = c.Capacity, Location = c.Location
            };
        else Edit = null;
    }

    public async Task<IActionResult> OnPostDisciplineAsync(string name, string? description, CancellationToken ct)
    {
        name = name?.Trim() ?? "";
        if (name.Length is < 2 or > 60) Flash("Escribe un nombre de 2 a 60 caracteres.", false);
        else if (await db.Disciplines.AnyAsync(d => d.Name == name, ct)) Flash("Esa disciplina ya existe.", false);
        else
        {
            db.Disciplines.Add(new Discipline { Name = name, Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim() });
            await db.SaveChangesAsync(ct);
            Flash($"Disciplina {name} creada.");
        }
        return RedirectToPage(new { Date });
    }

    public async Task<IActionResult> OnPostRenameDisciplineAsync(int id, string? name, string? description, CancellationToken ct)
    {
        var r = await classes.UpdateDisciplineAsync(id, name, description, ct);
        Flash(r.Succeeded ? "Disciplina actualizada." : r.Error!, r.Succeeded);
        return RedirectToPage(new { Date });
    }

    public async Task<IActionResult> OnPostToggleDisciplineAsync(int id, CancellationToken ct)
    {
        var d = await db.Disciplines.FindAsync([id], ct);
        if (d is null) return NotFound();
        d.IsActive = !d.IsActive;
        await db.SaveChangesAsync(ct);
        Flash(d.IsActive ? $"{d.Name} visible en el horario." : $"{d.Name} oculta del horario.");
        return RedirectToPage(new { Date });
    }

    public async Task<IActionResult> OnPostScheduleAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        if (Edit is { } id)
        {
            var updated = await classes.UpdateScheduleAsync(id, Input.ToChange(), ct);
            if (!updated.Succeeded) { ModelState.AddModelError(string.Empty, updated.Error!); await LoadAsync(ct); return Page(); }
            Flash(updated.Value!);
            return RedirectToPage(new { Date, Edit = (int?)null });
        }

        var created = await classes.CreateScheduleAsync(Input.ToChange(), ct);
        if (!created.Succeeded) { ModelState.AddModelError(string.Empty, created.Error!); await LoadAsync(ct); return Page(); }
        Flash("Clase agregada al horario.");
        return RedirectToPage(new { Date });
    }

    public async Task<IActionResult> OnPostToggleScheduleAsync(int id, CancellationToken ct)
    {
        var c = await db.ClassSchedules.FindAsync([id], ct);
        if (c is null) return NotFound();
        c.IsActive = !c.IsActive;
        await db.SaveChangesAsync(ct);
        Flash(c.IsActive ? "Clase reactivada." : "Clase pausada. Las reservas existentes se mantienen.");
        return RedirectToPage(new { Date });
    }

    public async Task<IActionResult> OnPostAttendanceAsync(int bookingId, bool attended, CancellationToken ct)
    {
        var r = await classes.MarkAttendanceAsync(bookingId, attended, ct);
        Flash(r.Succeeded ? "Asistencia registrada." : r.Error!, r.Succeeded);
        return RedirectToPage(new { Date = Date?.ToString("yyyy-MM-dd") });
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        Now = clock.Now;
        Date ??= clock.Today;
        Disciplines = await db.Disciplines.AsNoTracking().OrderBy(d => d.Name).ToListAsync(ct);
        Schedules = await db.ClassSchedules.AsNoTracking().Include(c => c.Discipline).Include(c => c.TrainerProfile).ThenInclude(t => t!.User)
            .ToListAsync(ct);
        Schedules = Schedules.OrderBy(c => c.DayOfWeek.MondayIndex()).ThenBy(c => c.StartTime).ToList();
        Trainers = await db.Trainers.AsNoTracking().OrderBy(t => t.User.FullName)
            .Select(t => new SelectListItem(t.User.FullName, t.Id.ToString())).ToListAsync(ct);

        var day = Date.Value;
        var bookings = await db.ClassBookings.AsNoTracking().Include(b => b.Athlete)
            .Where(b => b.Date == day && b.Status != BookingStatus.Cancelada).ToListAsync(ct);
        Roster = Schedules.Where(s => s.DayOfWeek == day.DayOfWeek && s.IsActive)
            .Select(s => new RosterClass(s, bookings.Where(b => b.ClassScheduleId == s.Id).OrderBy(b => b.Athlete.FullName).ToList()))
            .ToList();
    }
}

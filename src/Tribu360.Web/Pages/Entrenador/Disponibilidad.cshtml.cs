using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;

namespace Tribu360.Web.Pages.Entrenador;

public class DisponibilidadModel(AppDbContext db) : AppPageModel
{
    public class SlotInput
    {
        public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
        [Required] public TimeOnly StartTime { get; set; } = new(6, 0);
        [Required] public TimeOnly EndTime { get; set; } = new(9, 0);
        [Range(1, 50, ErrorMessage = "El cupo va de 1 a 50.")] public int Capacity { get; set; } = 1;
    }

    public class SettingsInput
    {
        [Range(15, 240, ErrorMessage = "Entre 15 y 240 minutos.")] public int SessionMinutes { get; set; }
        public bool AcceptsBookings { get; set; }
        [StringLength(80)] public string Specialty { get; set; } = "";
        [StringLength(600)] public string? Bio { get; set; }
    }

    [BindProperty] public SlotInput Slot { get; set; } = new();
    [BindProperty] public SettingsInput Settings { get; set; } = new();
    public List<AvailabilitySlot> Slots { get; private set; } = [];
    public bool HasProfile { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var p = await LoadAsync(ct);
        if (p is not null)
            Settings = new SettingsInput { SessionMinutes = p.SessionMinutes, AcceptsBookings = p.AcceptsBookings, Specialty = p.Specialty, Bio = p.Bio };
    }

    public async Task<IActionResult> OnPostAddAsync(CancellationToken ct)
    {
        var p = await db.Trainers.Include(t => t.Availability).FirstOrDefaultAsync(t => t.UserId == UserId, ct);
        if (p is null) return Forbid();

        if (Slot.EndTime <= Slot.StartTime)
            Flash("La hora de fin debe ser posterior a la de inicio.", false);
        else if ((Slot.EndTime - Slot.StartTime).TotalMinutes < p.SessionMinutes)
            Flash($"El bloque debe durar al menos una sesión ({p.SessionMinutes} min).", false);
        else if (p.Availability.Any(a => a.DayOfWeek == Slot.DayOfWeek && a.StartTime < Slot.EndTime && a.EndTime > Slot.StartTime))
            Flash("Ese bloque se cruza con otro del mismo día.", false);
        else
        {
            p.Availability.Add(new AvailabilitySlot { DayOfWeek = Slot.DayOfWeek, StartTime = Slot.StartTime, EndTime = Slot.EndTime, Capacity = Slot.Capacity });
            await db.SaveChangesAsync(ct);
            Flash("Bloque agregado.");
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
    {
        var slot = await db.AvailabilitySlots.FirstOrDefaultAsync(s => s.Id == id && s.TrainerProfile.UserId == UserId, ct);
        if (slot is null) return NotFound();
        db.AvailabilitySlots.Remove(slot);
        await db.SaveChangesAsync(ct);
        Flash("Bloque eliminado. Las citas ya tomadas se mantienen.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSettingsAsync(CancellationToken ct)
    {
        var p = await db.Trainers.FirstOrDefaultAsync(t => t.UserId == UserId, ct);
        if (p is null) return Forbid();
        if (!ModelState.IsValid) { Flash("Revisa los datos del perfil.", false); return RedirectToPage(); }
        p.SessionMinutes = Settings.SessionMinutes;
        p.AcceptsBookings = Settings.AcceptsBookings;
        p.Specialty = Settings.Specialty.Trim();
        p.Bio = string.IsNullOrWhiteSpace(Settings.Bio) ? null : Settings.Bio.Trim();
        await db.SaveChangesAsync(ct);
        Flash("Perfil actualizado.");
        return RedirectToPage();
    }

    private async Task<TrainerProfile?> LoadAsync(CancellationToken ct)
    {
        var p = await db.Trainers.AsNoTracking().Include(t => t.Availability).FirstOrDefaultAsync(t => t.UserId == UserId, ct);
        HasProfile = p is not null;
        Slots = p?.Availability.OrderBy(a => ((int)a.DayOfWeek + 6) % 7).ThenBy(a => a.StartTime).ToList() ?? [];
        return p;
    }
}

using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public class SchedulingOptions
{
    /// <summary>Minutos mínimos de anticipación para pedir una cita.</summary>
    public int MinLeadMinutes { get; set; } = 60;

    /// <summary>Días hacia adelante en los que se puede reservar.</summary>
    public int MaxDaysAhead { get; set; } = 30;

    /// <summary>Horas antes del inicio en las que el atleta todavía puede cancelar.</summary>
    public int CancelWindowHours { get; set; } = 2;
}

public record SlotOption(DateTime Start, DateTime End, int Remaining, int Capacity);

public class SchedulingService(AppDbContext db, IBusinessClock clock, IOptions<SchedulingOptions> options)
{
    private readonly SchedulingOptions _opt = options.Value;

    /// <summary>Horarios libres de un entrenador para una fecha, según su disponibilidad semanal y las citas ya tomadas.</summary>
    public async Task<IReadOnlyList<SlotOption>> GetAvailableSlotsAsync(int trainerId, DateOnly date, CancellationToken ct = default)
    {
        var trainer = await db.Trainers.AsNoTracking()
            .Include(t => t.Availability)
            .FirstOrDefaultAsync(t => t.Id == trainerId && t.AcceptsBookings && t.User.IsActive, ct);
        if (trainer is null) return [];

        var now = clock.Now;
        var earliest = now.AddMinutes(_opt.MinLeadMinutes);
        if (date > DateOnly.FromDateTime(now).AddDays(_opt.MaxDaysAhead)) return [];

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);
        var booked = await db.Appointments.AsNoTracking()
            .Where(a => a.TrainerProfileId == trainerId && a.Start < dayEnd && a.End > dayStart
                        && (a.Status == AppointmentStatus.Solicitada || a.Status == AppointmentStatus.Confirmada))
            .Select(a => new { a.Start, a.End })
            .ToListAsync(ct);

        var session = TimeSpan.FromMinutes(trainer.SessionMinutes);
        var result = new List<SlotOption>();
        foreach (var block in trainer.Availability.Where(s => s.DayOfWeek == date.DayOfWeek).OrderBy(s => s.StartTime))
        {
            var blockEnd = date.ToDateTime(block.EndTime);
            for (var start = date.ToDateTime(block.StartTime); start + session <= blockEnd; start += session)
            {
                if (start < earliest) continue;
                var end = start + session;
                var taken = booked.Count(b => b.Start < end && b.End > start);
                var remaining = block.Capacity - taken;
                if (remaining > 0) result.Add(new SlotOption(start, end, remaining, block.Capacity));
            }
        }
        return result;
    }

    /// <summary>Solicita una cita. Valida horario, cupo y que el atleta no tenga otra cita a la misma hora.</summary>
    public Task<Result<Appointment>> RequestAsync(string athleteId, int trainerId, DateTime start, string? notes, CancellationToken ct = default) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(() => RequestCoreAsync(athleteId, trainerId, start, notes, ct));

    private async Task<Result<Appointment>> RequestCoreAsync(string athleteId, int trainerId, DateTime start, string? notes, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var slots = await GetAvailableSlotsAsync(trainerId, DateOnly.FromDateTime(start), ct);
        var slot = slots.FirstOrDefault(s => s.Start == start);
        if (slot is null)
            return Result<Appointment>.Fail("Ese horario ya no está disponible. Elige otro.");

        var clash = await db.Appointments.AnyAsync(a => a.AthleteId == athleteId
            && a.Start < slot.End && a.End > slot.Start
            && (a.Status == AppointmentStatus.Solicitada || a.Status == AppointmentStatus.Confirmada), ct);
        if (clash)
            return Result<Appointment>.Fail("Ya tienes otra cita en ese horario.");

        var appointment = new Appointment
        {
            AthleteId = athleteId,
            TrainerProfileId = trainerId,
            Start = slot.Start,
            End = slot.End,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            Status = AppointmentStatus.Solicitada,
            CreatedAt = clock.Now
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Result<Appointment>.Ok(appointment);
    }

    public async Task<Result> CancelByAthleteAsync(int appointmentId, string athleteId, CancellationToken ct = default)
    {
        var a = await db.Appointments.FirstOrDefaultAsync(x => x.Id == appointmentId && x.AthleteId == athleteId, ct);
        if (a is null) return Result.Fail("No encontramos esa cita.");
        if (!a.BlocksSlot) return Result.Fail("La cita ya no está activa.");
        if (a.Start - clock.Now < TimeSpan.FromHours(_opt.CancelWindowHours))
            return Result.Fail($"Solo puedes cancelar hasta {_opt.CancelWindowHours} horas antes. Escribe a tu entrenador.");

        a.Status = AppointmentStatus.Cancelada;
        a.CancelReason = "Cancelada por el atleta";
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    /// <summary>Cambia el estado de una cita desde la agenda del entrenador.</summary>
    public async Task<Result> UpdateByTrainerAsync(int appointmentId, int trainerId, AppointmentStatus status, string? reason, CancellationToken ct = default)
    {
        var a = await db.Appointments.FirstOrDefaultAsync(x => x.Id == appointmentId && x.TrainerProfileId == trainerId, ct);
        if (a is null) return Result.Fail("No encontramos esa cita.");

        var allowed = (a.Status, status) switch
        {
            (AppointmentStatus.Solicitada, AppointmentStatus.Confirmada) => true,
            (AppointmentStatus.Solicitada or AppointmentStatus.Confirmada, AppointmentStatus.Cancelada) => true,
            (AppointmentStatus.Confirmada, AppointmentStatus.Completada or AppointmentStatus.NoAsistio) => a.Start <= clock.Now,
            _ => false
        };
        if (!allowed) return Result.Fail("Ese cambio de estado no aplica a esta cita.");

        a.Status = status;
        if (status == AppointmentStatus.Cancelada)
            a.CancelReason = string.IsNullOrWhiteSpace(reason) ? "Cancelada por el entrenador" : reason.Trim();
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}

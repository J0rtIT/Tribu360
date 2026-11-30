using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public class BookingOptions
{
    /// <summary>Si es verdadero, solo los atletas solventes pueden apartar cupo.</summary>
    public bool RequireSolvency { get; set; } = true;

    /// <summary>Minutos antes del inicio en que se cierra la reserva.</summary>
    public int CloseMinutesBefore { get; set; } = 30;

    /// <summary>Horas antes del inicio en que todavía se puede cancelar o cambiar.</summary>
    public int ChangeWindowHours { get; set; } = 2;

    /// <summary>Días hacia adelante que se pueden reservar.</summary>
    public int MaxDaysAhead { get; set; } = 14;
}

/// <summary>Una clase del horario en una fecha concreta, con su ocupación.</summary>
public record ClassOccurrence(
    int ScheduleId, string Discipline, string? Trainer, string? Location,
    DateTime Start, DateTime End, int Capacity, int Booked, int? MyBookingId, bool IsOpen, bool CanChange)
{
    public int Remaining => Math.Max(0, Capacity - Booked);
    public bool IsFull => Booked >= Capacity;
}

public class ClassBookingService(AppDbContext db, IBusinessClock clock, FinanceService finance, IOptions<BookingOptions> options)
{
    private readonly BookingOptions _opt = options.Value;

    public BookingOptions Options => _opt;

    /// <summary>Clases de los días indicados, con ocupación y la reserva del atleta si la tiene.</summary>
    public async Task<IReadOnlyList<ClassOccurrence>> GetOccurrencesAsync(DateOnly from, int days, string? athleteId = null, CancellationToken ct = default)
    {
        var to = from.AddDays(days);
        var schedules = await db.ClassSchedules.AsNoTracking()
            .Include(c => c.Discipline).Include(c => c.TrainerProfile).ThenInclude(t => t!.User)
            .Where(c => c.IsActive && c.Discipline.IsActive).ToListAsync(ct);

        var bookings = await db.ClassBookings.AsNoTracking()
            .Where(b => b.Date >= from && b.Date < to && b.Status != BookingStatus.Cancelada)
            .Select(b => new { b.Id, b.ClassScheduleId, b.Date, b.AthleteId }).ToListAsync(ct);

        var now = clock.Now;
        var lastDay = DateOnly.FromDateTime(now).AddDays(_opt.MaxDaysAhead);
        var result = new List<ClassOccurrence>();
        for (var d = from; d < to; d = d.AddDays(1))
        {
            foreach (var c in schedules.Where(s => s.DayOfWeek == d.DayOfWeek).OrderBy(s => s.StartTime))
            {
                var taken = bookings.Where(b => b.ClassScheduleId == c.Id && b.Date == d).ToList();
                var mine = athleteId is null ? null : taken.FirstOrDefault(b => b.AthleteId == athleteId)?.Id;
                var start = d.ToDateTime(c.StartTime);
                var open = start - now >= TimeSpan.FromMinutes(_opt.CloseMinutesBefore) && d <= lastDay;
                var canChange = start - now >= TimeSpan.FromHours(_opt.ChangeWindowHours);
                result.Add(new ClassOccurrence(c.Id, c.Discipline.Name, c.TrainerProfile?.User.FullName, c.Location,
                    start, start.AddMinutes(c.DurationMinutes), c.Capacity, taken.Count, mine, open, canChange));
            }
        }
        return result;
    }

    /// <summary>Aparta un cupo. Valida fecha, cierre, solvencia, duplicado, choque de horario y cupo.</summary>
    public Task<Result<ClassBooking>> BookAsync(string athleteId, int scheduleId, DateOnly date, CancellationToken ct = default) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(() => BookCoreAsync(athleteId, scheduleId, date, ct));

    private async Task<Result<ClassBooking>> BookCoreAsync(string athleteId, int scheduleId, DateOnly date, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var check = await ValidateNewBookingAsync(athleteId, scheduleId, date, ignoreBookingId: null, ct);
        if (!check.Succeeded) return Result<ClassBooking>.Fail(check.Error!);

        var booking = new ClassBooking { AthleteId = athleteId, ClassScheduleId = scheduleId, Date = date, CreatedAt = clock.Now };
        db.ClassBookings.Add(booking);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Result<ClassBooking>.Ok(booking);
    }

    public async Task<Result> CancelAsync(int bookingId, string athleteId, CancellationToken ct = default)
    {
        var b = await db.ClassBookings.Include(x => x.ClassSchedule)
            .FirstOrDefaultAsync(x => x.Id == bookingId && x.AthleteId == athleteId, ct);
        if (b is null) return Result.Fail("No encontramos esa reserva.");
        if (b.Status != BookingStatus.Reservada) return Result.Fail("La reserva ya no está activa.");
        if (StartOf(b) - clock.Now < TimeSpan.FromHours(_opt.ChangeWindowHours))
            return Result.Fail($"Solo puedes cancelar hasta {_opt.ChangeWindowHours} horas antes de la clase.");

        b.Status = BookingStatus.Cancelada;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    /// <summary>Cambia una reserva a otra clase o fecha en una sola operación: si la nueva no se puede, la original se mantiene.</summary>
    public Task<Result<ClassBooking>> MoveAsync(int bookingId, string athleteId, int newScheduleId, DateOnly newDate, CancellationToken ct = default) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(() => MoveCoreAsync(bookingId, athleteId, newScheduleId, newDate, ct));

    private async Task<Result<ClassBooking>> MoveCoreAsync(int bookingId, string athleteId, int newScheduleId, DateOnly newDate, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var old = await db.ClassBookings.Include(x => x.ClassSchedule)
            .FirstOrDefaultAsync(x => x.Id == bookingId && x.AthleteId == athleteId, ct);
        if (old is null) return Result<ClassBooking>.Fail("No encontramos esa reserva.");
        if (old.Status != BookingStatus.Reservada) return Result<ClassBooking>.Fail("La reserva ya no está activa.");
        if (old.ClassScheduleId == newScheduleId && old.Date == newDate) return Result<ClassBooking>.Fail("Elige una clase distinta.");
        if (StartOf(old) - clock.Now < TimeSpan.FromHours(_opt.ChangeWindowHours))
            return Result<ClassBooking>.Fail($"Solo puedes cambiar hasta {_opt.ChangeWindowHours} horas antes de la clase.");

        var check = await ValidateNewBookingAsync(athleteId, newScheduleId, newDate, ignoreBookingId: old.Id, ct);
        if (!check.Succeeded) return Result<ClassBooking>.Fail(check.Error!);

        old.Status = BookingStatus.Cancelada;
        var booking = new ClassBooking { AthleteId = athleteId, ClassScheduleId = newScheduleId, Date = newDate, CreatedAt = clock.Now };
        db.ClassBookings.Add(booking);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Result<ClassBooking>.Ok(booking);
    }

    /// <summary>Registro de asistencia desde la lista de la clase (entrenador o administración).</summary>
    public async Task<Result> MarkAttendanceAsync(int bookingId, bool attended, CancellationToken ct = default)
    {
        var b = await db.ClassBookings.Include(x => x.ClassSchedule).FirstOrDefaultAsync(x => x.Id == bookingId, ct);
        if (b is null) return Result.Fail("No encontramos esa reserva.");
        if (b.Status == BookingStatus.Cancelada) return Result.Fail("La reserva está cancelada.");
        if (StartOf(b) > clock.Now) return Result.Fail("La asistencia se marca cuando la clase ya empezó.");
        b.Status = attended ? BookingStatus.Asistio : BookingStatus.NoAsistio;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    private static DateTime StartOf(ClassBooking b) => b.Date.ToDateTime(b.ClassSchedule.StartTime);

    private async Task<Result> ValidateNewBookingAsync(string athleteId, int scheduleId, DateOnly date, int? ignoreBookingId, CancellationToken ct)
    {
        var schedule = await db.ClassSchedules.Include(c => c.Discipline)
            .FirstOrDefaultAsync(c => c.Id == scheduleId && c.IsActive && c.Discipline.IsActive, ct);
        if (schedule is null || schedule.DayOfWeek != date.DayOfWeek)
            return Result.Fail("Esa clase no existe en la fecha elegida.");

        var now = clock.Now;
        var start = date.ToDateTime(schedule.StartTime);
        var end = start.AddMinutes(schedule.DurationMinutes);
        if (start - now < TimeSpan.FromMinutes(_opt.CloseMinutesBefore))
            return Result.Fail("La reserva para esa clase ya cerró.");
        if (date > DateOnly.FromDateTime(now).AddDays(_opt.MaxDaysAhead))
            return Result.Fail($"Solo se puede reservar con {_opt.MaxDaysAhead} días de anticipación.");

        if (_opt.RequireSolvency)
        {
            var account = await finance.GetAthleteAccountAsync(athleteId, ct);
            if (!account.IsSolvent || account.Membership!.PaidThrough < date)
                return Result.Fail(account.Membership is null
                    ? "Necesitas un plan activo para reservar. Escribe a la administración."
                    : $"Tu solvencia cubre hasta el {account.Membership.PaidThrough:dd/MM/yyyy}. Reporta tu pago para reservar después de esa fecha.");
        }

        var active = await db.ClassBookings.Include(b => b.ClassSchedule)
            .Where(b => b.AthleteId == athleteId && b.Date == date && b.Status == BookingStatus.Reservada && b.Id != ignoreBookingId)
            .ToListAsync(ct);
        if (active.Any(b => b.ClassScheduleId == scheduleId))
            return Result.Fail("Ya tienes cupo en esa clase.");
        if (active.Any(b => b.Date.ToDateTime(b.ClassSchedule.StartTime) < end && b.Date.ToDateTime(b.ClassSchedule.EndTime) > start))
            return Result.Fail("Ya tienes otra clase a esa hora.");

        var taken = await db.ClassBookings.CountAsync(b => b.ClassScheduleId == scheduleId && b.Date == date
            && b.Status != BookingStatus.Cancelada && b.Id != ignoreBookingId, ct);
        if (taken >= schedule.Capacity)
            return Result.Fail("La clase está llena. Elige otro horario.");

        return Result.Ok();
    }
}

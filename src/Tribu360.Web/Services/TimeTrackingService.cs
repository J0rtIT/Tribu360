using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public record StaffHours(string UserId, string FullName, double Hours, double ApprovedHours, decimal? HourlyRate, decimal EstimatedPay, int OpenEntries);

public class TimeTrackingService(AppDbContext db, IBusinessClock clock)
{
    /// <summary>Jornada máxima aceptada en un solo registro; más que eso suele ser un olvido de marcar la salida.</summary>
    public const int MaxShiftHours = 14;

    public Task<TimeEntry?> GetOpenEntryAsync(string userId, CancellationToken ct = default) =>
        db.TimeEntries.FirstOrDefaultAsync(t => t.UserId == userId && t.ClockOut == null, ct);

    public async Task<Result> ClockInAsync(string userId, string? notes, CancellationToken ct = default)
    {
        if (await GetOpenEntryAsync(userId, ct) is not null)
            return Result.Fail("Ya tienes una jornada abierta. Marca la salida primero.");

        db.TimeEntries.Add(new TimeEntry
        {
            UserId = userId,
            ClockIn = clock.Now,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        });
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> ClockOutAsync(string userId, CancellationToken ct = default)
    {
        var open = await GetOpenEntryAsync(userId, ct);
        if (open is null) return Result.Fail("No tienes una jornada abierta.");

        var now = clock.Now;
        var maxEnd = open.ClockIn.AddHours(MaxShiftHours);
        open.ClockOut = now > maxEnd ? maxEnd : now;
        if (now > maxEnd)
            open.Notes = $"{open.Notes} [Salida ajustada a {MaxShiftHours} h: revisar]".Trim();
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> SetApprovalAsync(int entryId, bool approved, CancellationToken ct = default)
    {
        var e = await db.TimeEntries.FirstOrDefaultAsync(t => t.Id == entryId, ct);
        if (e is null) return Result.Fail("No encontramos ese registro.");
        if (e.ClockOut is null) return Result.Fail("No se puede aprobar una jornada abierta.");
        e.Approved = approved;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<IReadOnlyList<StaffHours>> GetSummaryAsync(DateOnly from, DateOnly toInclusive, CancellationToken ct = default)
    {
        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = toInclusive.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var entries = await db.TimeEntries.AsNoTracking().Include(t => t.User)
            .Where(t => t.ClockIn >= start && t.ClockIn < end).ToListAsync(ct);

        return entries.GroupBy(e => e.User)
            .Select(g =>
            {
                var approved = g.Where(e => e.Approved).Sum(e => e.Hours);
                return new StaffHours(g.Key.Id, g.Key.FullName,
                    Math.Round(g.Sum(e => e.Hours), 2), Math.Round(approved, 2), g.Key.HourlyRate,
                    decimal.Round((decimal)approved * (g.Key.HourlyRate ?? 0), 2),
                    g.Count(e => e.ClockOut is null));
            })
            .OrderBy(s => s.FullName).ToList();
    }
}

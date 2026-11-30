using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public record PaymentInput(decimal Amount, Currency Currency, PaymentMethod Method, PaymentConcept Concept, string? Reference, DateOnly PaidOn);

public record AthleteAccount(Membership? Membership, bool IsSolvent, int DaysLeft, int PendingPayments, decimal PendingAmount);

public record CurrencyTotals(Currency Currency, decimal Income, decimal Expenses)
{
    public decimal Net => Income - Expenses;
}

public record MonthlySummary(
    int Year, int Month,
    IReadOnlyList<CurrencyTotals> Totals,
    IReadOnlyDictionary<ExpenseCategory, decimal> ExpensesByCategory,
    int PendingPayments,
    double ApprovedStaffHours,
    decimal EstimatedPayroll);

public class FinanceService(AppDbContext db, IBusinessClock clock)
{
    private static bool NeedsReference(PaymentMethod m) => m != PaymentMethod.Efectivo;

    /// <summary>El atleta reporta un pago. Queda pendiente hasta que la administración lo concilie.</summary>
    public async Task<Result<Payment>> SubmitPaymentAsync(string athleteId, PaymentInput input, CancellationToken ct = default)
    {
        if (input.Amount <= 0) return Result<Payment>.Fail("El monto debe ser mayor que cero.");
        if (input.PaidOn > clock.Today) return Result<Payment>.Fail("La fecha del pago no puede ser futura.");

        var reference = input.Reference?.Trim();
        if (NeedsReference(input.Method) && string.IsNullOrWhiteSpace(reference))
            return Result<Payment>.Fail("Indica el número de referencia del pago.");

        if (!string.IsNullOrWhiteSpace(reference))
        {
            var duplicate = await db.Payments.AnyAsync(p => p.Method == input.Method && p.Reference == reference
                && p.Status != PaymentStatus.Rechazado, ct);
            if (duplicate) return Result<Payment>.Fail("Esa referencia ya fue reportada.");
        }

        var payment = new Payment
        {
            AthleteId = athleteId,
            Amount = decimal.Round(input.Amount, 2),
            Currency = input.Currency,
            Method = input.Method,
            Concept = input.Concept,
            Reference = string.IsNullOrWhiteSpace(reference) ? null : reference,
            PaidOn = input.PaidOn,
            CreatedAt = clock.Now
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync(ct);
        return Result<Payment>.Ok(payment);
    }

    /// <summary>
    /// Concilia o rechaza un pago pendiente. Una mensualidad conciliada en la moneda del plan
    /// extiende la solvencia del atleta un mes por cada cuota completa pagada.
    /// </summary>
    public async Task<Result<string>> ReconcileAsync(int paymentId, string reviewerId, bool approve, string? note, CancellationToken ct = default)
    {
        var p = await db.Payments.FirstOrDefaultAsync(x => x.Id == paymentId, ct);
        if (p is null) return Result<string>.Fail("No encontramos ese pago.");
        if (p.Status != PaymentStatus.Pendiente) return Result<string>.Fail("Ese pago ya fue revisado.");
        if (!approve && string.IsNullOrWhiteSpace(note)) return Result<string>.Fail("Indica el motivo del rechazo.");

        p.Status = approve ? PaymentStatus.Conciliado : PaymentStatus.Rechazado;
        p.ReviewedById = reviewerId;
        p.ReviewedAt = clock.Now;
        p.ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        var message = approve ? "Pago conciliado." : "Pago rechazado.";
        if (approve && p.Concept == PaymentConcept.Mensualidad)
        {
            var membership = await db.Memberships.Include(m => m.Plan)
                .Where(m => m.AthleteId == p.AthleteId).OrderByDescending(m => m.PaidThrough).FirstOrDefaultAsync(ct);
            if (membership is null)
                message += " El atleta no tiene plan asignado: asígnale uno para actualizar su solvencia.";
            else if (membership.Plan.Currency != p.Currency || membership.Plan.MonthlyFee <= 0)
                message += " La moneda no coincide con la del plan: actualiza la solvencia a mano.";
            else
            {
                var months = (int)decimal.Floor(p.Amount / membership.Plan.MonthlyFee);
                if (months > 0)
                {
                    var from = membership.PaidThrough >= clock.Today ? membership.PaidThrough : clock.Today;
                    membership.PaidThrough = from.AddMonths(months);
                    message += $" Solvente hasta el {membership.PaidThrough:dd/MM/yyyy}.";
                }
                else message += " El monto no cubre una cuota completa.";
            }
        }

        await db.SaveChangesAsync(ct);
        return Result<string>.Ok(message);
    }

    public async Task<AthleteAccount> GetAthleteAccountAsync(string athleteId, CancellationToken ct = default)
    {
        var membership = await db.Memberships.AsNoTracking().Include(m => m.Plan)
            .Where(m => m.AthleteId == athleteId).OrderByDescending(m => m.PaidThrough).FirstOrDefaultAsync(ct);
        var pending = await db.Payments.AsNoTracking()
            .Where(p => p.AthleteId == athleteId && p.Status == PaymentStatus.Pendiente)
            .Select(p => p.Amount).ToListAsync(ct);

        var today = clock.Today;
        var solvent = membership is not null && membership.PaidThrough >= today;
        var days = membership is null ? 0 : membership.PaidThrough.DayNumber - today.DayNumber;
        return new AthleteAccount(membership, solvent, days, pending.Count, pending.Sum());
    }

    public async Task<MonthlySummary> GetMonthlySummaryAsync(int year, int month, CancellationToken ct = default)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1);

        var income = await db.Payments.AsNoTracking()
            .Where(p => p.Status == PaymentStatus.Conciliado && p.PaidOn >= from && p.PaidOn < to)
            .Select(p => new { p.Currency, p.Amount }).ToListAsync(ct);
        var expenses = await db.Expenses.AsNoTracking()
            .Where(e => e.Date >= from && e.Date < to)
            .Select(e => new { e.Currency, e.Category, e.Amount }).ToListAsync(ct);
        var pending = await db.Payments.CountAsync(p => p.Status == PaymentStatus.Pendiente, ct);

        var totals = Enum.GetValues<Currency>()
            .Select(c => new CurrencyTotals(c,
                income.Where(i => i.Currency == c).Sum(i => i.Amount),
                expenses.Where(e => e.Currency == c).Sum(e => e.Amount)))
            .ToList();

        var byCategory = expenses.Where(e => e.Currency == Currency.USD)
            .GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.ToDateTime(TimeOnly.MinValue);
        var entries = await db.TimeEntries.AsNoTracking().Include(t => t.User)
            .Where(t => t.Approved && t.ClockOut != null && t.ClockIn >= start && t.ClockIn < end)
            .ToListAsync(ct);
        var hours = entries.Sum(e => e.Hours);
        var payroll = entries.Sum(e => (decimal)e.Hours * (e.User.HourlyRate ?? 0));

        return new MonthlySummary(year, month, totals, byCategory, pending, Math.Round(hours, 2), decimal.Round(payroll, 2));
    }
}

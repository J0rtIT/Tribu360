using System.Data;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;

namespace Tribu360.Web.Services;

public record PaymentInput(decimal Amount, Currency Currency, PaymentMethod Method, PaymentConcept Concept, string? Reference, DateOnly PaidOn);

public record AthleteAccount(Membership? Membership, bool IsSolvent, int DaysLeft, int PendingPayments, decimal PendingAmount);

public record CurrencyTotals(Currency Currency, decimal Income, decimal Expenses)
{
    public decimal Net => Income - Expenses;
}

/// <summary>
/// Totales del mes llevados a dólares. Los pagos usan la tasa fijada al conciliarlos; los gastos en bolívares,
/// la tasa vigente en su fecha. <see cref="Unconverted"/> cuenta los movimientos en bolívares sin tasa disponible,
/// que quedan fuera del consolidado hasta que se registre la tasa.
/// </summary>
public record ConsolidatedUsd(decimal Income, decimal Expenses, int Unconverted)
{
    public decimal Net => Income - Expenses;
}

public record MonthlySummary(
    int Year, int Month,
    IReadOnlyList<CurrencyTotals> Totals,
    ConsolidatedUsd Consolidated,
    IReadOnlyDictionary<ExpenseCategory, decimal> ExpensesByCategoryUsd,
    int PendingPayments,
    double ApprovedStaffHours,
    decimal EstimatedPayroll);

public class FinanceService(AppDbContext db, IBusinessClock clock, ExchangeRateService rates, NotificationService notifications)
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

        var athleteName = await db.Users.Where(u => u.Id == athleteId).Select(u => u.FullName).FirstOrDefaultAsync(ct);
        await notifications.QueueForRoleAsync(Roles.Admin, "Pago por conciliar",
            $"{athleteName} reportó {Display.Money(payment.Amount, payment.Currency)} ({payment.Method.Label()}).",
            "/Admin/Pagos", exceptUserId: athleteId, ct: ct);

        await db.SaveChangesAsync(ct);
        return Result<Payment>.Ok(payment);
    }

    /// <summary>
    /// Concilia o rechaza un pago pendiente. Al conciliar fija la tasa del día del pago y su equivalente en dólares;
    /// un pago en bolívares sin tasa registrada para esa fecha no se concilia. Una mensualidad extiende la solvencia
    /// un mes por cada cuota completa, comparando en dólares con el margen de <see cref="ExchangeRateOptions.TolerancePercent"/>.
    /// </summary>
    /// <remarks>
    /// Todo ocurre en una transacción que empieza reclamando el pago con un UPDATE condicional
    /// (solo si sigue pendiente): si llegan dos revisiones a la vez, por ejemplo un doble clic, una sola
    /// gana y la otra recibe «ya fue revisado», así la solvencia no se extiende dos veces.
    /// </remarks>
    public Task<Result<string>> ReconcileAsync(int paymentId, string reviewerId, bool approve, string? note, CancellationToken ct = default) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(() => ReconcileCoreAsync(paymentId, reviewerId, approve, note, ct));

    private async Task<Result<string>> ReconcileCoreAsync(int paymentId, string reviewerId, bool approve, string? note, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var pending = await db.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == paymentId, ct);
        if (pending is null) return Result<string>.Fail("No encontramos ese pago.");
        if (pending.Status != PaymentStatus.Pendiente) return Result<string>.Fail("Ese pago ya fue revisado.");
        if (!approve && string.IsNullOrWhiteSpace(note)) return Result<string>.Fail("Indica el motivo del rechazo.");

        RateQuote? quote = null;
        if (approve)
        {
            quote = await rates.GetRateAsync(pending.PaidOn, ct);
            if (pending.Currency == Currency.VES && quote is null)
                return Result<string>.Fail($"No hay tasa de cambio registrada para el {pending.PaidOn:dd/MM/yyyy} ni días anteriores. Regístrala en Tasa de cambio y vuelve a conciliar.");
        }

        var target = approve ? PaymentStatus.Conciliado : PaymentStatus.Rechazado;
        var claimed = await db.Payments.Where(x => x.Id == paymentId && x.Status == PaymentStatus.Pendiente)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, target), ct);
        if (claimed == 0) return Result<string>.Fail("Ese pago ya fue revisado.");

        var p = await db.Payments.FirstAsync(x => x.Id == paymentId, ct);
        var money = Display.Money(p.Amount, p.Currency);
        if (!approve)
        {
            Review(p, PaymentStatus.Rechazado, reviewerId, note);
            notifications.Queue(p.AthleteId, "Pago rechazado", $"Tu pago de {money} del {p.PaidOn:dd/MM} fue rechazado: {p.ReviewNote}", "/Atleta/Pagos");
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Result<string>.Ok("Pago rechazado.");
        }

        Review(p, PaymentStatus.Conciliado, reviewerId, note);
        p.RateVesPerUsd = quote?.VesPerUsd;
        p.AmountUsd = ExchangeRateService.ToUsd(p.Amount, p.Currency, quote?.VesPerUsd);

        var message = "Pago conciliado.";
        if (p.Currency == Currency.VES) message += $" Equivale a {Display.Money(p.AmountUsd!.Value, Currency.USD)} a {quote!.VesPerUsd.ToString("N2", Display.Es)} Bs/USD.";
        var athleteNote = $"Tu pago de {money} del {p.PaidOn:dd/MM} fue conciliado.";

        if (p.Concept == PaymentConcept.Mensualidad)
        {
            var membership = await db.Memberships.Include(m => m.Plan)
                .Where(m => m.AthleteId == p.AthleteId).OrderByDescending(m => m.PaidThrough).FirstOrDefaultAsync(ct);
            var feeUsd = membership is null ? null : ExchangeRateService.ToUsd(membership.Plan.MonthlyFee, membership.Plan.Currency, quote?.VesPerUsd);

            if (membership is null)
                message += " El atleta no tiene plan asignado: asígnale uno para actualizar su solvencia.";
            else if (feeUsd is not > 0 || p.AmountUsd is null)
                message += " No hay tasa para comparar el pago con la cuota del plan: actualiza la solvencia a mano.";
            else
            {
                var months = (int)decimal.Floor(p.AmountUsd.Value / feeUsd.Value + rates.Options.TolerancePercent / 100m);
                if (months > 0)
                {
                    var from = membership.PaidThrough >= clock.Today ? membership.PaidThrough : clock.Today;
                    membership.PaidThrough = from.AddMonths(months);
                    message += $" Solvente hasta el {membership.PaidThrough:dd/MM/yyyy}.";
                    athleteNote += $" Quedas solvente hasta el {membership.PaidThrough:dd/MM/yyyy}.";
                }
                else message += " El monto no cubre una cuota completa.";
            }
        }

        notifications.Queue(p.AthleteId, "Pago conciliado", athleteNote, "/Atleta/Pagos");
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Result<string>.Ok(message);
    }

    private void Review(Payment p, PaymentStatus status, string reviewerId, string? note)
    {
        p.Status = status;
        p.ReviewedById = reviewerId;
        p.ReviewedAt = clock.Now;
        p.ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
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
            .Select(p => new { p.Currency, p.Amount, p.AmountUsd, p.PaidOn }).ToListAsync(ct);
        var expenses = await db.Expenses.AsNoTracking()
            .Where(e => e.Date >= from && e.Date < to)
            .Select(e => new { e.Currency, e.Category, e.Amount, e.Date }).ToListAsync(ct);
        var pending = await db.Payments.CountAsync(p => p.Status == PaymentStatus.Pendiente, ct);

        var totals = Enum.GetValues<Currency>()
            .Select(c => new CurrencyTotals(c,
                income.Where(i => i.Currency == c).Sum(i => i.Amount),
                expenses.Where(e => e.Currency == c).Sum(e => e.Amount)))
            .ToList();

        var table = await rates.LoadTableAsync(to.AddDays(-1), ct);
        var incomeUsd = income.Select(i => i.AmountUsd ?? table.ToUsd(i.Amount, i.Currency, i.PaidOn)).ToList();
        var expensesUsd = expenses.Select(e => (e.Category, Usd: table.ToUsd(e.Amount, e.Currency, e.Date))).ToList();
        var consolidated = new ConsolidatedUsd(
            incomeUsd.Sum(v => v ?? 0),
            expensesUsd.Sum(e => e.Usd ?? 0),
            incomeUsd.Count(v => v is null) + expensesUsd.Count(e => e.Usd is null));

        var byCategory = expensesUsd.Where(e => e.Usd is not null)
            .GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.Sum(e => e.Usd!.Value));

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.ToDateTime(TimeOnly.MinValue);
        var entries = await db.TimeEntries.AsNoTracking().Include(t => t.User)
            .Where(t => t.Approved && t.ClockOut != null && t.ClockIn >= start && t.ClockIn < end)
            .ToListAsync(ct);
        var hours = entries.Sum(e => e.Hours);
        var payroll = entries.Sum(e => (decimal)e.Hours * (e.User.HourlyRate ?? 0));

        return new MonthlySummary(year, month, totals, consolidated, byCategory, pending, Math.Round(hours, 2), decimal.Round(payroll, 2));
    }
}

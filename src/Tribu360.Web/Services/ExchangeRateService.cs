using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

public class ExchangeRateOptions
{
    public const string Section = "ExchangeRate";

    /// <summary>Días que una tasa se considera vigente antes de avisar a la administración.</summary>
    [Range(1, 30)]
    public int MaxAgeDays { get; set; } = 3;

    /// <summary>
    /// Margen aceptado al convertir un pago en bolívares contra una cuota en dólares
    /// (redondeos del banco o de la tasa). 1 significa que un pago del 99 % cubre la cuota.
    /// </summary>
    [Range(0, 10)]
    public decimal TolerancePercent { get; set; } = 1m;

    [Required, StringLength(40)]
    public string DefaultSource { get; set; } = "BCV";
}

/// <summary>Tasa aplicable en una fecha y si ya está vencida respecto a hoy.</summary>
public record RateQuote(DateOnly Date, decimal VesPerUsd, string Source, bool IsStale);

/// <summary>
/// Tasas cargadas en memoria para convertir muchos montos sin consultar la base por cada fecha.
/// Para cada fecha usa la última tasa registrada en o antes de ese día.
/// </summary>
public sealed class RateTable
{
    private readonly DateOnly[] _dates;
    private readonly decimal[] _rates;

    public RateTable(IEnumerable<ExchangeRate> rates)
    {
        var ordered = rates.OrderBy(r => r.Date).ToArray();
        _dates = ordered.Select(r => r.Date).ToArray();
        _rates = ordered.Select(r => r.VesPerUsd).ToArray();
    }

    public decimal? RateOn(DateOnly date)
    {
        var i = Array.BinarySearch(_dates, date);
        if (i < 0) i = ~i - 1;
        return i >= 0 ? _rates[i] : null;
    }

    /// <summary>Monto en dólares, o null si es en bolívares y no hay tasa para esa fecha.</summary>
    public decimal? ToUsd(decimal amount, Currency currency, DateOnly date) =>
        ExchangeRateService.ToUsd(amount, currency, RateOn(date));
}

public class ExchangeRateService(AppDbContext db, IBusinessClock clock, IOptions<ExchangeRateOptions> options)
{
    public ExchangeRateOptions Options => options.Value;

    public static decimal? ToUsd(decimal amount, Currency currency, decimal? vesPerUsd) => currency switch
    {
        Currency.USD => amount,
        Currency.VES when vesPerUsd is > 0 => decimal.Round(amount / vesPerUsd.Value, 2),
        _ => null
    };

    public static decimal? ToVes(decimal amount, Currency currency, decimal? vesPerUsd) => currency switch
    {
        Currency.VES => amount,
        Currency.USD when vesPerUsd is > 0 => decimal.Round(amount * vesPerUsd.Value, 2),
        _ => null
    };

    /// <summary>Tasa que rige en <paramref name="date"/>: la última registrada en o antes de ese día.</summary>
    public async Task<RateQuote?> GetRateAsync(DateOnly date, CancellationToken ct = default)
    {
        var rate = await db.ExchangeRates.AsNoTracking()
            .Where(r => r.Date <= date).OrderByDescending(r => r.Date).FirstOrDefaultAsync(ct);
        return rate is null ? null : Quote(rate);
    }

    public Task<RateQuote?> GetCurrentAsync(CancellationToken ct = default) => GetRateAsync(clock.Today, ct);

    /// <summary>Todas las tasas hasta <paramref name="until"/>, listas para convertir en lote.</summary>
    public async Task<RateTable> LoadTableAsync(DateOnly until, CancellationToken ct = default) =>
        new(await db.ExchangeRates.AsNoTracking().Where(r => r.Date <= until).ToListAsync(ct));

    public Task<List<ExchangeRate>> GetHistoryAsync(int take = 30, CancellationToken ct = default) =>
        db.ExchangeRates.AsNoTracking().OrderByDescending(r => r.Date).Take(take).ToListAsync(ct);

    /// <summary>Registra o corrige la tasa de un día.</summary>
    public async Task<Result<ExchangeRate>> SetAsync(DateOnly date, decimal vesPerUsd, string? source, string userId, CancellationToken ct = default)
    {
        if (vesPerUsd <= 0) return Result<ExchangeRate>.Fail("La tasa debe ser mayor que cero.");
        if (vesPerUsd > 1_000_000) return Result<ExchangeRate>.Fail("La tasa parece fuera de rango; revisa los decimales.");
        if (date > clock.Today) return Result<ExchangeRate>.Fail("No se puede registrar una tasa de una fecha futura.");

        var src = string.IsNullOrWhiteSpace(source) ? Options.DefaultSource : source.Trim();
        if (src.Length > 40) return Result<ExchangeRate>.Fail("La fuente admite hasta 40 caracteres.");

        var rate = await db.ExchangeRates.FirstOrDefaultAsync(r => r.Date == date, ct);
        if (rate is null)
        {
            rate = new ExchangeRate { Date = date };
            db.ExchangeRates.Add(rate);
        }
        rate.VesPerUsd = decimal.Round(vesPerUsd, 4);
        rate.Source = src;
        rate.RecordedById = userId;
        rate.RecordedAt = clock.Now;
        await db.SaveChangesAsync(ct);
        return Result<ExchangeRate>.Ok(rate);
    }

    private RateQuote Quote(ExchangeRate r) =>
        new(r.Date, r.VesPerUsd, r.Source, clock.Today.DayNumber - r.Date.DayNumber > Options.MaxAgeDays);
}

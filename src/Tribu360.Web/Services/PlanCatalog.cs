using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

/// <summary>Un plan tal como se define en appsettings.json (sección Plans:Items).</summary>
public class PlanDefinition
{
    [Required, RegularExpression("^[a-z0-9-]{2,40}$", ErrorMessage = "La clave usa minúsculas, números o guiones (2 a 40).")]
    public string Key { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal MonthlyFee { get; set; }

    public Currency Currency { get; set; } = Currency.USD;

    [Range(1, 14)]
    public int SessionsPerWeek { get; set; } = 3;

    public bool IsActive { get; set; } = true;
}

public class PlansOptions
{
    public const string Section = "Plans";

    /// <summary>Cantidad de planes que la tribu ofrece; la configuración debe definir exactamente esta cantidad.</summary>
    public int ExpectedCount { get; set; } = 3;

    public List<PlanDefinition> Items { get; set; } = [];
}

/// <summary>Valida la sección Plans al arrancar y en cada cambio del archivo.</summary>
public sealed class PlansOptionsValidator : IValidateOptions<PlansOptions>
{
    public ValidateOptionsResult Validate(string? name, PlansOptions options)
    {
        var errors = new List<string>();
        if (options.Items.Count != options.ExpectedCount)
            errors.Add($"Plans:Items debe tener {options.ExpectedCount} planes y tiene {options.Items.Count}.");

        foreach (var (plan, i) in options.Items.Select((p, i) => (p, i)))
        {
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(plan, new ValidationContext(plan), results, validateAllProperties: true))
                errors.AddRange(results.Select(r => $"Plans:Items:{i} ({plan.Key}): {r.ErrorMessage}"));
        }

        var duplicated = options.Items.GroupBy(p => p.Key, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicated.Count > 0)
            errors.Add($"Claves de plan repetidas: {string.Join(", ", duplicated)}.");

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}

public record PlanSyncResult(int Added, int Updated, int Deactivated);

/// <summary>
/// Sincroniza la tabla de planes con la configuración. Los planes se identifican por <see cref="MembershipPlan.Key"/>:
/// se crean los nuevos, se actualizan nombre, precio y demás datos de los existentes, y se desactivan (sin borrar)
/// los que ya no están en la configuración, porque hay membresías que los referencian.
/// </summary>
public class PlanCatalog(AppDbContext db, IOptionsMonitor<PlansOptions> options, ILogger<PlanCatalog> logger)
{
    public async Task<PlanSyncResult> SyncAsync(CancellationToken ct = default)
    {
        var configured = options.CurrentValue.Items;
        var existing = await db.MembershipPlans.ToListAsync(ct);
        int added = 0, updated = 0, deactivated = 0;

        foreach (var def in configured)
        {
            var plan = existing.FirstOrDefault(p => string.Equals(p.Key, def.Key, StringComparison.OrdinalIgnoreCase));
            if (plan is null)
            {
                db.MembershipPlans.Add(Apply(new MembershipPlan { Key = def.Key }, def));
                added++;
            }
            else if (Differs(plan, def))
            {
                Apply(plan, def);
                updated++;
            }
        }

        foreach (var plan in existing.Where(p => p.IsActive && !configured.Any(d => string.Equals(d.Key, p.Key, StringComparison.OrdinalIgnoreCase))))
        {
            plan.IsActive = false;
            deactivated++;
        }

        if (added + updated + deactivated > 0)
        {
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Planes sincronizados con la configuración: {Added} nuevos, {Updated} actualizados, {Deactivated} desactivados.", added, updated, deactivated);
        }
        return new PlanSyncResult(added, updated, deactivated);
    }

    public Task<MembershipPlan?> FindByKeyAsync(string key, CancellationToken ct = default) =>
        db.MembershipPlans.FirstOrDefaultAsync(p => p.Key == key, ct);

    private static MembershipPlan Apply(MembershipPlan plan, PlanDefinition def)
    {
        plan.Key = def.Key;
        plan.Name = def.Name.Trim();
        plan.Description = string.IsNullOrWhiteSpace(def.Description) ? null : def.Description.Trim();
        plan.MonthlyFee = decimal.Round(def.MonthlyFee, 2);
        plan.Currency = def.Currency;
        plan.SessionsPerWeek = def.SessionsPerWeek;
        plan.IsActive = def.IsActive;
        return plan;
    }

    private static bool Differs(MembershipPlan p, PlanDefinition d) =>
        p.Name != d.Name.Trim() || p.Description != (string.IsNullOrWhiteSpace(d.Description) ? null : d.Description.Trim())
        || p.MonthlyFee != decimal.Round(d.MonthlyFee, 2) || p.Currency != d.Currency
        || p.SessionsPerWeek != d.SessionsPerWeek || p.IsActive != d.IsActive;
}

/// <summary>
/// Vuelve a sincronizar los planes cuando cambia appsettings.json con la aplicación en marcha,
/// así un cambio de precio se aplica sin reiniciar. Si el archivo editado no es válido, se registra el error
/// y se conservan los planes vigentes.
/// </summary>
public sealed class PlanCatalogWatcher(IServiceScopeFactory scopes, IOptionsMonitor<PlansOptions> options, ILogger<PlanCatalogWatcher> logger) : IHostedService, IDisposable
{
    private IDisposable? _subscription;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private CancellationTokenSource? _debounce;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _subscription = options.OnChange(_ => Schedule());
        return Task.CompletedTask;
    }

    // El archivo suele guardarse en varias escrituras: se espera un momento y se sincroniza una sola vez.
    private void Schedule()
    {
        _debounce?.Cancel();
        var cts = _debounce = new CancellationTokenSource();
        _ = Task.Delay(TimeSpan.FromMilliseconds(500), cts.Token).ContinueWith(async t =>
        {
            if (t.IsCanceled) return;
            await _gate.WaitAsync();
            try
            {
                using var scope = scopes.CreateScope();
                await scope.ServiceProvider.GetRequiredService<PlanCatalog>().SyncAsync();
            }
            catch (OptionsValidationException ex)
            {
                logger.LogError("La sección Plans de appsettings.json no es válida; se conservan los planes actuales. {Errors}", string.Join(" ", ex.Failures));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "No se pudieron sincronizar los planes tras el cambio de configuración.");
            }
            finally { _gate.Release(); }
        }, TaskScheduler.Default);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _debounce?.Cancel();
        _subscription?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _subscription?.Dispose();
        _debounce?.Dispose();
        _gate.Dispose();
    }
}

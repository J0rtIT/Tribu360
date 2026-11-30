namespace Tribu360.Web.Services;

/// <summary>
/// Hora local del negocio. Las citas y los registros de tiempo se guardan en hora local
/// de la sede (por defecto America/Caracas, UTC-4), que es como las lee el personal.
/// </summary>
public interface IBusinessClock
{
    DateTime Now { get; }
    DateOnly Today => DateOnly.FromDateTime(Now);
}

public sealed class BusinessClock : IBusinessClock
{
    private readonly TimeProvider _time;
    private readonly TimeZoneInfo _zone;

    public BusinessClock(TimeProvider time, IConfiguration configuration)
    {
        _time = time;
        var zoneId = configuration["Business:TimeZone"] ?? "America/Caracas";
        _zone = TimeZoneInfo.TryFindSystemTimeZoneById(zoneId, out var zone) ? zone : TimeZoneInfo.Utc;
    }

    public DateTime Now => DateTime.SpecifyKind(
        TimeZoneInfo.ConvertTimeFromUtc(_time.GetUtcNow().UtcDateTime, _zone), DateTimeKind.Unspecified);
}

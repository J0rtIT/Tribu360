namespace Tribu360.Web.Infrastructure;

/// <summary>Semanas de lunes a domingo, como se organiza el gimnasio.</summary>
public static class DateExtensions
{
    /// <summary>Posición del día con el lunes como 0 y el domingo como 6.</summary>
    public static int MondayIndex(this DayOfWeek day) => ((int)day + 6) % 7;

    public static DateOnly StartOfWeek(this DateOnly date) => date.AddDays(-date.DayOfWeek.MondayIndex());
}

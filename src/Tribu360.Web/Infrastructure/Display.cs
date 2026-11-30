using System.Globalization;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Infrastructure;

/// <summary>Textos y formatos en español para la interfaz.</summary>
public static class Display
{
    public static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-VE");

    public static string Money(decimal amount, Currency currency)
    {
        var sign = amount < 0 ? "-" : "";
        var value = Math.Abs(amount).ToString("N2", Es);
        return currency == Currency.VES ? $"{sign}Bs. {value}" : $"{sign}${value}";
    }

    /// <summary>Precio en dólares con su equivalente en bolívares a la tasa indicada, para mostrar debajo del precio.</summary>
    public static string? VesEquivalent(decimal amount, Currency currency, Services.RateQuote? rate) =>
        currency != Currency.USD || rate is null ? null
        : $"≈ {Money(decimal.Round(amount * rate.VesPerUsd, 2), Currency.VES)} a tasa {rate.Source} del {rate.Date:dd/MM}";

    public static string Day(DateOnly d) => d.ToString("ddd d MMM", Es);
    public static string Day(DateTime d) => d.ToString("ddd d MMM", Es);
    public static string Time(DateTime d) => d.ToString("h:mm tt", Es).ToLowerInvariant();
    public static string LongDate(DateOnly d) => d.ToString("dddd d 'de' MMMM", Es);
    public static string DayName(DayOfWeek d) => Es.DateTimeFormat.GetDayName(d);

    public static string Label(this PaymentMethod m) => m switch
    {
        PaymentMethod.PagoMovil => "Pago móvil",
        PaymentMethod.PuntoDeVenta => "Punto de venta",
        _ => m.ToString()
    };

    public static string Label(this PaymentConcept c) => c switch
    {
        PaymentConcept.SesionPersonal => "Sesión personal",
        _ => c.ToString()
    };

    public static string Label(this AppointmentStatus s) => s switch
    {
        AppointmentStatus.NoAsistio => "No asistió",
        _ => s.ToString()
    };

    public static string Label(this ExpenseCategory c) => c switch
    {
        ExpenseCategory.Nomina => "Nómina",
        _ => c.ToString()
    };

    public static string Tone(this AppointmentStatus s) => s switch
    {
        AppointmentStatus.Confirmada => "ok",
        AppointmentStatus.Completada => "muted",
        AppointmentStatus.Cancelada or AppointmentStatus.NoAsistio => "bad",
        _ => "warn"
    };

    public static string Label(this BookingStatus s) => s switch
    {
        BookingStatus.Asistio => "Asistió",
        BookingStatus.NoAsistio => "No asistió",
        _ => s.ToString()
    };

    public static string Tone(this BookingStatus s) => s switch
    {
        BookingStatus.Reservada => "ok",
        BookingStatus.Asistio => "muted",
        _ => "bad"
    };

    public static string Tone(this PaymentStatus s) => s switch
    {
        PaymentStatus.Conciliado => "ok",
        PaymentStatus.Rechazado => "bad",
        _ => "warn"
    };
}

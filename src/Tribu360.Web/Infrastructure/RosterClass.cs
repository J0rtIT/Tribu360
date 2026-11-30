using Tribu360.Web.Domain;

namespace Tribu360.Web.Infrastructure;

/// <summary>Una clase de un día con sus reservas; lo comparten las vistas de administración y entrenador.</summary>
public record RosterClass(ClassSchedule Schedule, List<ClassBooking> Bookings);

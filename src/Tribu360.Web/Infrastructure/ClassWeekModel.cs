using Tribu360.Web.Services;

namespace Tribu360.Web.Infrastructure;

public enum ClassWeekMode { Public, Athlete, Move }

public record ClassWeekModel(DateOnly From, IReadOnlyList<ClassOccurrence> Items, ClassWeekMode Mode, int? MovingBookingId = null);

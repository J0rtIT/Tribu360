using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Tribu360.Web.Domain;

public class ApplicationUser : IdentityUser
{
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    public DateOnly JoinedOn { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Tarifa por hora para el cálculo de nómina del personal (entrenadores y administrativos).</summary>
    public decimal? HourlyRate { get; set; }

    public DateOnly? BirthDate { get; set; }

    /// <summary>El atleta acepta que su cumpleaños (día y mes) aparezca en la comunidad.</summary>
    public bool ShowBirthday { get; set; }

    /// <summary>La contraseña la generó el sistema (restablecida por la administración): debe cambiarla al ingresar.</summary>
    public bool MustChangePassword { get; set; }

    public TrainerProfile? TrainerProfile { get; set; }
}

public class TrainerProfile
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [MaxLength(80)]
    public string Specialty { get; set; } = string.Empty;

    [MaxLength(600)]
    public string? Bio { get; set; }

    /// <summary>Duración de cada cita en minutos.</summary>
    [Range(15, 240)]
    public int SessionMinutes { get; set; } = 60;

    public bool AcceptsBookings { get; set; } = true;

    public List<AvailabilitySlot> Availability { get; set; } = [];
}

/// <summary>Bloque semanal en el que un entrenador atiende citas.</summary>
public class AvailabilitySlot
{
    public int Id { get; set; }
    public int TrainerProfileId { get; set; }
    public TrainerProfile TrainerProfile { get; set; } = null!;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    /// <summary>Atletas que pueden reservar el mismo horario.</summary>
    [Range(1, 50)]
    public int Capacity { get; set; } = 1;
}

public enum AppointmentStatus
{
    Solicitada = 0,
    Confirmada = 1,
    Completada = 2,
    Cancelada = 3,
    NoAsistio = 4
}

public class Appointment
{
    public int Id { get; set; }
    public int TrainerProfileId { get; set; }
    public TrainerProfile TrainerProfile { get; set; } = null!;

    [MaxLength(450)]
    public string AthleteId { get; set; } = string.Empty;
    public ApplicationUser Athlete { get; set; } = null!;

    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Solicitada;

    [MaxLength(400)]
    public string? Notes { get; set; }

    [MaxLength(200)]
    public string? CancelReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool BlocksSlot => Status is AppointmentStatus.Solicitada or AppointmentStatus.Confirmada;
}

public enum Currency { USD = 0, VES = 1 }

public class MembershipPlan
{
    public int Id { get; set; }

    /// <summary>Clave estable del plan en la configuración (Plans:Items:N:Key). No cambia aunque cambie el nombre o el precio.</summary>
    [MaxLength(40)]
    public string Key { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public decimal MonthlyFee { get; set; }
    public Currency Currency { get; set; } = Currency.USD;
    public int SessionsPerWeek { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Plan asignado a un atleta. <see cref="PaidThrough"/> marca hasta cuándo está solvente.</summary>
public class Membership
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string AthleteId { get; set; } = string.Empty;
    public ApplicationUser Athlete { get; set; } = null!;

    public int MembershipPlanId { get; set; }
    public MembershipPlan Plan { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly PaidThrough { get; set; }
}

public enum PaymentMethod { PagoMovil = 0, Transferencia = 1, Efectivo = 2, Zelle = 3, PuntoDeVenta = 4 }

public enum PaymentConcept { Mensualidad = 0, Evento = 1, SesionPersonal = 2, Otro = 3 }

public enum PaymentStatus { Pendiente = 0, Conciliado = 1, Rechazado = 2 }

public class Payment
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string AthleteId { get; set; } = string.Empty;
    public ApplicationUser Athlete { get; set; } = null!;

    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentConcept Concept { get; set; }

    [MaxLength(40)]
    public string? Reference { get; set; }

    public DateOnly PaidOn { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pendiente;

    [MaxLength(450)]
    public string? ReviewedById { get; set; }
    public DateTime? ReviewedAt { get; set; }

    [MaxLength(200)]
    public string? ReviewNote { get; set; }

    /// <summary>Bolívares por dólar usados al conciliar (tasa vigente en <see cref="PaidOn"/>).</summary>
    public decimal? RateVesPerUsd { get; set; }

    /// <summary>Equivalente en dólares fijado al conciliar; base del resumen consolidado.</summary>
    public decimal? AmountUsd { get; set; }

    public DateTime CreatedAt { get; set; }
}

public enum ExpenseCategory { Nomina = 0, Alquiler = 1, Equipos = 2, Servicios = 3, Marketing = 4, Eventos = 5, Otros = 6 }

public class Expense
{
    public int Id { get; set; }
    public ExpenseCategory Category { get; set; }

    [MaxLength(160)]
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public DateOnly Date { get; set; }

    [MaxLength(450)]
    public string RecordedById { get; set; } = string.Empty;
}

/// <summary>Registro de entrada y salida del personal.</summary>
public class TimeEntry
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }

    [MaxLength(200)]
    public string? Notes { get; set; }

    public bool Approved { get; set; }

    public double Hours => ClockOut is { } end ? Math.Round((end - ClockIn).TotalHours, 2) : 0;
}

public enum PostKind { Noticia = 0, Evento = 1, Logro = 2, Anuncio = 3 }

public class Post
{
    public int Id { get; set; }
    public PostKind Kind { get; set; }

    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(280)]
    public string Summary { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Body { get; set; }

    public DateTime? EventDate { get; set; }

    [MaxLength(120)]
    public string? Location { get; set; }

    public DateTime PublishedAt { get; set; }
    public bool IsPublished { get; set; } = true;

    /// <summary>Los anuncios fijados se muestran primero.</summary>
    public bool IsPinned { get; set; }
}

/// <summary>Disciplina funcional que se ofrece en clases grupales (TRX, Funcional, Movilidad...).</summary>
public class Discipline
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>Clase recurrente del horario semanal: disciplina, día, hora, entrenador y cupo.</summary>
public class ClassSchedule
{
    public int Id { get; set; }
    public int DisciplineId { get; set; }
    public Discipline Discipline { get; set; } = null!;

    public int? TrainerProfileId { get; set; }
    public TrainerProfile? TrainerProfile { get; set; }

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }

    [Range(15, 240)]
    public int DurationMinutes { get; set; } = 60;

    [Range(1, 200)]
    public int Capacity { get; set; } = 12;

    [MaxLength(80)]
    public string? Location { get; set; }

    public bool IsActive { get; set; } = true;

    public TimeOnly EndTime => StartTime.AddMinutes(DurationMinutes);
}

public enum BookingStatus { Reservada = 0, Cancelada = 1, Asistio = 2, NoAsistio = 3 }

/// <summary>Cupo apartado por un atleta en una clase de una fecha concreta.</summary>
public class ClassBooking
{
    public int Id { get; set; }
    public int ClassScheduleId { get; set; }
    public ClassSchedule ClassSchedule { get; set; } = null!;

    public DateOnly Date { get; set; }

    [MaxLength(450)]
    public string AthleteId { get; set; } = string.Empty;
    public ApplicationUser Athlete { get; set; } = null!;

    public BookingStatus Status { get; set; } = BookingStatus.Reservada;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Tasa oficial de bolívares por dólar de un día. Se aplica desde esa fecha hasta que se registre otra,
/// así un fin de semana usa la tasa del viernes.
/// </summary>
public class ExchangeRate
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public decimal VesPerUsd { get; set; }

    [MaxLength(40)]
    public string Source { get; set; } = "BCV";

    [MaxLength(450)]
    public string RecordedById { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
}

/// <summary>Aviso dentro del portal para un usuario.</summary>
public class Notification
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Body { get; set; }

    /// <summary>Ruta local a la que lleva el aviso (siempre empieza con "/").</summary>
    [MaxLength(200)]
    public string? Link { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

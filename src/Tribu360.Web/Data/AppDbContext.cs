using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Data;

/// <summary>
/// Modelo común. Cada proveedor tiene su subclase con sus propias migraciones:
/// <see cref="SqliteAppDbContext"/> (desarrollo) y <see cref="SqlServerAppDbContext"/> (producción).
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<TrainerProfile> Trainers => Set<TrainerProfile>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<ClassSchedule> ClassSchedules => Set<ClassSchedule>();
    public DbSet<ClassBooking> ClassBookings => Set<ClassBooking>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TrainerProfile>(e =>
        {
            e.HasIndex(t => t.UserId).IsUnique();
            e.HasOne(t => t.User).WithOne(u => u.TrainerProfile)
                .HasForeignKey<TrainerProfile>(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AvailabilitySlot>()
            .HasOne(s => s.TrainerProfile).WithMany(t => t.Availability)
            .HasForeignKey(s => s.TrainerProfileId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Appointment>(e =>
        {
            e.HasIndex(a => new { a.TrainerProfileId, a.Start });
            e.HasIndex(a => new { a.AthleteId, a.Start });
            e.HasOne(a => a.Athlete).WithMany().HasForeignKey(a => a.AthleteId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Membership>().HasIndex(m => m.AthleteId);

        builder.Entity<Payment>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(14, 2);
            e.Property(p => p.AmountUsd).HasPrecision(14, 2);
            e.Property(p => p.RateVesPerUsd).HasPrecision(18, 4);
            e.HasIndex(p => new { p.Method, p.Reference });
            e.HasIndex(p => p.Status);
            e.HasOne(p => p.Athlete).WithMany().HasForeignKey(p => p.AthleteId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<MembershipPlan>(e =>
        {
            e.Property(p => p.MonthlyFee).HasPrecision(14, 2);
            e.HasIndex(p => p.Key).IsUnique();
        });
        builder.Entity<Expense>().Property(p => p.Amount).HasPrecision(14, 2);

        builder.Entity<ExchangeRate>(e =>
        {
            e.HasIndex(r => r.Date).IsUnique();
            e.Property(r => r.VesPerUsd).HasPrecision(18, 4);
        });

        builder.Entity<Notification>(e =>
        {
            e.HasIndex(n => new { n.UserId, n.ReadAt, n.CreatedAt });
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<ApplicationUser>().Property(p => p.HourlyRate).HasPrecision(10, 2);

        builder.Entity<TimeEntry>(e =>
        {
            e.HasIndex(t => new { t.UserId, t.ClockIn });
            e.Ignore(t => t.Hours);
        });

        builder.Entity<Appointment>().Ignore(a => a.BlocksSlot);

        builder.Entity<Discipline>().HasIndex(d => d.Name).IsUnique();
        builder.Entity<ClassSchedule>(e =>
        {
            e.Ignore(c => c.EndTime);
            e.HasIndex(c => new { c.DayOfWeek, c.StartTime });
            e.HasOne(c => c.TrainerProfile).WithMany().HasForeignKey(c => c.TrainerProfileId).OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<ClassBooking>(e =>
        {
            e.HasIndex(b => new { b.ClassScheduleId, b.Date, b.Status });
            e.HasIndex(b => new { b.AthleteId, b.Date });
            e.HasOne(b => b.Athlete).WithMany().HasForeignKey(b => b.AthleteId).OnDelete(DeleteBehavior.Restrict);
        });

        // SQLite no ordena ni compara decimal de forma nativa: se guarda como double para los agregados.
        if (Database.IsSqlite())
        {
            builder.Entity<Payment>().Property(p => p.Amount).HasConversion<double>();
            builder.Entity<Payment>().Property(p => p.AmountUsd).HasConversion<double?>();
            builder.Entity<Payment>().Property(p => p.RateVesPerUsd).HasConversion<double?>();
            builder.Entity<ExchangeRate>().Property(r => r.VesPerUsd).HasConversion<double>();
            builder.Entity<Expense>().Property(p => p.Amount).HasConversion<double>();
            builder.Entity<MembershipPlan>().Property(p => p.MonthlyFee).HasConversion<double>();
            builder.Entity<ApplicationUser>().Property(p => p.HourlyRate).HasConversion<double?>();
        }
    }
}

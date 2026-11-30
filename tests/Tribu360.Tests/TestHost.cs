using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Tests;

public sealed class FixedClock(DateTime now) : IBusinessClock
{
    public DateTime Now { get; set; } = now;
}

/// <summary>Base de datos SQLite en memoria con datos mínimos para probar las reglas de negocio.</summary>
public sealed class TestHost : IDisposable
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    public AppDbContext Db { get; }
    public FixedClock Clock { get; }

    // Lunes 7 de diciembre de 2026, 08:00
    public static readonly DateTime Monday8am = new(2026, 12, 7, 8, 0, 0);

    public TestHost(DateTime? now = null)
    {
        _conn.Open();
        Db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options);
        Db.Database.EnsureCreated();
        Clock = new FixedClock(now ?? Monday8am);
    }

    public ApplicationUser AddUser(string name)
    {
        var u = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = name, Email = $"{name}@t.test", FullName = name };
        Db.Users.Add(u);
        Db.SaveChanges();
        return u;
    }

    public MembershipPlan AddPlan(decimal fee = 40, Currency currency = Currency.USD, string? key = null)
    {
        var p = new MembershipPlan { Key = key ?? "plan-" + Guid.NewGuid().ToString("N")[..8], Name = "Plan " + fee, MonthlyFee = fee, Currency = currency };
        Db.MembershipPlans.Add(p);
        Db.SaveChanges();
        return p;
    }

    public void MakeSolvent(ApplicationUser athlete, DateOnly paidThrough, MembershipPlan? plan = null)
    {
        plan ??= AddPlan();
        Db.Memberships.Add(new Membership { AthleteId = athlete.Id, MembershipPlanId = plan.Id, StartDate = paidThrough.AddMonths(-1), PaidThrough = paidThrough });
        Db.SaveChanges();
    }

    public TrainerProfile AddTrainer(DayOfWeek day, TimeOnly from, TimeOnly to, int capacity = 1, int minutes = 60)
    {
        var u = AddUser("coach" + Guid.NewGuid().ToString("N")[..6]);
        var t = new TrainerProfile { UserId = u.Id, Specialty = "Fuerza", SessionMinutes = minutes };
        t.Availability.Add(new AvailabilitySlot { DayOfWeek = day, StartTime = from, EndTime = to, Capacity = capacity });
        Db.Trainers.Add(t);
        Db.SaveChanges();
        return t;
    }

    public ClassSchedule AddClass(DayOfWeek day, TimeOnly start, int capacity = 2, int minutes = 60, string discipline = "TRX")
    {
        var d = Db.Disciplines.FirstOrDefault(x => x.Name == discipline) ?? new Discipline { Name = discipline };
        var c = new ClassSchedule { Discipline = d, DayOfWeek = day, StartTime = start, Capacity = capacity, DurationMinutes = minutes };
        Db.ClassSchedules.Add(c);
        Db.SaveChanges();
        return c;
    }

    public ExchangeRate AddRate(DateOnly date, decimal vesPerUsd)
    {
        var r = new ExchangeRate { Date = date, VesPerUsd = vesPerUsd, Source = "BCV", RecordedById = "test", RecordedAt = Clock.Now };
        Db.ExchangeRates.Add(r);
        Db.SaveChanges();
        return r;
    }

    public ExchangeRateService Rates(decimal tolerancePercent = 1m) =>
        new(Db, Clock, Options.Create(new ExchangeRateOptions { TolerancePercent = tolerancePercent, MaxAgeDays = 3 }));
    public NotificationService Notifications() => new(Db, Clock);
    public FinanceService Finance() => new(Db, Clock, Rates(), Notifications());
    public SchedulingService Scheduling() => new(Db, Clock, Options.Create(new SchedulingOptions()), Notifications());
    public TimeTrackingService Time() => new(Db, Clock);
    public ClassBookingService Classes(bool requireSolvency = true) =>
        new(Db, Clock, Finance(), Notifications(), Options.Create(new BookingOptions { RequireSolvency = requireSolvency }));

    public List<Notification> NotificationsFor(string userId) =>
        Db.Notifications.AsNoTracking().Where(n => n.UserId == userId).OrderBy(n => n.Id).ToList();

    /// <summary>Contenedor con Identity sobre la misma base en memoria, para probar el alta de atletas.</summary>
    public ServiceProvider IdentityServices(IEmailSender email)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(_conn));
        services.AddSingleton<IBusinessClock>(Clock);
        services.AddIdentityCore<ApplicationUser>(o => { o.User.RequireUniqueEmail = true; o.Password.RequiredLength = 10; o.Password.RequireNonAlphanumeric = false; })
            .AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
        services.AddSingleton(email);
        services.AddScoped<AthleteOnboardingService>();
        var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
            if (!roles.RoleExistsAsync(role).GetAwaiter().GetResult()) roles.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        return sp;
    }

    public void Dispose()
    {
        Db.Dispose();
        _conn.Dispose();
    }
}

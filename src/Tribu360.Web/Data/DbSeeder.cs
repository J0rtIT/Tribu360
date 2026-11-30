using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Data;

/// <summary>
/// Crea los roles y el administrador inicial. En Desarrollo agrega datos de demostración.
/// Ninguna contraseña vive en el código: el administrador sale de Seed:AdminEmail / Seed:AdminPassword
/// y las cuentas demo de Seed:DemoPassword (user-secrets o variables de entorno). Si en Desarrollo
/// no hay contraseña demo configurada, se genera una aleatoria y se muestra una sola vez en el log.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool includeDemoData)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();
        var config = sp.GetRequiredService<IConfiguration>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seed");
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var clock = sp.GetRequiredService<IBusinessClock>();

        await db.Database.MigrateAsync();

        // Los planes vienen de appsettings.json en todos los entornos.
        await sp.GetRequiredService<PlanCatalog>().SyncAsync();

        foreach (var role in Roles.All)
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        string? demoPassword = null;
        if (includeDemoData && !await db.Trainers.AnyAsync())
        {
            demoPassword = config["Seed:DemoPassword"];
            if (string.IsNullOrWhiteSpace(demoPassword))
            {
                demoPassword = PasswordGenerator.Generate();
                logger.LogWarning("Contraseña generada para las cuentas demo (configura Seed:DemoPassword para fijarla): {Password}", demoPassword);
            }
        }

        var adminEmail = config["Seed:AdminEmail"] ?? (includeDemoData ? "admin@tribu360.demo" : null);
        var adminPassword = config["Seed:AdminPassword"] ?? demoPassword;
        if (adminPassword?.Contains("__PON_AQUI", StringComparison.Ordinal) == true)
        {
            logger.LogWarning("Seed:AdminPassword aún tiene el marcador de la plantilla: no se crea el administrador hasta que pongas una contraseña real.");
            adminPassword = null;
        }
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            // La contraseña inicial la conoce quien desplegó: fuera de los datos demo, se exige cambiarla al primer ingreso.
            await EnsureUserAsync(users, adminEmail, adminPassword, "Administración Tribu", Roles.Admin, clock.Today, 6m, logger,
                mustChangePassword: demoPassword is null);
        else if (!await db.UserRoles.AnyAsync())
            logger.LogWarning("No hay administrador. Configura Seed:AdminEmail y Seed:AdminPassword (user-secrets o variables de entorno).");

        var testData = config.GetSection(TestDataOptions.Section).Get<TestDataOptions>();
        if (testData is { Enabled: true }) await TestDataSeeder.SeedAsync(sp, testData, logger);

        if (demoPassword is null) return;

        var today = clock.Today;

        var trainerData = new[]
        {
            ("entrenador1@tribu360.demo", "Carlos Méndez", "Fuerza y acondicionamiento", 8m),
            ("entrenador2@tribu360.demo", "Daniela Rivas", "Movilidad y funcional", 8m)
        };
        foreach (var (email, name, specialty, rate) in trainerData)
        {
            var u = await EnsureUserAsync(users, email, demoPassword, name, Roles.Trainer, today, rate, logger);
            var profile = new TrainerProfile { UserId = u.Id, Specialty = specialty, Bio = "Entrenador certificado Evolution 360.", SessionMinutes = 60 };
            foreach (var day in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
            {
                profile.Availability.Add(new AvailabilitySlot { DayOfWeek = day, StartTime = new(6, 0), EndTime = new(10, 0), Capacity = 2 });
                profile.Availability.Add(new AvailabilitySlot { DayOfWeek = day, StartTime = new(17, 0), EndTime = new(20, 0), Capacity = 1 });
            }
            profile.Availability.Add(new AvailabilitySlot { DayOfWeek = DayOfWeek.Saturday, StartTime = new(8, 0), EndTime = new(12, 0), Capacity = 3 });
            db.Trainers.Add(profile);
        }

        var athlete = await EnsureUserAsync(users, "atleta@tribu360.demo", demoPassword, "Andrea Gómez", Roles.Athlete, today.AddMonths(-4), null, logger);
        athlete.BirthDate = new DateOnly(1995, today.Month, Math.Min(today.Day + 3, 28));
        athlete.ShowBirthday = true;
        await users.UpdateAsync(athlete);
        await db.SaveChangesAsync();

        var trx = new Discipline { Name = "TRX", Description = "Entrenamiento en suspensión." };
        var funcional = new Discipline { Name = "Funcional", Description = "Circuitos de fuerza y acondicionamiento." };
        var hiit = new Discipline { Name = "HIIT", Description = "Intervalos de alta intensidad." };
        var movilidad = new Discipline { Name = "Movilidad", Description = "Movilidad articular y recuperación." };
        db.Disciplines.AddRange(trx, funcional, hiit, movilidad);
        var t1 = await db.Trainers.FirstAsync(t => t.User.Email == "entrenador1@tribu360.demo");
        var t2 = await db.Trainers.FirstAsync(t => t.User.Email == "entrenador2@tribu360.demo");
        foreach (var day in new[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday })
        {
            db.ClassSchedules.Add(new ClassSchedule { Discipline = funcional, TrainerProfile = t1, DayOfWeek = day, StartTime = new(6, 0), Capacity = 15, Location = "Área principal" });
            db.ClassSchedules.Add(new ClassSchedule { Discipline = trx, TrainerProfile = t2, DayOfWeek = day, StartTime = new(18, 0), Capacity = 10, Location = "Área de TRX" });
        }
        foreach (var day in new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday })
        {
            db.ClassSchedules.Add(new ClassSchedule { Discipline = hiit, TrainerProfile = t1, DayOfWeek = day, StartTime = new(18, 30), DurationMinutes = 45, Capacity = 12, Location = "Área principal" });
            db.ClassSchedules.Add(new ClassSchedule { Discipline = trx, TrainerProfile = t2, DayOfWeek = day, StartTime = new(7, 0), Capacity = 10, Location = "Área de TRX" });
        }
        db.ClassSchedules.Add(new ClassSchedule { Discipline = movilidad, TrainerProfile = t2, DayOfWeek = DayOfWeek.Saturday, StartTime = new(9, 0), Capacity = 20, Location = "Parque" });
        await db.SaveChangesAsync();
        var demoPlan = await db.MembershipPlans.Where(p => p.IsActive).OrderBy(p => p.MonthlyFee).Skip(1).FirstOrDefaultAsync()
            ?? await db.MembershipPlans.FirstAsync(p => p.IsActive);
        db.Memberships.Add(new Membership { AthleteId = athlete.Id, MembershipPlanId = demoPlan.Id, StartDate = today.AddMonths(-4), PaidThrough = today.AddDays(12) });
        db.Payments.Add(new Payment
        {
            AthleteId = athlete.Id, Amount = demoPlan.MonthlyFee, Currency = demoPlan.Currency, Method = PaymentMethod.PagoMovil,
            Concept = PaymentConcept.Mensualidad, Reference = "004512", PaidOn = today.AddDays(-18),
            Status = PaymentStatus.Conciliado, ReviewedAt = clock.Now.AddDays(-17), CreatedAt = clock.Now.AddDays(-18)
        });
        db.Payments.Add(new Payment
        {
            AthleteId = athlete.Id, Amount = 15, Currency = Currency.USD, Method = PaymentMethod.Zelle,
            Concept = PaymentConcept.Evento, Reference = "ZL-88231", PaidOn = today.AddDays(-1), CreatedAt = clock.Now.AddDays(-1)
        });
        // Tasas de ejemplo para desarrollo (fuente "Demo": no son tasas oficiales). Cada lunes y jueves de las últimas tres semanas.
        for (var d = today.AddDays(-21); d <= today; d = d.AddDays(1))
            if (d.DayOfWeek is DayOfWeek.Monday or DayOfWeek.Thursday || d == today)
                db.ExchangeRates.Add(new ExchangeRate { Date = d, VesPerUsd = 240m + (d.DayNumber - today.DayNumber) * -0.6m, Source = "Demo", RecordedById = "seed", RecordedAt = d.ToDateTime(new TimeOnly(9, 0)) });
        db.Payments.Add(new Payment
        {
            AthleteId = athlete.Id, Amount = decimal.Round(demoPlan.MonthlyFee * 240m, 2), Currency = Currency.VES, Method = PaymentMethod.PagoMovil,
            Concept = PaymentConcept.Mensualidad, Reference = "019934", PaidOn = today, CreatedAt = clock.Now.AddHours(-2)
        });
        db.Expenses.AddRange(
            new Expense { Category = ExpenseCategory.Servicios, Description = "Electricidad", Amount = 6000, Currency = Currency.VES, Date = today.AddDays(-2) },
            new Expense { Category = ExpenseCategory.Alquiler, Description = "Alquiler del espacio", Amount = 250, Currency = Currency.USD, Date = new DateOnly(today.Year, today.Month, 1) },
            new Expense { Category = ExpenseCategory.Equipos, Description = "Kettlebells y bandas", Amount = 120, Currency = Currency.USD, Date = today.AddDays(-3) });
        db.Posts.AddRange(
            new Post { Kind = PostKind.Evento, Title = "Reto Máquinas 360", Summary = "Competencia interna por equipos: fuerza, resistencia y técnica.", EventDate = today.AddDays(14).ToDateTime(new TimeOnly(8, 0)), Location = "Sede Tribu Máquinas", PublishedAt = clock.Now },
            new Post { Kind = PostKind.Logro, Title = "Tres podios en el Open regional", Summary = "Nuestros atletas subieron al podio en tres categorías.", PublishedAt = clock.Now.AddDays(-6) },
            new Post { Kind = PostKind.Noticia, Title = "Nuevo horario sabatino", Summary = "Desde este mes hay clases los sábados de 8:00 a 12:00.", PublishedAt = clock.Now.AddDays(-10) },
            new Post { Kind = PostKind.Anuncio, Title = "Reporta tu mensualidad antes del día 5", Summary = "Así mantienes tu solvencia y tu cupo en las clases.", PublishedAt = clock.Now.AddDays(-2), IsPinned = true });
        await db.SaveChangesAsync();
        logger.LogInformation("Datos de demostración creados.");
    }

    internal static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> users, string email, string? password,
        string fullName, string role, DateOnly joined, decimal? rate, ILogger logger, bool mustChangePassword = false)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email, Email = email, EmailConfirmed = true, FullName = fullName, JoinedOn = joined, HourlyRate = rate,
                MustChangePassword = mustChangePassword && password is not null
            };
            // Sin contraseña la cuenta solo se activa con la invitación que envía la administración.
            var created = password is null ? await users.CreateAsync(user) : await users.CreateAsync(user, password);
            if (!created.Succeeded)
                throw new InvalidOperationException($"No se pudo crear {email}: {string.Join("; ", created.Errors.Select(e => e.Description))}");
            logger.LogInformation("Usuario {Email} creado con rol {Role}", email, role);
        }
        if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
        return user;
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Data;

/// <summary>
/// Sección Seed:TestData. Las contraseñas de las tres cuentas de prueba (una por rol) se definen en la
/// configuración del servidor (appsettings.Production.json o user-secrets), nunca en el repositorio.
/// </summary>
public class TestDataOptions
{
    public const string Section = "Seed:TestData";

    public bool Enabled { get; set; }

    /// <summary>Dominio de los correos de prueba. ".test" está reservado: ningún correo sale a una persona real.</summary>
    public string EmailDomain { get; set; } = "tribu360.test";

    public TestPasswords Passwords { get; set; } = new();

    public class TestPasswords
    {
        public string? Administrador { get; set; }
        public string? Entrenador { get; set; }
        public string? Atleta { get; set; }
    }
}

/// <summary>Una persona de prueba: la contraseña solo la tienen las cuentas de acceso (una por rol).</summary>
public record TestPerson(string Local, string FullName, string Role, bool HasPassword = false,
    string? Specialty = null, decimal? HourlyRate = null, string? PlanKey = null, int? SolventDays = null, bool BirthdayThisMonth = false);

/// <summary>
/// Crea 20 personas para probar la app: 2 de administración, 4 entrenadores y 14 atletas. Es idempotente
/// (busca por correo) y no cambia contraseñas de cuentas que ya existen. Solo la primera persona de cada
/// rol tiene contraseña; el resto entra con la invitación que la administración reenvía desde Atletas.
/// </summary>
public static class TestDataSeeder
{
    public static readonly TestPerson[] People =
    [
        new("admin.prueba", "Valentina Rojas", Roles.Admin, HasPassword: true, HourlyRate: 6m),
        new("recepcion.prueba", "Luis Fernández", Roles.Admin, HourlyRate: 5m),

        new("entrenador.prueba", "Andrés Pérez", Roles.Trainer, HasPassword: true, Specialty: "Fuerza y acondicionamiento", HourlyRate: 8m),
        new("mariana.salazar", "Mariana Salazar", Roles.Trainer, Specialty: "TRX y suspensión", HourlyRate: 8m),
        new("jose.camacho", "José Camacho", Roles.Trainer, Specialty: "HIIT y funcional", HourlyRate: 7.5m),
        new("daniela.ortiz", "Daniela Ortiz", Roles.Trainer, Specialty: "Movilidad y recuperación", HourlyRate: 7m),

        new("atleta.prueba", "Gabriela Martínez", Roles.Athlete, HasPassword: true, PlanKey: "maquina", SolventDays: 20, BirthdayThisMonth: true),
        new("carlos.medina", "Carlos Medina", Roles.Athlete, PlanKey: "basico", SolventDays: 12),
        new("ana.gutierrez", "Ana Gutiérrez", Roles.Athlete, PlanKey: "evolution-360", SolventDays: 27, BirthdayThisMonth: true),
        new("miguel.torres", "Miguel Torres", Roles.Athlete, PlanKey: "maquina", SolventDays: -3),
        new("sofia.ramirez", "Sofía Ramírez", Roles.Athlete, PlanKey: "basico", SolventDays: 5),
        new("diego.herrera", "Diego Herrera", Roles.Athlete, PlanKey: "maquina", SolventDays: -15),
        new("lucia.morales", "Lucía Morales", Roles.Athlete, PlanKey: "evolution-360", SolventDays: 40),
        new("pedro.castillo", "Pedro Castillo", Roles.Athlete, PlanKey: "basico", SolventDays: 1),
        new("isabel.navarro", "Isabel Navarro", Roles.Athlete, PlanKey: "maquina", SolventDays: 18, BirthdayThisMonth: true),
        new("ricardo.blanco", "Ricardo Blanco", Roles.Athlete),
        new("camila.suarez", "Camila Suárez", Roles.Athlete, PlanKey: "basico", SolventDays: -30),
        new("javier.romero", "Javier Romero", Roles.Athlete, PlanKey: "evolution-360", SolventDays: 9),
        new("paola.vargas", "Paola Vargas", Roles.Athlete, PlanKey: "maquina", SolventDays: 0),
        new("andrea.leon", "Andrea León", Roles.Athlete)
    ];

    public static async Task SeedAsync(IServiceProvider sp, TestDataOptions options, ILogger logger)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var today = sp.GetRequiredService<IBusinessClock>().Today;

        var missing = new[] { (Roles.Admin, options.Passwords.Administrador), (Roles.Trainer, options.Passwords.Entrenador), (Roles.Athlete, options.Passwords.Atleta) }
            .Where(p => string.IsNullOrWhiteSpace(p.Item2)).Select(p => p.Item1).ToList();
        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"Seed:TestData está activo pero faltan contraseñas para: {string.Join(", ", missing)}. " +
                "Defínelas en Seed:TestData:Passwords (Administrador, Entrenador, Atleta) en appsettings.Production.json o user-secrets.");

        var plans = await db.MembershipPlans.AsNoTracking().Where(p => p.IsActive).ToDictionaryAsync(p => p.Key);
        var created = 0;

        foreach (var (person, index) in People.Select((p, i) => (p, i)))
        {
            var email = $"{person.Local}@{options.EmailDomain}";
            var exists = await users.FindByEmailAsync(email) is not null;
            var password = person.HasPassword ? person.Role switch
            {
                Roles.Admin => options.Passwords.Administrador,
                Roles.Trainer => options.Passwords.Entrenador,
                _ => options.Passwords.Atleta
            } : null;

            var user = await DbSeeder.EnsureUserAsync(users, email, password, person.FullName, person.Role, today.AddMonths(-(index % 10) - 1),
                person.Role == Roles.Athlete ? null : person.HourlyRate, logger);
            if (exists) continue;
            created++;

            if (person.BirthdayThisMonth)
            {
                // Cumpleaños dentro del mes en curso para que la comunidad muestre algo al probar.
                user.BirthDate = new DateOnly(today.Year - 25 - index, today.Month, Math.Min(today.Day + index % 9, DateTime.DaysInMonth(today.Year, today.Month)));
                user.ShowBirthday = true;
                await users.UpdateAsync(user);
            }

            if (person.Role == Roles.Trainer)
            {
                var profile = new TrainerProfile { UserId = user.Id, Specialty = person.Specialty ?? "Entrenamiento funcional", SessionMinutes = 60, AcceptsBookings = true };
                foreach (var day in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
                    profile.Availability.Add(new AvailabilitySlot { DayOfWeek = day, StartTime = new TimeOnly(index % 2 == 0 ? 7 : 15, 0), EndTime = new TimeOnly(index % 2 == 0 ? 11 : 19, 0), Capacity = 1 });
                db.Trainers.Add(profile);
            }

            if (person.PlanKey is { } key && plans.TryGetValue(key, out var plan))
                db.Memberships.Add(new Membership
                {
                    AthleteId = user.Id, MembershipPlanId = plan.Id, StartDate = today.AddMonths(-2),
                    PaidThrough = today.AddDays(person.SolventDays ?? -1)
                });
            await db.SaveChangesAsync();
        }

        logger.LogInformation("Datos de prueba: {Created} personas nuevas de {Total} ({Domain}).", created, People.Length, options.EmailDomain);
    }
}

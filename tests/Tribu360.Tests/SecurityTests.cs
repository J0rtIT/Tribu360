using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Tests;

/// <summary>Autorización de cada página, intentos reales entre roles, usuarios de prueba, MFA y estado inicial.</summary>
public class SecurityTests
{
    // ---------- Matriz de autorización ----------

    private static readonly string[] PublicPages =
    [
        "/Index", "/Clases", "/Entrenadores", "/Eventos", "/Privacidad", "/Error",
        "/Cuenta/Ingresar", "/Cuenta/Registro", "/Cuenta/Olvide", "/Cuenta/Restablecer", "/Cuenta/Verificar",
        "/Cuenta/Salir", "/Cuenta/AccesoDenegado"
    ];

    private static readonly string[] SignedInPages = ["/Comunidad", "/Notificaciones", "/Cuenta/CambiarClave", "/Cuenta/Seguridad"];

    [Fact]
    public async Task Every_page_has_the_expected_authorization()
    {
        await using var app = new TestApp();
        _ = app.Browser();
        var pages = app.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .Select(e => (Endpoint: e, Page: e.Metadata.GetMetadata<PageActionDescriptor>()))
            .Where(x => x.Page is not null)
            .GroupBy(x => x.Page!.ViewEnginePath).Select(g => g.First()).ToList();

        var pagesDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Tribu360.Web", "Pages");
        var files = Directory.GetFiles(pagesDir, "*.cshtml", SearchOption.AllDirectories).Count(f => File.ReadLines(f).FirstOrDefault()?.Trim() == "@page");
        Assert.Equal(files, pages.Count);
        var problems = new List<string>();
        foreach (var (endpoint, page) in pages)
        {
            var path = page!.ViewEnginePath;
            var auth = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>();
            var policies = auth.Select(a => a.Policy).Where(p => p is not null).ToHashSet();
            var anonymous = endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null;

            string expected;
            if (path.StartsWith("/Admin/")) expected = Policies.AdminOnly;
            else if (path.StartsWith("/Entrenador/")) expected = Policies.TrainerOnly;
            else if (path.StartsWith("/Atleta/")) expected = Policies.AthleteOnly;
            else if (path == "/Personal/Jornada") expected = Policies.Staff;
            else if (SignedInPages.Contains(path)) expected = "autenticado";
            else if (PublicPages.Contains(path)) expected = "público";
            else { problems.Add($"{path}: página sin clasificar en la matriz de seguridad"); continue; }

            var ok = expected switch
            {
                "público" => auth.Count == 0,
                "autenticado" => auth.Count > 0 && !anonymous,
                _ => policies.Contains(expected) && !anonymous
            };
            if (!ok) problems.Add($"{path}: se esperaba {expected}; tiene [{string.Join(", ", auth.Select(a => a.Policy ?? a.Roles ?? "autenticado"))}]");
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Fact]
    public async Task Roles_cannot_reach_or_post_to_pages_of_other_roles()
    {
        await using var app = new TestApp();

        // Sin sesión: las páginas privadas llevan a ingresar.
        var anon = app.Browser();
        foreach (var path in new[] { "/Admin/Index", "/Admin/Pagos", "/Entrenador/Index", "/Atleta/Pagos", "/Personal/Jornada", "/Comunidad", "/Cuenta/Seguridad" })
            Assert.Contains("/Cuenta/Ingresar", TestApp.Location(await anon.GetAsync(path)));

        // Atleta: no entra a administración ni a la agenda del entrenador, tampoco por POST con un token válido.
        var athlete = app.Browser();
        Assert.Contains("/Atleta", TestApp.Location(await TestApp.LoginAsync(athlete, TestApp.Athlete, app.AthletePassword)));
        foreach (var path in new[] { "/Admin/Index", "/Admin/Tasa", "/Entrenador/Index", "/Personal/Jornada" })
            Assert.Contains("/Cuenta/AccesoDenegado", TestApp.Location(await athlete.GetAsync(path)));
        var token = await TestApp.TokenAsync(athlete, "/Atleta/Pagos");
        var post = await TestApp.PostAsync(athlete, "/Admin/Gastos", token, new() { ["Input.Description"] = "intrusión", ["Input.Amount"] = "10", ["Input.Currency"] = "USD", ["Input.Date"] = "2026-11-01" });
        Assert.Contains("/Cuenta/AccesoDenegado", TestApp.Location(post));
        var tasa = await TestApp.PostAsync(athlete, "/Admin/Tasa", token, new() { ["Input.Date"] = "2026-11-01", ["Input.VesPerUsd"] = "1" });
        Assert.Contains("/Cuenta/AccesoDenegado", TestApp.Location(tasa));

        // Entrenador: tiene su agenda y la jornada, pero no administración ni el panel de atleta.
        var trainer = app.Browser();
        Assert.Contains("/Entrenador", TestApp.Location(await TestApp.LoginAsync(trainer, TestApp.Trainer, app.TrainerPassword)));
        Assert.Equal(HttpStatusCode.OK, (await trainer.GetAsync("/Personal/Jornada")).StatusCode);
        Assert.Contains("/Cuenta/AccesoDenegado", TestApp.Location(await trainer.GetAsync("/Admin/Atletas")));
        Assert.Contains("/Cuenta/AccesoDenegado", TestApp.Location(await trainer.GetAsync("/Atleta/Pagos")));

        // Administración: entra a su panel.
        var admin = app.Browser();
        Assert.Contains("/Admin", TestApp.Location(await TestApp.LoginAsync(admin, TestApp.Admin, app.AdminPassword)));
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/Admin/Index")).StatusCode);

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.Expenses.AnyAsync(e => e.Description == "intrusión"));
        Assert.False(await db.ExchangeRates.AnyAsync());
    }

    // ---------- Usuarios de prueba ----------

    [Fact]
    public async Task Test_data_creates_twenty_people_with_one_role_each_and_three_logins()
    {
        await using var app = new TestApp();
        _ = app.Browser();
        using var scope = app.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var people = await db.Users.AsNoTracking().Where(u => u.Email!.EndsWith("@tribu360.test")).ToListAsync();
        Assert.Equal(20, people.Count);
        var byRole = new Dictionary<string, int>();
        foreach (var u in people)
        {
            var roles = await users.GetRolesAsync(u);
            var role = Assert.Single(roles);
            var expected = TestDataSeeder.People.Single(p => $"{p.Local}@tribu360.test" == u.Email).Role;
            Assert.Equal(expected, role);
            byRole[role] = byRole.GetValueOrDefault(role) + 1;
        }
        Assert.Equal(2, byRole[Roles.Admin]);
        Assert.Equal(4, byRole[Roles.Trainer]);
        Assert.Equal(14, byRole[Roles.Athlete]);
        Assert.Equal(3, people.Count(u => u.PasswordHash is not null));
        Assert.Equal(4, await db.Trainers.CountAsync());
        Assert.Equal(12, await db.Memberships.CountAsync());

        // Idempotente: correr otra vez no duplica ni cambia contraseñas.
        var stamp = people.Single(p => p.Email == TestApp.Admin).PasswordHash;
        await TestDataSeeder.SeedAsync(scope.ServiceProvider, new TestDataOptions { Enabled = true, Passwords = new() { Administrador = Tribu360.Web.Services.PasswordGenerator.Generate(), Entrenador = Tribu360.Web.Services.PasswordGenerator.Generate(), Atleta = Tribu360.Web.Services.PasswordGenerator.Generate() } },
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);
        Assert.Equal(20, await db.Users.CountAsync(u => u.Email!.EndsWith("@tribu360.test")));
        Assert.Equal(stamp, (await db.Users.AsNoTracking().SingleAsync(u => u.Email == TestApp.Admin)).PasswordHash);
    }

    // ---------- MFA ----------

    [Fact]
    public async Task Mfa_enrolls_with_the_360_qr_and_then_asks_for_the_code_at_login()
    {
        await using var app = new TestApp();
        var c = app.Browser();
        await TestApp.LoginAsync(c, TestApp.Athlete, app.AthletePassword);

        var token = await TestApp.TokenAsync(c, "/Cuenta/Seguridad");
        var setup = await (await TestApp.PostAsync(c, "/Cuenta/Seguridad?handler=Iniciar", token, [])).Content.ReadAsStringAsync();
        Assert.Contains("<svg", setup);
        Assert.Contains("data:image/png;base64", setup);           // el sello del 360 dentro del QR
        var key = Regex.Match(setup, "class=\"mfa-key\">([^<]+)<").Groups[1].Value;
        Assert.NotEmpty(key);

        var wrong = await (await TestApp.PostAsync(c, "/Cuenta/Seguridad?handler=Activar", token, new() { ["code"] = "000000" })).Content.ReadAsStringAsync();
        Assert.Contains("no coincide", wrong);
        Assert.Contains(key, wrong);   // un código equivocado no cambia la clave ya escaneada
        var done = await (await TestApp.PostAsync(c, "/Cuenta/Seguridad?handler=Activar", token, new() { ["code"] = TestApp.Totp(key) })).Content.ReadAsStringAsync();
        var codes = Regex.Matches(done, "<li><code>([^<]+)</code></li>").Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(10, codes.Count);

        // Nuevo ingreso: la contraseña sola ya no basta.
        var fresh = app.Browser();
        var step1 = await TestApp.LoginAsync(fresh, TestApp.Athlete, app.AthletePassword);
        Assert.Contains("/Cuenta/Verificar", TestApp.Location(step1));
        Assert.Contains("/Cuenta/Ingresar", TestApp.Location(await fresh.GetAsync("/Atleta/Index")));

        var vtoken = await TestApp.TokenAsync(fresh, TestApp.Location(step1)!);
        var bad = await TestApp.PostAsync(fresh, "/Cuenta/Verificar", vtoken, new() { ["Input.Code"] = "123456" });
        Assert.Equal(HttpStatusCode.OK, bad.StatusCode);
        var ok = await TestApp.PostAsync(fresh, "/Cuenta/Verificar", vtoken, new() { ["Input.Code"] = TestApp.Totp(key) });
        Assert.Equal("/Atleta", TestApp.Location(ok));
        Assert.Equal(HttpStatusCode.OK, (await fresh.GetAsync("/Atleta/Index")).StatusCode);

        // Código de recuperación: sirve una vez.
        var other = app.Browser();
        await TestApp.LoginAsync(other, TestApp.Athlete, app.AthletePassword);
        var rtoken = await TestApp.TokenAsync(other, "/Cuenta/Verificar?recovery=true");
        Assert.Equal("/Atleta", TestApp.Location(await TestApp.PostAsync(other, "/Cuenta/Verificar?recovery=true", rtoken, new() { ["Input.Code"] = codes[0], ["Recovery"] = "true" })));
        var again = app.Browser();
        await TestApp.LoginAsync(again, TestApp.Athlete, app.AthletePassword);
        var atoken = await TestApp.TokenAsync(again, "/Cuenta/Verificar?recovery=true");
        Assert.Equal(HttpStatusCode.OK, (await TestApp.PostAsync(again, "/Cuenta/Verificar?recovery=true", atoken, new() { ["Input.Code"] = codes[0], ["Recovery"] = "true" })).StatusCode);
    }

    [Fact]
    public async Task Admins_without_mfa_are_sent_to_set_it_up_when_required()
    {
        await using var app = new TestApp(new() { ["Security:RequireMfaForAdmins"] = "true" });
        var admin = app.Browser();
        await TestApp.LoginAsync(admin, TestApp.Admin, app.AdminPassword);
        Assert.Contains("/Cuenta/Seguridad", TestApp.Location(await admin.GetAsync("/Admin/Index")));
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/Cuenta/Seguridad")).StatusCode);

        var athlete = app.Browser();
        await TestApp.LoginAsync(athlete, TestApp.Athlete, app.AthletePassword);
        Assert.Equal(HttpStatusCode.OK, (await athlete.GetAsync("/Atleta/Index")).StatusCode);
    }

    // ---------- Estado inicial ----------

    private static readonly string ScriptPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "docs", "scripts", "estado-inicial.sql");

    private static List<string> ScriptDeletes() =>
        Regex.Matches(File.ReadAllText(ScriptPath), @"^DELETE FROM \[(\w+)\];", RegexOptions.Multiline).Select(m => m.Groups[1].Value).ToList();

    [Fact]
    public async Task Initial_state_script_covers_every_table_and_leaves_only_the_new_admin()
    {
        string admin = "duenio@tribu360.local", password = Tribu360.Web.Services.PasswordGenerator.Generate();
        await using var app = new TestApp(new() { ["Seed:AdminEmail"] = admin, ["Seed:AdminPassword"] = password });
        _ = app.Browser();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var tables = db.Model.GetEntityTypes().Select(t => t.GetTableName()).Where(t => t is not null).Distinct().ToHashSet()!;
            var keep = new HashSet<string> { "AspNetRoles", "AspNetRoleClaims" };
            var deletes = ScriptDeletes();
            Assert.Empty(tables.Except(deletes).Except(keep));          // ninguna tabla queda sin borrar
            Assert.Empty(deletes.Except(tables!));                       // ningún nombre inventado
            Assert.True(await db.Users.CountAsync() > 20);
        }

        // Ejecutar los DELETE del script, en su orden, con las claves foráneas activas.
        SqliteConnection.ClearAllPools();
        await using (var conn = new SqliteConnection($"Data Source={app.DbFile}"))
        {
            await conn.OpenAsync();
            await using var fk = conn.CreateCommand();
            fk.CommandText = "PRAGMA foreign_keys = ON;";
            await fk.ExecuteNonQueryAsync();
            await using var tx = conn.BeginTransaction();
            foreach (var table in ScriptDeletes())
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = $"DELETE FROM [{table}];";
                await cmd.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
        }

        // Reinicio de la app: solo el administrador de la configuración, con cambio de contraseña obligatorio.
        using (var scope = app.Services.CreateScope())
            await DbSeeder.SeedAsync(scope.ServiceProvider, includeDemoData: false);
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            // Seed:TestData sigue activo en esta prueba y vuelve a crear sus 20 personas: se descuentan.
            var others = await db.Users.Where(u => !u.Email!.EndsWith("@tribu360.test")).ToListAsync();
            var only = Assert.Single(others);
            Assert.Equal(admin, only.Email);
            Assert.True(only.MustChangePassword);
            Assert.Equal([Roles.Admin], await users.GetRolesAsync(only));
            Assert.Equal(3, await db.MembershipPlans.CountAsync());
            Assert.False(await db.Payments.AnyAsync());
        }
    }
}

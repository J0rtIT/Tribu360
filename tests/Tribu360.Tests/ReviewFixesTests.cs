using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Tests;

/// <summary>Correcciones de la revisión del PR #4.</summary>
public class ReviewFixesTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(TestHost.Monday8am);

    // ---------- Límite de intentos (app real en memoria) ----------

    private sealed class AppFactory : WebApplicationFactory<Program>
    {
        private readonly string _db = Path.Combine(Path.GetTempPath(), $"tribu360-test-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Database:Provider", "Sqlite");
            builder.UseSetting("ConnectionStrings:Default", $"Data Source={_db}");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();
            if (File.Exists(_db)) File.Delete(_db);
        }
    }

    [Fact]
    public async Task Account_rate_limit_counts_only_posts_and_covers_reset_page()
    {
        await using var app = new AppFactory();
        var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });

        for (var i = 0; i < 8; i++)
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Cuenta/Olvide")).StatusCode);

        // Valores generados al vuelo: el formulario solo necesita algo que cumpla la política.
        var attempt = PasswordGenerator.Generate();
        var codes = new List<HttpStatusCode>();
        for (var i = 0; i < 6; i++)
        {
            var form = new FormUrlEncodedContent(new Dictionary<string, string> { ["Input.Email"] = "a@t.test", ["Input.Code"] = "x", ["Input.Password"] = attempt, ["Input.Confirm"] = attempt });
            codes.Add((await client.PostAsync("/Cuenta/Restablecer", form)).StatusCode);
        }
        Assert.DoesNotContain(HttpStatusCode.TooManyRequests, codes.Take(5));
        Assert.Equal(HttpStatusCode.TooManyRequests, codes[5]);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Cuenta/Restablecer?email=a@t.test&code=eA")).StatusCode);
    }

    // ---------- Conciliación concurrente ----------

    [Fact]
    public async Task Concurrent_reconciliation_extends_solvency_only_once()
    {
        var file = Path.Combine(Path.GetTempPath(), $"tribu360-race-{Guid.NewGuid():N}.db");
        var cs = $"Data Source={file};Default Timeout=30";
        try
        {
            AppDbContext NewDb() => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(cs).Options);
            var clock = new FixedClock(TestHost.Monday8am);
            FinanceService Finance(AppDbContext db) =>
                new(db, clock, new ExchangeRateService(db, clock, Options.Create(new ExchangeRateOptions())), new NotificationService(db, clock));

            int paymentId; string athleteId, adminId;
            await using (var setup = NewDb())
            {
                await setup.Database.EnsureCreatedAsync();
                var athlete = new ApplicationUser { UserName = "ana", Email = "ana@t.test", FullName = "Ana" };
                var admin = new ApplicationUser { UserName = "adm", Email = "adm@t.test", FullName = "Admin" };
                var plan = new MembershipPlan { Key = "basico", Name = "Básico", MonthlyFee = 40 };
                setup.AddRange(athlete, admin, plan);
                await setup.SaveChangesAsync();
                setup.Memberships.Add(new Membership { AthleteId = athlete.Id, MembershipPlanId = plan.Id, StartDate = Today, PaidThrough = Today });
                var payment = new Payment { AthleteId = athlete.Id, Amount = 40, Currency = Currency.USD, Method = PaymentMethod.Zelle, Reference = "Z1", PaidOn = Today, CreatedAt = clock.Now };
                setup.Payments.Add(payment);
                await setup.SaveChangesAsync();
                (paymentId, athleteId, adminId) = (payment.Id, athlete.Id, admin.Id);
            }

            await using var db1 = NewDb();
            await using var db2 = NewDb();
            var results = await Task.WhenAll(
                Task.Run(() => Finance(db1).ReconcileAsync(paymentId, adminId, true, null)),
                Task.Run(() => Finance(db2).ReconcileAsync(paymentId, adminId, true, null)));

            Assert.Equal(1, results.Count(r => r.Succeeded));
            Assert.Contains("ya fue revisado", results.Single(r => !r.Succeeded).Error);
            await using var check = NewDb();
            Assert.Equal(Today.AddMonths(1), (await check.Memberships.SingleAsync()).PaidThrough);
            Assert.Single(await check.Notifications.Where(n => n.UserId == athleteId).ToListAsync());
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(file)) File.Delete(file);
        }
    }

    // ---------- Restablecimiento por la administración ----------

    private sealed class CapturingEmail(bool configured = true, bool fail = false) : IEmailSender
    {
        public bool IsConfigured => configured;
        public List<(string To, string Text)> Sent { get; } = [];
        public Task<Result> SendAsync(string to, string toName, string subject, string html, string text, CancellationToken ct = default)
        {
            if (fail) return Task.FromResult(Result.Fail("SMTP caído."));
            Sent.Add((to, text));
            return Task.FromResult(Result.Ok());
        }
    }

    private static async Task<ApplicationUser> AthleteWithPassword(UserManager<ApplicationUser> users, string password)
    {
        var u = new ApplicationUser { UserName = "ana@t.test", Email = "ana@t.test", FullName = "Ana" };
        Assert.True((await users.CreateAsync(u, password)).Succeeded);
        await users.AddToRoleAsync(u, Roles.Athlete);
        return u;
    }

    [Fact]
    public async Task Admin_reset_emails_a_generated_password_and_forces_change()
    {
        using var h = new TestHost();
        var email = new CapturingEmail();
        await using var sp = h.IdentityServices(email);
        using var scope = sp.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var onboarding = scope.ServiceProvider.GetRequiredService<AthleteOnboardingService>();
        var original = PasswordGenerator.Generate();
        var athlete = await AthleteWithPassword(users, original);

        var r = await onboarding.ResetPasswordByAdminAsync(athlete.Id, "https://tribu.test/Cuenta/Ingresar");

        Assert.True(r.Succeeded, r.Error);
        var mail = Assert.Single(email.Sent);
        var temp = System.Text.RegularExpressions.Regex.Match(mail.Text, @"Contraseña temporal: (\S+)").Groups[1].Value;
        Assert.StartsWith("T360-", temp);

        var fresh = await users.FindByIdAsync(athlete.Id);
        Assert.True(fresh!.MustChangePassword);
        Assert.False(await users.CheckPasswordAsync(fresh, original));
        Assert.True(await users.CheckPasswordAsync(fresh, temp));
    }

    [Fact]
    public async Task Admin_reset_keeps_the_old_password_when_email_fails_or_is_off()
    {
        using var h = new TestHost();
        await using (var sp = h.IdentityServices(new CapturingEmail(fail: true)))
        {
            using var scope = sp.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var original = PasswordGenerator.Generate();
            var athlete = await AthleteWithPassword(users, original);

            var r = await scope.ServiceProvider.GetRequiredService<AthleteOnboardingService>().ResetPasswordByAdminAsync(athlete.Id, "https://x/");

            Assert.False(r.Succeeded);
            Assert.Contains("no se cambió", r.Error);
            var fresh = await h.Db.Users.AsNoTracking().SingleAsync(u => u.Id == athlete.Id);
            Assert.False(fresh.MustChangePassword);
            using var check = sp.CreateScope();
            var checkUsers = check.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Assert.True(await checkUsers.CheckPasswordAsync((await checkUsers.FindByIdAsync(athlete.Id))!, original));
        }

        using var h2 = new TestHost();
        await using var sp2 = h2.IdentityServices(new CapturingEmail(configured: false));
        using var s2 = sp2.CreateScope();
        var off = await s2.ServiceProvider.GetRequiredService<AthleteOnboardingService>().ResetPasswordByAdminAsync("cualquiera", "https://x/");
        Assert.Contains("SMTP", off.Error);
    }

    [Fact]
    public void Generated_passwords_meet_the_identity_policy()
    {
        for (var i = 0; i < 200; i++)
        {
            var p = PasswordGenerator.Generate();
            Assert.True(p.Length >= 10 && p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit), p);
        }
        Assert.NotEqual(PasswordGenerator.Generate(), PasswordGenerator.Generate());
    }
}

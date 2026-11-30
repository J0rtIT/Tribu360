using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Tests;

/// <summary>Planes configurables, tasa de cambio, avisos, alta de atletas, CSV y edición del horario.</summary>
public class CorrectionsTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(TestHost.Monday8am);

    // ---------- Planes desde appsettings ----------

    private static PlansOptions ThreePlans(decimal basico = 30) => new()
    {
        ExpectedCount = 3,
        Items =
        [
            new() { Key = "basico", Name = "Básico", MonthlyFee = basico, SessionsPerWeek = 3 },
            new() { Key = "maquina", Name = "Máquina", MonthlyFee = 45, SessionsPerWeek = 6 },
            new() { Key = "evolution-360", Name = "Evolution 360", MonthlyFee = 70, SessionsPerWeek = 6 }
        ]
    };

    private sealed class Monitor(PlansOptions value) : IOptionsMonitor<PlansOptions>
    {
        public PlansOptions CurrentValue { get; set; } = value;
        public PlansOptions Get(string? name) => CurrentValue;
        public IDisposable? OnChange(Action<PlansOptions, string?> listener) => null;
    }

    [Fact]
    public void Plans_validator_requires_exact_count_valid_keys_and_no_duplicates()
    {
        var v = new PlansOptionsValidator();
        Assert.True(v.Validate(null, ThreePlans()).Succeeded);

        var two = ThreePlans(); two.Items.RemoveAt(2);
        Assert.True(v.Validate(null, two).Failed);

        var dup = ThreePlans(); dup.Items[1].Key = "basico";
        Assert.Contains("repetidas", v.Validate(null, dup).FailureMessage);

        var bad = ThreePlans(); bad.Items[0].Key = "Básico Plus"; bad.Items[0].MonthlyFee = 0;
        var result = v.Validate(null, bad);
        Assert.True(result.Failed);
        Assert.Contains("clave", result.FailureMessage);
    }

    [Fact]
    public async Task Plan_sync_adds_updates_by_key_and_deactivates_removed_plans()
    {
        using var h = new TestHost();
        var monitor = new Monitor(ThreePlans());
        var catalog = new PlanCatalog(h.Db, monitor, NullLogger<PlanCatalog>.Instance);

        Assert.Equal(new PlanSyncResult(3, 0, 0), await catalog.SyncAsync());
        var basicoId = (await catalog.FindByKeyAsync("basico"))!.Id;

        var changed = ThreePlans(basico: 35);
        changed.Items[2] = new PlanDefinition { Key = "elite", Name = "Élite", MonthlyFee = 90, SessionsPerWeek = 6 };
        monitor.CurrentValue = changed;
        var r = await catalog.SyncAsync();

        Assert.Equal((1, 1, 1), (r.Added, r.Updated, r.Deactivated));
        var basico = await h.Db.MembershipPlans.AsNoTracking().SingleAsync(p => p.Key == "basico");
        Assert.Equal(basicoId, basico.Id);
        Assert.Equal(35m, basico.MonthlyFee);
        Assert.False((await h.Db.MembershipPlans.AsNoTracking().SingleAsync(p => p.Key == "evolution-360")).IsActive);
        Assert.Equal(new PlanSyncResult(0, 0, 0), await catalog.SyncAsync());
    }

    // ---------- Tasa de cambio ----------

    [Fact]
    public async Task Rate_applies_from_its_date_until_the_next_one_and_flags_stale()
    {
        using var h = new TestHost();
        h.AddRate(Today.AddDays(-10), 200m);
        h.AddRate(Today.AddDays(-3), 210m);
        var rates = h.Rates();

        Assert.Null(await rates.GetRateAsync(Today.AddDays(-11)));
        Assert.Equal(200m, (await rates.GetRateAsync(Today.AddDays(-4)))!.VesPerUsd);
        var current = (await rates.GetCurrentAsync())!;
        Assert.Equal(210m, current.VesPerUsd);
        Assert.False(current.IsStale);

        h.Clock.Now = h.Clock.Now.AddDays(1);
        Assert.True((await rates.GetCurrentAsync())!.IsStale);

        var table = await rates.LoadTableAsync(Today);
        Assert.Equal(50m, table.ToUsd(10_500m, Currency.VES, Today));
        Assert.Equal(25m, table.ToUsd(25m, Currency.USD, Today.AddDays(-30)));
        Assert.Null(table.ToUsd(100m, Currency.VES, Today.AddDays(-30)));
    }

    [Fact]
    public async Task Setting_a_rate_upserts_and_rejects_invalid_values()
    {
        using var h = new TestHost();
        var rates = h.Rates();

        Assert.False((await rates.SetAsync(Today, 0, null, "u")).Succeeded);
        Assert.False((await rates.SetAsync(Today.AddDays(1), 200, null, "u")).Succeeded);
        Assert.True((await rates.SetAsync(Today, 200.12345m, null, "u")).Succeeded);
        Assert.True((await rates.SetAsync(Today, 201m, "BCV", "u")).Succeeded);

        var only = await h.Db.ExchangeRates.AsNoTracking().SingleAsync();
        Assert.Equal(201m, only.VesPerUsd);
    }

    [Fact]
    public async Task Bolivar_payment_needs_a_rate_and_extends_solvency_in_usd_with_tolerance()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        var admin = h.AddUser("admin");
        var plan = h.AddPlan(40);
        h.MakeSolvent(a, Today.AddDays(-1), plan);
        var f = h.Finance();

        // 9 950 Bs a 250 Bs/USD = 39,80 USD: dentro del margen del 1 % sobre 40 USD.
        var p = (await f.SubmitPaymentAsync(a.Id, new PaymentInput(9_950m, Currency.VES, PaymentMethod.PagoMovil, PaymentConcept.Mensualidad, "PM1", Today))).Value!;

        var noRate = await f.ReconcileAsync(p.Id, admin.Id, true, null);
        Assert.False(noRate.Succeeded);
        Assert.Contains("tasa", noRate.Error);

        h.AddRate(Today.AddDays(-2), 250m);
        var ok = await f.ReconcileAsync(p.Id, admin.Id, true, null);
        Assert.True(ok.Succeeded, ok.Error);

        var saved = await h.Db.Payments.AsNoTracking().SingleAsync(x => x.Id == p.Id);
        Assert.Equal(250m, saved.RateVesPerUsd);
        Assert.Equal(39.80m, saved.AmountUsd);
        Assert.Equal(Today.AddMonths(1), (await f.GetAthleteAccountAsync(a.Id)).Membership!.PaidThrough);
        Assert.Contains(h.NotificationsFor(a.Id), n => n.Title == "Pago conciliado" && n.Link == "/Atleta/Pagos");
    }

    [Fact]
    public async Task Monthly_summary_is_consolidated_in_usd_and_counts_unconverted()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        var monthStart = new DateOnly(Today.Year, Today.Month, 1);
        h.AddRate(monthStart.AddDays(2), 200m);
        h.Db.Payments.AddRange(
            new Payment { AthleteId = a.Id, Amount = 40, Currency = Currency.USD, PaidOn = Today, Status = PaymentStatus.Conciliado, AmountUsd = 40 },
            new Payment { AthleteId = a.Id, Amount = 8_000, Currency = Currency.VES, PaidOn = Today, Status = PaymentStatus.Conciliado, AmountUsd = 40, RateVesPerUsd = 200 });
        h.Db.Expenses.AddRange(
            new Expense { Category = ExpenseCategory.Servicios, Description = "Luz", Amount = 2_000, Currency = Currency.VES, Date = Today },
            new Expense { Category = ExpenseCategory.Servicios, Description = "Agua", Amount = 10, Currency = Currency.USD, Date = Today },
            new Expense { Category = ExpenseCategory.Otros, Description = "Sin tasa", Amount = 500, Currency = Currency.VES, Date = monthStart });
        await h.Db.SaveChangesAsync();

        var s = await h.Finance().GetMonthlySummaryAsync(Today.Year, Today.Month);

        Assert.Equal(80m, s.Consolidated.Income);
        Assert.Equal(20m, s.Consolidated.Expenses);
        Assert.Equal(60m, s.Consolidated.Net);
        Assert.Equal(1, s.Consolidated.Unconverted);
        Assert.Equal(20m, s.ExpensesByCategoryUsd[ExpenseCategory.Servicios]);
        Assert.Equal(8_000m, s.Totals.Single(t => t.Currency == Currency.VES).Income);
    }

    // ---------- Avisos ----------

    [Fact]
    public async Task Notifications_are_saved_with_the_operation_and_marked_read_per_user()
    {
        using var h = new TestHost();
        var coach = h.AddTrainer(DayOfWeek.Monday, new(10, 0), new(12, 0));
        var a = h.AddUser("ana");
        var s = h.Scheduling();

        var appt = (await s.RequestAsync(a.Id, coach.Id, Today.ToDateTime(new TimeOnly(10, 0)), null)).Value!;
        var toCoach = Assert.Single(h.NotificationsFor(coach.UserId));
        Assert.Equal("Nueva solicitud de cita", toCoach.Title);

        Assert.True((await s.UpdateByTrainerAsync(appt.Id, coach.Id, AppointmentStatus.Confirmada, null)).Succeeded);
        Assert.Contains(h.NotificationsFor(a.Id), n => n.Title == "Cita confirmada");

        var n = h.Notifications();
        Assert.Null(await n.MarkReadAsync(a.Id, toCoach.Id));
        Assert.Equal(1, await n.UnreadCountAsync(coach.UserId));
        Assert.Equal(1, await n.MarkAllReadAsync(coach.UserId));
        Assert.Equal(0, await n.UnreadCountAsync(coach.UserId));
        Assert.Throws<ArgumentException>(() => n.Queue(a.Id, "x", link: "https://otro.sitio"));
    }

    // ---------- CSV de atletas ----------

    [Fact]
    public void Csv_parser_handles_separators_quotes_accents_and_bad_rows()
    {
        var csv = "﻿Nombre;Correo;Teléfono;Plan;Solvente hasta\r\n"
                + "\"Pérez; María\";maria@t.test;+58 412 1234567;BASICO;31/12/2026\r\n"
                + ";;;;\r\n"
                + "Luis;luis@t.test;;;\r\n"
                + "Ana;ana@t.test;;maquina;2026-13-01\r\n"
                + "Rosa;rosa@t.test;;;01/01/2027\r\n";
        var r = AthleteCsv.Parse(csv);

        Assert.Null(r.Error);
        Assert.Equal(4, r.Rows.Count);
        var maria = r.Rows[0].Draft!;
        Assert.Equal(("Pérez; María", "basico", new DateOnly(2026, 12, 31)), (maria.FullName, maria.PlanKey, maria.PaidThrough!.Value));
        Assert.Null(r.Rows[1].Draft!.PlanKey);
        Assert.Contains("Fecha", r.Rows[2].Error);
        Assert.Equal(5, r.Rows[2].Line);
        Assert.Contains("plan", r.Rows[3].Error);

        Assert.NotNull(AthleteCsv.Parse("nombre,correo\r\n\"sin cerrar,x@t.test\r\n").Error);
        Assert.Contains("correo", AthleteCsv.Parse("nombre;telefono\r\nA;1\r\n").Error);
        Assert.Equal("Ana", AthleteCsv.Parse("nombre,correo\nAna,ana@t.test").Rows.Single().Draft!.FullName);
    }

    // ---------- Alta de atletas y correo ----------

    private sealed class CapturingEmail : IEmailSender
    {
        public bool IsConfigured { get; init; } = true;
        public List<(string To, string Subject, string Text)> Sent { get; } = [];
        public Task<Result> SendAsync(string to, string toName, string subject, string html, string text, CancellationToken ct = default)
        {
            Sent.Add((to, subject, text));
            return Task.FromResult(Result.Ok());
        }
    }

    private static string LinkFor(string email, string code) => $"https://tribu.test/Cuenta/Restablecer?email={Uri.EscapeDataString(email)}&code={code}";

    [Fact]
    public async Task Admin_created_athlete_gets_membership_invitation_and_can_set_password()
    {
        using var h = new TestHost();
        h.AddPlan(45, key: "maquina");
        var email = new CapturingEmail();
        await using var sp = h.IdentityServices(email);
        using var scope = sp.CreateScope();
        var onboarding = scope.ServiceProvider.GetRequiredService<AthleteOnboardingService>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var created = await onboarding.CreateAsync(new AthleteDraft("María Pérez", "maria@t.test", null, "maquina", Today.AddDays(20)));
        Assert.True(created.Succeeded, created.Error);
        Assert.False((await onboarding.CreateAsync(new AthleteDraft("Otra", "MARIA@t.test", null, null, null))).Succeeded);
        Assert.False((await onboarding.CreateAsync(new AthleteDraft("Luis", "luis@t.test", null, "no-existe", null))).Succeeded);

        var user = created.Value!;
        Assert.True(await users.IsInRoleAsync(user, Roles.Athlete));
        Assert.False(await users.HasPasswordAsync(user));
        Assert.Equal(Today.AddDays(20), (await h.Db.Memberships.AsNoTracking().SingleAsync(m => m.AthleteId == user.Id)).PaidThrough);

        var access = await onboarding.DeliverAccessLinkAsync(user, LinkFor, invitation: true);
        Assert.True(access.Emailed);
        var mail = Assert.Single(email.Sent);
        Assert.Equal("Tu cuenta en Tribu Máquinas 360", mail.Subject);
        Assert.Contains(access.Link, mail.Text);

        var code = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(new Uri(access.Link).Query)["code"].ToString();
        var token = AthleteOnboardingService.DecodeCode(code)!;
        Assert.True((await users.ResetPasswordAsync(user, token, "Nueva.Clave123")).Succeeded);
        Assert.True(await users.CheckPasswordAsync(user, "Nueva.Clave123"));
        Assert.False((await users.ResetPasswordAsync(user, token, "Otra.Clave456")).Succeeded);
    }

    [Fact]
    public async Task Csv_import_creates_valid_rows_and_reports_the_rest_without_email()
    {
        using var h = new TestHost();
        h.AddPlan(30, key: "basico");
        var email = new CapturingEmail { IsConfigured = false };
        await using var sp = h.IdentityServices(email);
        using var scope = sp.CreateScope();
        var onboarding = scope.ServiceProvider.GetRequiredService<AthleteOnboardingService>();

        var csv = "nombre;correo;telefono;plan;solvente_hasta\n"
                + "Ana Díaz;ana@t.test;;basico;31/12/2026\n"
                + "Repetida;ana@t.test;;;\n"
                + "Sin correo;;;;\n"
                + "Beto Ruiz;beto@t.test;;;\n";
        var report = await onboarding.ImportAsync(csv, LinkFor, sendInvitations: true);

        Assert.Null(report.Error);
        Assert.Equal((2, 2), (report.Created, report.Failed));
        Assert.Empty(email.Sent);
        Assert.All(report.Rows.Where(r => r.Created), r => Assert.StartsWith("https://tribu.test/Cuenta/Restablecer", r.Link));
        Assert.Contains("repetido", report.Rows[1].Message);
        Assert.Equal(2, await h.Db.Users.CountAsync());
    }

    [Fact]
    public async Task Pickup_mode_writes_a_real_eml_file()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tribu360-mail-" + Guid.NewGuid().ToString("N"));
        try
        {
            var options = Options.Create(new EmailOptions { Mode = EmailMode.Pickup, FromAddress = "no-responder@t.test", PickupDirectory = dir });
            var sender = new EmailSender(options, new TestEnv(), NullLogger<EmailSender>.Instance);
            var (subject, html, text) = AccountEmails.Reset("Ana", "https://tribu.test/x", 3);

            Assert.True((await sender.SendAsync("ana@t.test", "Ana", subject, html, text)).Succeeded);

            var file = Assert.Single(Directory.GetFiles(dir, "*.eml"));
            var content = await File.ReadAllTextAsync(file);
            Assert.Contains("To: Ana <ana@t.test>", content);
            Assert.Contains("multipart/alternative", content);

            var smtpWithoutHost = new EmailOptionsValidator().Validate(null, new EmailOptions { Mode = EmailMode.Smtp, FromAddress = "a@t.test" });
            Assert.True(smtpWithoutHost.Failed);
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    private sealed class TestEnv : Microsoft.Extensions.Hosting.IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Testing";
        public string ApplicationName { get; set; } = "Tribu360.Tests";
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = new Microsoft.Extensions.FileProviders.NullFileProvider();
    }

    // ---------- Edición del horario ----------

    [Fact]
    public async Task Editing_a_class_with_bookings_keeps_day_and_capacity_rules_and_notifies()
    {
        using var h = new TestHost();
        var c = h.AddClass(DayOfWeek.Wednesday, new(18, 0), capacity: 3);
        var a = h.AddUser("ana");
        var b = h.AddUser("beto");
        var classes = h.Classes(requireSolvency: false);
        var wednesday = Today.AddDays(2);
        Assert.True((await classes.BookAsync(a.Id, c.Id, wednesday)).Succeeded);
        Assert.True((await classes.BookAsync(b.Id, c.Id, wednesday)).Succeeded);

        ScheduleChange Change(DayOfWeek day, TimeOnly start, int capacity) => new(c.DisciplineId, null, day, start, 60, capacity, null);

        var moveDay = await classes.UpdateScheduleAsync(c.Id, Change(DayOfWeek.Thursday, new(18, 0), 3));
        Assert.False(moveDay.Succeeded);
        Assert.Contains("reserva", moveDay.Error);

        Assert.False((await classes.UpdateScheduleAsync(c.Id, Change(DayOfWeek.Wednesday, new(18, 0), 1))).Succeeded);

        var moved = await classes.UpdateScheduleAsync(c.Id, Change(DayOfWeek.Wednesday, new(19, 0), 2));
        Assert.True(moved.Succeeded, moved.Error);
        Assert.Contains("2 atleta", moved.Value);
        var notice = Assert.Single(h.NotificationsFor(a.Id));
        Assert.Contains("19:00", notice.Body);
        Assert.Single(h.NotificationsFor(b.Id));

        var saved = await h.Db.ClassSchedules.AsNoTracking().SingleAsync(x => x.Id == c.Id);
        Assert.Equal((new TimeOnly(19, 0), 2), (saved.StartTime, saved.Capacity));

        // Sin cambios de hora ni de lugar, no hay aviso nuevo.
        Assert.True((await classes.UpdateScheduleAsync(c.Id, Change(DayOfWeek.Wednesday, new(19, 0), 5))).Succeeded);
        Assert.Single(h.NotificationsFor(a.Id));
    }

    [Fact]
    public async Task Discipline_rename_rejects_duplicates_ignoring_case()
    {
        using var h = new TestHost();
        var trx = h.AddClass(DayOfWeek.Monday, new(7, 0), discipline: "TRX").DisciplineId;
        h.AddClass(DayOfWeek.Monday, new(9, 0), discipline: "HIIT");
        var classes = h.Classes();

        Assert.False((await classes.UpdateDisciplineAsync(trx, "hiit", null)).Succeeded);
        Assert.True((await classes.UpdateDisciplineAsync(trx, "TRX Suspensión", "Con bandas")).Succeeded);
        var d = await h.Db.Disciplines.AsNoTracking().SingleAsync(x => x.Id == trx);
        Assert.Equal(("TRX Suspensión", "Con bandas"), (d.Name, d.Description));
    }

    [Fact]
    public void Week_helpers_start_on_monday()
    {
        Assert.Equal(new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 13).StartOfWeek());
        Assert.Equal(new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 7).StartOfWeek());
        Assert.Equal(6, DayOfWeek.Sunday.MondayIndex());
    }
}

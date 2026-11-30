using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Tests;

public class FinanceAndTimeTests
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(TestHost.Monday8am);

    [Fact]
    public async Task Payment_needs_reference_unless_cash_and_rejects_duplicates()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        var f = h.Finance();

        Assert.False((await f.SubmitPaymentAsync(a.Id, new PaymentInput(40, Currency.USD, PaymentMethod.PagoMovil, PaymentConcept.Mensualidad, null, Today))).Succeeded);
        Assert.True((await f.SubmitPaymentAsync(a.Id, new PaymentInput(40, Currency.USD, PaymentMethod.Efectivo, PaymentConcept.Mensualidad, null, Today))).Succeeded);
        Assert.True((await f.SubmitPaymentAsync(a.Id, new PaymentInput(40, Currency.USD, PaymentMethod.PagoMovil, PaymentConcept.Mensualidad, "1234", Today))).Succeeded);
        Assert.False((await f.SubmitPaymentAsync(a.Id, new PaymentInput(40, Currency.USD, PaymentMethod.PagoMovil, PaymentConcept.Mensualidad, "1234", Today))).Succeeded);
        Assert.False((await f.SubmitPaymentAsync(a.Id, new PaymentInput(40, Currency.USD, PaymentMethod.Efectivo, PaymentConcept.Mensualidad, null, Today.AddDays(1)))).Succeeded);
    }

    [Fact]
    public async Task Reconciled_monthly_fee_extends_solvency_by_full_months()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        var admin = h.AddUser("admin");
        var plan = h.AddPlan(40);
        h.MakeSolvent(a, Today.AddDays(-5), plan);
        var f = h.Finance();
        var p = (await f.SubmitPaymentAsync(a.Id, new PaymentInput(80, Currency.USD, PaymentMethod.Zelle, PaymentConcept.Mensualidad, "Z1", Today))).Value!;

        var r = await f.ReconcileAsync(p.Id, admin.Id, approve: true, note: null);

        Assert.True(r.Succeeded);
        var account = await f.GetAthleteAccountAsync(a.Id);
        Assert.True(account.IsSolvent);
        Assert.Equal(Today.AddMonths(2), account.Membership!.PaidThrough);
    }

    [Fact]
    public async Task Rejection_requires_a_reason_and_monthly_summary_nets_by_currency()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        var admin = h.AddUser("admin");
        var f = h.Finance();
        var p = (await f.SubmitPaymentAsync(a.Id, new PaymentInput(50, Currency.USD, PaymentMethod.Efectivo, PaymentConcept.Evento, null, Today))).Value!;

        Assert.False((await f.ReconcileAsync(p.Id, admin.Id, false, null)).Succeeded);
        Assert.True((await f.ReconcileAsync(p.Id, admin.Id, true, null)).Succeeded);
        h.Db.Expenses.Add(new Expense { Category = ExpenseCategory.Alquiler, Description = "Local", Amount = 20, Currency = Currency.USD, Date = Today, RecordedById = admin.Id });
        await h.Db.SaveChangesAsync();

        var s = await f.GetMonthlySummaryAsync(Today.Year, Today.Month);
        var usd = s.Totals.Single(t => t.Currency == Currency.USD);
        Assert.Equal(50, usd.Income);
        Assert.Equal(30, usd.Net);
    }

    [Fact]
    public async Task Clock_in_out_and_payroll_estimate()
    {
        using var h = new TestHost();
        var u = h.AddUser("coach");
        u.HourlyRate = 10;
        await h.Db.SaveChangesAsync();
        var t = h.Time();

        Assert.True((await t.ClockInAsync(u.Id, null)).Succeeded);
        Assert.False((await t.ClockInAsync(u.Id, null)).Succeeded);
        h.Clock.Now = h.Clock.Now.AddHours(3.5);
        Assert.True((await t.ClockOutAsync(u.Id)).Succeeded);

        var entry = h.Db.TimeEntries.Single();
        Assert.True((await t.SetApprovalAsync(entry.Id, true)).Succeeded);
        var summary = (await t.GetSummaryAsync(Today, Today)).Single();
        Assert.Equal(3.5, summary.ApprovedHours);
        Assert.Equal(35m, summary.EstimatedPay);
    }

    [Fact]
    public async Task Forgotten_clock_out_is_capped()
    {
        using var h = new TestHost();
        var u = h.AddUser("coach");
        var t = h.Time();
        await t.ClockInAsync(u.Id, null);
        h.Clock.Now = h.Clock.Now.AddHours(30);

        await t.ClockOutAsync(u.Id);

        Assert.Equal(TimeTrackingService.MaxShiftHours, h.Db.TimeEntries.Single().Hours);
    }
}

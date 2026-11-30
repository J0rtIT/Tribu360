using Tribu360.Web.Domain;

namespace Tribu360.Tests;

public class ClassBookingTests
{
    private static readonly DateOnly Monday = DateOnly.FromDateTime(TestHost.Monday8am);

    [Fact]
    public async Task Solvent_athlete_books_a_spot()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        h.MakeSolvent(a, Monday.AddDays(20));
        var trx = h.AddClass(DayOfWeek.Monday, new(18, 0));

        var r = await h.Classes().BookAsync(a.Id, trx.Id, Monday);

        Assert.True(r.Succeeded, r.Error);
        var occ = (await h.Classes().GetOccurrencesAsync(Monday, 1, a.Id)).Single();
        Assert.Equal(1, occ.Booked);
        Assert.Equal(r.Value!.Id, occ.MyBookingId);
    }

    [Fact]
    public async Task Athlete_without_solvency_cannot_book()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        h.MakeSolvent(a, Monday.AddDays(-1));
        var trx = h.AddClass(DayOfWeek.Monday, new(18, 0));

        var r = await h.Classes().BookAsync(a.Id, trx.Id, Monday);

        Assert.False(r.Succeeded);
        Assert.Contains("solvencia", r.Error);
    }

    [Fact]
    public async Task Solvency_must_cover_the_class_date()
    {
        using var h = new TestHost();
        var a = h.AddUser("ana");
        h.MakeSolvent(a, Monday.AddDays(3));
        var trx = h.AddClass(DayOfWeek.Monday, new(18, 0));

        var r = await h.Classes().BookAsync(a.Id, trx.Id, Monday.AddDays(7));

        Assert.False(r.Succeeded);
    }

    [Fact]
    public async Task Full_class_rejects_new_bookings()
    {
        using var h = new TestHost();
        var trx = h.AddClass(DayOfWeek.Monday, new(18, 0), capacity: 1);
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");
        var b = h.AddUser("beto");

        Assert.True((await svc.BookAsync(a.Id, trx.Id, Monday)).Succeeded);
        var second = await svc.BookAsync(b.Id, trx.Id, Monday);

        Assert.False(second.Succeeded);
        Assert.Contains("llena", second.Error);
    }

    [Fact]
    public async Task Same_athlete_cannot_book_twice_or_overlap()
    {
        using var h = new TestHost();
        var trx = h.AddClass(DayOfWeek.Monday, new(18, 0));
        var hiit = h.AddClass(DayOfWeek.Monday, new(18, 30), discipline: "HIIT");
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");

        Assert.True((await svc.BookAsync(a.Id, trx.Id, Monday)).Succeeded);
        Assert.False((await svc.BookAsync(a.Id, trx.Id, Monday)).Succeeded);
        var overlap = await svc.BookAsync(a.Id, hiit.Id, Monday);
        Assert.False(overlap.Succeeded);
        Assert.Contains("otra clase", overlap.Error);
    }

    [Fact]
    public async Task Booking_closes_before_class_starts_and_rejects_wrong_weekday()
    {
        using var h = new TestHost();
        var early = h.AddClass(DayOfWeek.Monday, new(8, 20));
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");

        Assert.False((await svc.BookAsync(a.Id, early.Id, Monday)).Succeeded);
        Assert.False((await svc.BookAsync(a.Id, early.Id, Monday.AddDays(1))).Succeeded);
    }

    [Fact]
    public async Task Move_frees_old_spot_and_takes_new_one()
    {
        using var h = new TestHost();
        var mon = h.AddClass(DayOfWeek.Monday, new(18, 0), capacity: 1);
        var wed = h.AddClass(DayOfWeek.Wednesday, new(18, 0), capacity: 1);
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");
        var booked = (await svc.BookAsync(a.Id, mon.Id, Monday)).Value!;

        var moved = await svc.MoveAsync(booked.Id, a.Id, wed.Id, Monday.AddDays(2));

        Assert.True(moved.Succeeded, moved.Error);
        Assert.Equal(BookingStatus.Cancelada, h.Db.ClassBookings.Single(b => b.Id == booked.Id).Status);
        var other = h.AddUser("beto");
        Assert.True((await svc.BookAsync(other.Id, mon.Id, Monday)).Succeeded);
    }

    [Fact]
    public async Task Failed_move_keeps_original_booking()
    {
        using var h = new TestHost();
        var mon = h.AddClass(DayOfWeek.Monday, new(18, 0));
        var wed = h.AddClass(DayOfWeek.Wednesday, new(18, 0), capacity: 1);
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");
        var b = h.AddUser("beto");
        var booked = (await svc.BookAsync(a.Id, mon.Id, Monday)).Value!;
        await svc.BookAsync(b.Id, wed.Id, Monday.AddDays(2));

        var moved = await svc.MoveAsync(booked.Id, a.Id, wed.Id, Monday.AddDays(2));

        Assert.False(moved.Succeeded);
        Assert.Equal(BookingStatus.Reservada, h.Db.ClassBookings.Single(x => x.Id == booked.Id).Status);
    }

    [Fact]
    public async Task Cancel_is_blocked_inside_the_change_window()
    {
        using var h = new TestHost();
        var trx = h.AddClass(DayOfWeek.Monday, new(9, 30));
        var svc = h.Classes(requireSolvency: false);
        var a = h.AddUser("ana");
        var booked = (await svc.BookAsync(a.Id, trx.Id, Monday)).Value!;

        var r = await svc.CancelAsync(booked.Id, a.Id);

        Assert.False(r.Succeeded);
    }
}

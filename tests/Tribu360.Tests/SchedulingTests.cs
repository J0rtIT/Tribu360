using Tribu360.Web.Domain;

namespace Tribu360.Tests;

public class SchedulingTests
{
    private static readonly DateOnly Monday = DateOnly.FromDateTime(TestHost.Monday8am);

    [Fact]
    public async Task Slots_respect_availability_lead_time_and_capacity()
    {
        using var h = new TestHost();
        var t = h.AddTrainer(DayOfWeek.Monday, new(8, 0), new(12, 0));
        var svc = h.Scheduling();

        var slots = await svc.GetAvailableSlotsAsync(t.Id, Monday);

        // 08:00 ya pasó el margen de 60 min: quedan 09, 10 y 11
        Assert.Equal([9, 10, 11], slots.Select(s => s.Start.Hour));

        var a = h.AddUser("ana");
        Assert.True((await svc.RequestAsync(a.Id, t.Id, Monday.ToDateTime(new TimeOnly(10, 0)), null)).Succeeded);
        Assert.DoesNotContain(await svc.GetAvailableSlotsAsync(t.Id, Monday), s => s.Start.Hour == 10);
    }

    [Fact]
    public async Task Athlete_cannot_double_book_the_same_hour()
    {
        using var h = new TestHost();
        var t1 = h.AddTrainer(DayOfWeek.Monday, new(8, 0), new(12, 0));
        var t2 = h.AddTrainer(DayOfWeek.Monday, new(8, 0), new(12, 0));
        var a = h.AddUser("ana");
        var svc = h.Scheduling();
        var at10 = Monday.ToDateTime(new TimeOnly(10, 0));

        Assert.True((await svc.RequestAsync(a.Id, t1.Id, at10, null)).Succeeded);
        var r = await svc.RequestAsync(a.Id, t2.Id, at10, null);

        Assert.False(r.Succeeded);
    }

    [Fact]
    public async Task Trainer_status_transitions_are_validated()
    {
        using var h = new TestHost();
        var t = h.AddTrainer(DayOfWeek.Monday, new(8, 0), new(12, 0));
        var a = h.AddUser("ana");
        var svc = h.Scheduling();
        var appt = (await svc.RequestAsync(a.Id, t.Id, Monday.ToDateTime(new TimeOnly(10, 0)), null)).Value!;

        Assert.False((await svc.UpdateByTrainerAsync(appt.Id, t.Id, AppointmentStatus.Completada, null)).Succeeded);
        Assert.True((await svc.UpdateByTrainerAsync(appt.Id, t.Id, AppointmentStatus.Confirmada, null)).Succeeded);
        h.Clock.Now = Monday.ToDateTime(new TimeOnly(11, 0));
        Assert.True((await svc.UpdateByTrainerAsync(appt.Id, t.Id, AppointmentStatus.Completada, null)).Succeeded);
    }
}

using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Application.Requests;
using ATX.Application.Services;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using ATX.Domain.Enums;
using ATX.Domain.Services;
using ATX.Infrastructure;
using ATX.Infrastructure.Persistence;
using ATX.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

internal static class EventScheduleTests
{
    public static Task DomainSingleDayEventWindow()
    {
        var atxEvent = BuildEvent(new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59));

        AssertEqual(EventStatus.Upcoming, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 2, 21, 59, 59)), "event should be upcoming before midnight in Madrid");
        AssertEqual(EventStatus.Ongoing, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 2, 22, 0, 0)), "event should open at midnight in Madrid");
        AssertEqual(EventStatus.Ongoing, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 3, 21, 59, 59)), "event should remain open through its final local day");
        AssertEqual(EventStatus.Finished, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 3, 22, 0, 0)), "event should close at the next local midnight");

        atxEvent.IsActive = false;
        AssertEqual(EventStatus.Paused, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 3, 12, 0, 0)), "paused state should take priority over dates");
        return Task.CompletedTask;
    }

    public static Task DomainOvernightEventWindow()
    {
        var atxEvent = BuildEvent(new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 1, new TimeOnly(6, 0));

        AssertEqual(EventStatus.Ongoing, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 4, 3, 59, 59)), "event should accept check-ins before 06:00 in Madrid");
        AssertEqual(EventStatus.Finished, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 4, 4, 0, 0)), "event should close exactly at 06:00 in Madrid");
        return Task.CompletedTask;
    }

    public static Task DomainMultiDayGraceWindow()
    {
        var atxEvent = BuildEvent(new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 3, new TimeOnly(18, 30));

        AssertEqual(EventStatus.Ongoing, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 6, 16, 29, 59)), "event should remain open until the configured third-day cutoff in Madrid");
        AssertEqual(EventStatus.Finished, EventSchedulePolicy.GetStatus(atxEvent, Utc(2026, 7, 6, 16, 30, 0)), "event should close exactly at the configured third-day cutoff in Madrid");
        return Task.CompletedTask;
    }

    public static Task DomainEventWindowDaylightSaving()
    {
        var winterEvent = BuildEvent(new DateOnly(2026, 1, 15), new DateOnly(2026, 1, 15), 0, new TimeOnly(23, 59, 59));
        var summerEvent = BuildEvent(new DateOnly(2026, 7, 15), new DateOnly(2026, 7, 15), 0, new TimeOnly(23, 59, 59));

        AssertEqual(Utc(2026, 1, 14, 23, 0, 0), EventSchedulePolicy.GetUtcWindow(winterEvent).OpensAt, "winter midnight should use CET");
        AssertEqual(Utc(2026, 7, 14, 22, 0, 0), EventSchedulePolicy.GetUtcWindow(summerEvent).OpensAt, "summer midnight should use CEST");
        return Task.CompletedTask;
    }

    public static async Task ServiceRejectsInvalidEventDateRange()
    {
        await using var provider = BuildProvider();
        await using var scope = CreateUserScope(provider, DemoIds.Marcos);
        var eventService = scope.ServiceProvider.GetRequiredService<IEventService>();

        await AssertThrowsAsync(() => eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Invalid dates", null, null, 2, new DateOnly(2026, 7, 4), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None));

        await AssertThrowsAsync(() => eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Invalid close day", null, null, 2, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 4, new TimeOnly(6, 0)),
            CancellationToken.None));
    }

    public static async Task ServiceFiltersEventsByCheckInWindow()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<InMemoryAtxStore>();
        provider.GetRequiredService<TestClock>().UtcNow = Utc(2026, 7, 4, 3, 0, 0);

        foreach (var atxEvent in store.Events)
        {
            atxEvent.StartDate = new DateOnly(2026, 7, 5);
            atxEvent.EndDate = new DateOnly(2026, 7, 5);
        }

        var overnight = store.Events.Single(atxEvent => atxEvent.Id == DemoIds.FestivalOrtigueira);
        overnight.StartDate = new DateOnly(2026, 7, 3);
        overnight.EndDate = new DateOnly(2026, 7, 3);
        overnight.CheckInCloseDayOffset = 1;
        overnight.CheckInCloseTime = new TimeOnly(6, 0);

        await using var scope = CreateUserScope(provider, DemoIds.Adrian);
        var available = await scope.ServiceProvider.GetRequiredService<ICheckInService>().GetAvailableEventsAsync(CancellationToken.None);

        AssertEqual(1, available.Count, "only the overnight event should be available");
        AssertEqual(DemoIds.FestivalOrtigueira, available.Single().EventId, "overnight event should remain available during its extension");
    }

    public static async Task ServiceRejectsCheckInAfterWindow()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<InMemoryAtxStore>();
        provider.GetRequiredService<TestClock>().UtcNow = Utc(2026, 7, 4, 4, 0, 0);

        var atxEvent = store.Events.Single(existing => existing.Id == DemoIds.FestivalOrtigueira);
        atxEvent.StartDate = new DateOnly(2026, 7, 3);
        atxEvent.EndDate = new DateOnly(2026, 7, 3);
        atxEvent.CheckInCloseDayOffset = 1;
        atxEvent.CheckInCloseTime = new TimeOnly(6, 0);

        await using var scope = CreateUserScope(provider, DemoIds.Adrian);
        await AssertThrowsAsync(() => scope.ServiceProvider.GetRequiredService<ICheckInService>().CreateCheckInAsync(
            atxEvent.Id,
            new CreateCheckInRequest("https://example.com/check-in.jpg"),
            CancellationToken.None));
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddSingleton<TestClock>();
        services.AddSingleton<IClock>(provider => provider.GetRequiredService<TestClock>());
        services.AddScoped<ICurrentUserContext, DemoCurrentUserContext>();
        services.AddSingleton<InMemoryAtxStore>();
        services.AddScoped<IProfileRepository, InMemoryProfileRepository>();
        services.AddScoped<IGroupRepository, InMemoryGroupRepository>();
        services.AddScoped<IEventRepository, InMemoryEventRepository>();
        services.AddScoped<ICheckInRepository, InMemoryCheckInRepository>();
        services.AddAtxServices();
        return services.BuildServiceProvider();
    }

    private static AsyncServiceScope CreateUserScope(ServiceProvider provider, Guid userId)
    {
        var accessor = provider.GetRequiredService<IHttpContextAccessor>();
        accessor.HttpContext = new DefaultHttpContext();
        accessor.HttpContext.Request.Headers["X-User-Id"] = userId.ToString();
        return provider.CreateAsyncScope();
    }

    private static AtxEvent BuildEvent(DateOnly startDate, DateOnly endDate, short closeDayOffset, TimeOnly closeTime)
    {
        return new AtxEvent
        {
            Id = Guid.NewGuid(),
            GroupId = DemoIds.NightOwls,
            CreatedByUserId = DemoIds.Marcos,
            Name = "Scheduled event",
            PointsReward = 2,
            IsActive = true,
            StartDate = startDate,
            EndDate = endDate,
            CheckInCloseDayOffset = closeDayOffset,
            CheckInCloseTime = closeTime,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute, int second)
    {
        return new DateTimeOffset(year, month, day, hour, minute, second, TimeSpan.Zero);
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message}. Expected {expected}, got {actual}.");
        }
    }

    private static async Task AssertThrowsAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (AtxException)
        {
            return;
        }

        throw new InvalidOperationException("Expected an ATX exception.");
    }

    private sealed class TestClock : IClock
    {
        public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UtcNow;
    }
}

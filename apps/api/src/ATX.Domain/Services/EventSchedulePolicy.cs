using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Domain.Services;

public static class EventSchedulePolicy
{
    private const string EventTimeZoneId = "Europe/Madrid";

    public static EventStatus GetStatus(AtxEvent atxEvent, DateTimeOffset utcNow)
    {
        if (!atxEvent.IsActive)
        {
            return EventStatus.Paused;
        }

        var (opensAt, closesAt) = GetUtcWindow(atxEvent);
        if (utcNow < opensAt)
        {
            return EventStatus.Upcoming;
        }

        return utcNow < closesAt ? EventStatus.Ongoing : EventStatus.Finished;
    }

    public static bool AllowsCheckIn(AtxEvent atxEvent, DateTimeOffset utcNow)
    {
        return GetStatus(atxEvent, utcNow) == EventStatus.Ongoing;
    }

    public static (DateTimeOffset OpensAt, DateTimeOffset ClosesAt) GetUtcWindow(AtxEvent atxEvent)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(EventTimeZoneId);
        var opensAt = ToUtc(atxEvent.StartDate, TimeOnly.MinValue, timeZone);
        var closesAt = atxEvent.CheckInCloseDayOffset == 0
            ? ToUtc(atxEvent.EndDate.AddDays(1), TimeOnly.MinValue, timeZone)
            : ToUtc(atxEvent.EndDate.AddDays(atxEvent.CheckInCloseDayOffset), atxEvent.CheckInCloseTime, timeZone);

        return (opensAt, closesAt);
    }

    private static DateTimeOffset ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo timeZone)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        var offset = timeZone.GetUtcOffset(local);
        return new DateTimeOffset(local, offset).ToUniversalTime();
    }
}

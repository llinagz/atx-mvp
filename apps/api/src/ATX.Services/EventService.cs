using ATX.Application.Abstractions;
using ATX.Application.DTOs;
using ATX.Application.Repositories;
using ATX.Application.Requests;
using ATX.Application.Services;
using ATX.Domain.Common;
using ATX.Domain.Entities;

namespace ATX.Services;

internal sealed class EventService : IEventService
{
    private readonly ICurrentUserContext currentUser;
    private readonly IClock clock;
    private readonly IGroupRepository groups;
    private readonly IEventRepository events;
    private readonly IMediaSigner? mediaSigner;

    public EventService(ICurrentUserContext currentUser, IClock clock, IGroupRepository groups, IEventRepository events, IMediaSigner? mediaSigner = null)
    {
        this.currentUser = currentUser;
        this.clock = clock;
        this.groups = groups;
        this.events = events;
        this.mediaSigner = mediaSigner;
    }

    public async Task<EventDto> GetEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        var group = await RequireGroupAsync(atxEvent.GroupId, cancellationToken);
        await RequireMembershipAsync(group.Id, cancellationToken);

        return DtoMapper.ToDto(atxEvent, group, clock.UtcNow);
    }

    public async Task<IReadOnlyCollection<EventDto>> GetGroupEventsAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireMembershipAsync(groupId, cancellationToken);

        return (await events.GetByGroupIdAsync(groupId, cancellationToken))
            .OrderBy(atxEvent => atxEvent.StartDate)
            .ThenBy(atxEvent => atxEvent.Name)
            .Select(atxEvent => DtoMapper.ToDto(atxEvent, group, clock.UtcNow))
            .ToArray();
    }

    public async Task<EventDto> CreateEventAsync(Guid groupId, CreateEventRequest request, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireMembershipAsync(groupId, cancellationToken);
        var schedule = ValidateSchedule(
            request.StartDate,
            request.EndDate,
            request.CheckInCloseDayOffset,
            request.CheckInCloseTime);

        var atxEvent = new AtxEvent
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            CreatedByUserId = currentUser.UserId,
            Name = RequireText(request.Name, "name"),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            PointsReward = RequirePositivePoints(request.PointsReward),
            IsActive = true,
            StartDate = schedule.StartDate,
            EndDate = schedule.EndDate,
            CheckInCloseDayOffset = schedule.CloseDayOffset,
            CheckInCloseTime = schedule.CloseTime,
            CreatedAt = clock.UtcNow
        };

        await events.AddAsync(atxEvent, cancellationToken);
        return DtoMapper.ToDto(atxEvent, group, clock.UtcNow);
    }

    public async Task<EventDto> UpdateEventAsync(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        var group = await RequireGroupAsync(atxEvent.GroupId, cancellationToken);
        await RequireEventManagementAsync(atxEvent, cancellationToken);
        var schedule = ValidateSchedule(
            request.StartDate,
            request.EndDate,
            request.CheckInCloseDayOffset,
            request.CheckInCloseTime);

        var previousImage = atxEvent.ImageUrl;
        atxEvent.Name = RequireText(request.Name, "name");
        atxEvent.Description = request.Description;
        atxEvent.ImageUrl = request.ImageUrl;
        atxEvent.PointsReward = RequirePositivePoints(request.PointsReward);
        atxEvent.IsActive = request.IsActive;
        atxEvent.StartDate = schedule.StartDate;
        atxEvent.EndDate = schedule.EndDate;
        atxEvent.CheckInCloseDayOffset = schedule.CloseDayOffset;
        atxEvent.CheckInCloseTime = schedule.CloseTime;

        await events.UpdateAsync(atxEvent, cancellationToken);
        await StoredMedia.DeleteReplacedAsync(mediaSigner, previousImage, atxEvent.ImageUrl, cancellationToken);
        return DtoMapper.ToDto(atxEvent, group, clock.UtcNow);
    }

    public async Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        await RequireEventManagementAsync(atxEvent, cancellationToken);
        await events.DeleteAsync(eventId, cancellationToken);
    }

    private async Task<Group> RequireGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        return await groups.GetByIdAsync(groupId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "group.not_found", "Group was not found.");
    }

    private async Task<AtxEvent> RequireEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        return await events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "event.not_found", "Event was not found.");
    }

    private async Task RequireMembershipAsync(Guid groupId, CancellationToken cancellationToken)
    {
        _ = await groups.GetMemberAsync(groupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");
    }

    private async Task RequireEventManagementAsync(AtxEvent atxEvent, CancellationToken cancellationToken)
    {
        var member = await groups.GetMemberAsync(atxEvent.GroupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");

        if (DtoMapper.IsAdmin(member) || atxEvent.CreatedByUserId == currentUser.UserId)
        {
            return;
        }

        throw new AtxException(
            AtxErrorKind.Forbidden,
            "event.not_manager",
            "Only the event creator or a group administrator can manage this event.");
    }

    private async Task RequireAdminAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var member = await groups.GetMemberAsync(groupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");

        if (!DtoMapper.IsAdmin(member))
        {
            throw new AtxException(AtxErrorKind.Forbidden, "group.not_admin", "Only group admins can perform this action.");
        }
    }

    private static string RequireText(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AtxException(AtxErrorKind.Validation, "validation.required", $"{field} is required.");
        }

        return value.Trim();
    }

    private static int RequirePositivePoints(int points)
    {
        if (points <= 0)
        {
            throw new AtxException(AtxErrorKind.Validation, "event.points_invalid", "Event points must be greater than zero.");
        }

        return points;
    }

    private static (DateOnly StartDate, DateOnly EndDate, short CloseDayOffset, TimeOnly CloseTime) ValidateSchedule(
        DateOnly startDate,
        DateOnly endDate,
        short closeDayOffset,
        TimeOnly closeTime)
    {
        if (endDate < startDate)
        {
            throw new AtxException(AtxErrorKind.Validation, "event.dates_invalid", "Event end date cannot be before its start date.");
        }

        if (closeDayOffset < 0 || closeDayOffset > 3)
        {
            throw new AtxException(AtxErrorKind.Validation, "event.close_day_invalid", "Check-in close day must be between the final event day and three days later.");
        }

        return (
            startDate,
            endDate,
            closeDayOffset,
            closeDayOffset == 0 ? new TimeOnly(23, 59, 59) : closeTime);
    }
}

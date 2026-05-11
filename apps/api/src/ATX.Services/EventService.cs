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

    public EventService(ICurrentUserContext currentUser, IClock clock, IGroupRepository groups, IEventRepository events)
    {
        this.currentUser = currentUser;
        this.clock = clock;
        this.groups = groups;
        this.events = events;
    }

    public async Task<EventDto> GetEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        var group = await RequireGroupAsync(atxEvent.GroupId, cancellationToken);
        await RequireMembershipAsync(group.Id, cancellationToken);

        return DtoMapper.ToDto(atxEvent, group);
    }

    public async Task<IReadOnlyCollection<EventDto>> GetGroupEventsAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireMembershipAsync(groupId, cancellationToken);

        return (await events.GetByGroupIdAsync(groupId, cancellationToken))
            .OrderByDescending(atxEvent => atxEvent.IsActive)
            .ThenByDescending(atxEvent => atxEvent.CreatedAt)
            .Select(atxEvent => DtoMapper.ToDto(atxEvent, group))
            .ToArray();
    }

    public async Task<EventDto> CreateEventAsync(Guid groupId, CreateEventRequest request, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireAdminAsync(groupId, cancellationToken);

        var atxEvent = new AtxEvent
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            Name = RequireText(request.Name, "name"),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            PointsReward = RequirePositivePoints(request.PointsReward),
            IsActive = true,
            CreatedAt = clock.UtcNow
        };

        await events.AddAsync(atxEvent, cancellationToken);
        return DtoMapper.ToDto(atxEvent, group);
    }

    public async Task<EventDto> UpdateEventAsync(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        var group = await RequireGroupAsync(atxEvent.GroupId, cancellationToken);
        await RequireAdminAsync(group.Id, cancellationToken);

        atxEvent.Name = RequireText(request.Name, "name");
        atxEvent.Description = request.Description;
        atxEvent.ImageUrl = request.ImageUrl;
        atxEvent.PointsReward = RequirePositivePoints(request.PointsReward);
        atxEvent.IsActive = request.IsActive;

        await events.UpdateAsync(atxEvent, cancellationToken);
        return DtoMapper.ToDto(atxEvent, group);
    }

    public async Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var atxEvent = await RequireEventAsync(eventId, cancellationToken);
        await RequireAdminAsync(atxEvent.GroupId, cancellationToken);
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
}

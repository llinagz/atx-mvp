using ATX.Application.DTOs;
using ATX.Application.Requests;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/groups")]
public sealed class GroupsController : ControllerBase
{
    private readonly IGroupService groups;
    private readonly IEventService events;

    public GroupsController(IGroupService groups, IEventService events)
    {
        this.groups = groups;
        this.events = events;
    }

    [HttpGet]
    public Task<IReadOnlyCollection<GroupDto>> GetMyGroups(CancellationToken cancellationToken)
    {
        return groups.GetMyGroupsAsync(cancellationToken);
    }

    [HttpGet("created")]
    public Task<IReadOnlyCollection<GroupDto>> GetCreatedGroups(CancellationToken cancellationToken)
    {
        return groups.GetCreatedGroupsAsync(cancellationToken);
    }

    [HttpGet("{groupId:guid}")]
    public Task<GroupDetailDto> GetGroup(Guid groupId, CancellationToken cancellationToken)
    {
        return groups.GetGroupAsync(groupId, cancellationToken);
    }

    [HttpPost]
    public Task<GroupDto> CreateGroup(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        return groups.CreateGroupAsync(request, cancellationToken);
    }

    [HttpPatch("{groupId:guid}")]
    public Task<GroupDto> UpdateGroup(Guid groupId, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        return groups.UpdateGroupAsync(groupId, request, cancellationToken);
    }

    [HttpDelete("{groupId:guid}")]
    public Task DeleteGroup(Guid groupId, CancellationToken cancellationToken)
    {
        return groups.DeleteGroupAsync(groupId, cancellationToken);
    }

    [HttpPost("{groupId:guid}/invites")]
    public Task<GroupInviteDto> CreateInvite(Guid groupId, CancellationToken cancellationToken)
    {
        return groups.CreateInviteAsync(groupId, cancellationToken);
    }

    [HttpPatch("{groupId:guid}/members/{userId:guid}/points")]
    public Task<GroupMemberDto> AdjustMemberPoints(Guid groupId, Guid userId, AdjustMemberPointsRequest request, CancellationToken cancellationToken)
    {
        return groups.AdjustMemberPointsAsync(groupId, userId, request, cancellationToken);
    }

    [HttpPatch("{groupId:guid}/members/{userId:guid}/role")]
    public Task<GroupMemberDto> UpdateMemberRole(Guid groupId, Guid userId, UpdateMemberRoleRequest request, CancellationToken cancellationToken)
    {
        return groups.UpdateMemberRoleAsync(groupId, userId, request, cancellationToken);
    }

    [HttpPost("{groupId:guid}/leave")]
    public Task LeaveGroup(Guid groupId, LeaveGroupRequest request, CancellationToken cancellationToken)
    {
        return groups.LeaveGroupAsync(groupId, request, cancellationToken);
    }

    [HttpGet("{groupId:guid}/events")]
    public Task<IReadOnlyCollection<EventDto>> GetEvents(Guid groupId, CancellationToken cancellationToken)
    {
        return events.GetGroupEventsAsync(groupId, cancellationToken);
    }

    [HttpPost("{groupId:guid}/events")]
    public Task<EventDto> CreateEvent(Guid groupId, CreateEventRequest request, CancellationToken cancellationToken)
    {
        return events.CreateEventAsync(groupId, request, cancellationToken);
    }
}

using ATX.Application.Abstractions;
using ATX.Application.DTOs;
using ATX.Application.Repositories;
using ATX.Application.Requests;
using ATX.Application.Services;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using ATX.Domain.Enums;
using ATX.Domain.Services;

namespace ATX.Services;

internal sealed class GroupService : IGroupService
{
    private readonly ICurrentUserContext currentUser;
    private readonly IClock clock;
    private readonly IProfileRepository profiles;
    private readonly IGroupRepository groups;
    private readonly IEventRepository events;
    private readonly IMediaSigner? mediaSigner;

    public GroupService(
        ICurrentUserContext currentUser,
        IClock clock,
        IProfileRepository profiles,
        IGroupRepository groups,
        IEventRepository events,
        IMediaSigner? mediaSigner = null)
    {
        this.currentUser = currentUser;
        this.clock = clock;
        this.profiles = profiles;
        this.groups = groups;
        this.events = events;
        this.mediaSigner = mediaSigner;
    }

    public async Task<IReadOnlyCollection<GroupDto>> GetMyGroupsAsync(CancellationToken cancellationToken)
    {
        var userGroups = await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken);
        return await MapGroupsAsync(userGroups, cancellationToken);
    }

    public async Task<IReadOnlyCollection<GroupDto>> GetCreatedGroupsAsync(CancellationToken cancellationToken)
    {
        var createdGroups = await groups.GetCreatedByUserIdAsync(currentUser.UserId, cancellationToken);
        return await MapGroupsAsync(createdGroups, cancellationToken);
    }

    public async Task<GroupDetailDto> GetGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireMembershipAsync(groupId, currentUser.UserId, cancellationToken);

        var members = await groups.GetMembersAsync(groupId, cancellationToken);
        var memberProfiles = await profiles.GetByIdsAsync(members.Select(member => member.UserId).ToArray(), cancellationToken);
        var memberDtos = members
            .OrderByDescending(member => member.TotalPoints)
            .Select(member => DtoMapper.ToDto(member, memberProfiles.FirstOrDefault(profile => profile.Id == member.UserId)))
            .ToArray();
        var groupEvents = (await events.GetByGroupIdAsync(groupId, cancellationToken))
            .OrderBy(atxEvent => atxEvent.StartDate)
            .ThenBy(atxEvent => atxEvent.Name)
            .Select(atxEvent => DtoMapper.ToDto(atxEvent, group, clock.UtcNow))
            .ToArray();

        var groupDto = await MapGroupAsync(group, cancellationToken);
        return new GroupDetailDto(groupDto, memberDtos, groupEvents);
    }

    public async Task<GroupDto> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var group = new Group
        {
            Id = Guid.NewGuid(),
            Name = RequireText(request.Name, "name"),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            CreatorId = currentUser.UserId,
            CreatedAt = now
        };
        var creator = new GroupMember
        {
            GroupId = group.Id,
            UserId = currentUser.UserId,
            Role = MemberRole.Creator,
            TotalPoints = 0,
            JoinedAt = now
        };

        await groups.AddAsync(group, creator, cancellationToken);
        return await MapGroupAsync(group, cancellationToken);
    }

    public async Task<GroupDto> UpdateGroupAsync(Guid groupId, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireAdminAsync(groupId, cancellationToken);

        var previousImage = group.ImageUrl;
        group.Name = RequireText(request.Name, "name");
        group.Description = request.Description;
        group.ImageUrl = request.ImageUrl;

        await groups.UpdateAsync(group, cancellationToken);
        await StoredMedia.DeleteReplacedAsync(mediaSigner, previousImage, group.ImageUrl, cancellationToken);
        return await MapGroupAsync(group, cancellationToken);
    }

    public async Task DeleteGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireCreatorAsync(group, cancellationToken);
        await groups.DeleteAsync(groupId, cancellationToken);
    }

    public async Task<GroupInviteDto> CreateInviteAsync(Guid groupId, CancellationToken cancellationToken)
    {
        await RequireGroupAsync(groupId, cancellationToken);
        await RequireAdminAsync(groupId, cancellationToken);

        var token = InviteToken.Create();
        var now = clock.UtcNow;
        var invite = new GroupInvite
        {
            Id = Guid.NewGuid(),
            GroupId = groupId,
            TokenHash = InviteToken.Hash(token),
            CreatedBy = currentUser.UserId,
            CreatedAt = now,
            ExpiresAt = now.AddDays(7)
        };

        await groups.AddInviteAsync(invite, cancellationToken);
        return new GroupInviteDto(invite.Id, invite.GroupId, $"/join/{token}", invite.CreatedAt, invite.ExpiresAt.Value);
    }

    public async Task<GroupDto> JoinByInviteAsync(string token, CancellationToken cancellationToken)
    {
        var tokenHash = InviteToken.Hash(token);
        var invite = await groups.GetInviteByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Conflict, "invite.invalid", "Invite is not active.");
        var profile = await profiles.GetByIdAsync(currentUser.UserId, cancellationToken);
        if (profile is null)
        {
            profile = new Profile
            {
                Id = currentUser.UserId,
                Username = CreateInviteUsername(),
                FullName = currentUser.Email,
                UpdatedAt = clock.UtcNow
            };
        }

        await groups.AcceptInviteAsync(tokenHash, profile, clock.UtcNow, cancellationToken);
        var group = await RequireGroupAsync(invite.GroupId, cancellationToken);
        return await MapGroupAsync(group, cancellationToken);
    }

    public async Task<GroupMemberDto> AdjustMemberPointsAsync(Guid groupId, Guid userId, AdjustMemberPointsRequest request, CancellationToken cancellationToken)
    {
        await RequireAdminAsync(groupId, cancellationToken);
        var member = await groups.GetMemberAsync(groupId, userId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "member.not_found", "Member was not found.");

        member.TotalPoints = Math.Max(0, request.TotalPoints);
        await groups.UpdateMemberAsync(member, cancellationToken);

        var profile = await profiles.GetByIdAsync(userId, cancellationToken);
        return DtoMapper.ToDto(member, profile);
    }

    public async Task<GroupMemberDto> UpdateMemberRoleAsync(Guid groupId, Guid userId, UpdateMemberRoleRequest request, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        await RequireCreatorAsync(group, cancellationToken);

        if (group.CreatorId == userId)
        {
            throw new AtxException(AtxErrorKind.Conflict, "group.creator_role_locked", "The creator role can only be transferred when leaving the group.");
        }

        if (request.Role == MemberRole.Creator)
        {
            throw new AtxException(AtxErrorKind.Validation, "group.creator_transfer_required", "Use the leave flow to transfer the creator role.");
        }

        var member = await groups.GetMemberAsync(groupId, userId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "member.not_found", "Member was not found.");

        member.Role = request.Role;
        await groups.UpdateMemberAsync(member, cancellationToken);

        var profile = await profiles.GetByIdAsync(userId, cancellationToken);
        return DtoMapper.ToDto(member, profile);
    }

    public async Task LeaveGroupAsync(Guid groupId, LeaveGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await RequireGroupAsync(groupId, cancellationToken);
        var member = await RequireMembershipAsync(groupId, currentUser.UserId, cancellationToken);
        var members = await groups.GetMembersAsync(groupId, cancellationToken);

        if (member.Role != MemberRole.Creator)
        {
            await groups.RemoveMemberAsync(groupId, currentUser.UserId, cancellationToken);
            return;
        }

        if (members.Count <= 1)
        {
            throw new AtxException(AtxErrorKind.Conflict, "group.creator_cannot_leave_last_member", "Delete the group instead of leaving when you are the only member.");
        }

        var transferUserId = request.TransferCreatorToUserId
            ?? throw new AtxException(AtxErrorKind.Validation, "group.creator_transfer_required", "Choose an administrator to receive the creator role before leaving.");

        if (transferUserId == currentUser.UserId)
        {
            throw new AtxException(AtxErrorKind.Validation, "group.creator_transfer_self", "Choose another administrator before leaving.");
        }

        var nextCreator = members.FirstOrDefault(existing => existing.UserId == transferUserId)
            ?? throw new AtxException(AtxErrorKind.NotFound, "member.not_found", "Member was not found.");

        if (nextCreator.Role != MemberRole.Administrator)
        {
            throw new AtxException(AtxErrorKind.Conflict, "group.creator_transfer_requires_admin", "Promote a member to administrator before transferring the group.");
        }

        await groups.TransferCreatorAndRemoveMemberAsync(groupId, currentUser.UserId, transferUserId, cancellationToken);
    }

    private async Task<IReadOnlyCollection<GroupDto>> MapGroupsAsync(IReadOnlyCollection<Group> source, CancellationToken cancellationToken)
    {
        var result = new List<GroupDto>();

        foreach (var group in source.OrderBy(group => group.Name))
        {
            result.Add(await MapGroupAsync(group, cancellationToken));
        }

        return result;
    }

    private async Task<GroupDto> MapGroupAsync(Group group, CancellationToken cancellationToken)
    {
        var member = await groups.GetMemberAsync(group.Id, currentUser.UserId, cancellationToken);
        var members = await groups.GetMembersAsync(group.Id, cancellationToken);
        var activeEvents = (await events.GetByGroupIdAsync(group.Id, cancellationToken))
            .Count(atxEvent => EventSchedulePolicy.GetStatus(atxEvent, clock.UtcNow) == EventStatus.Ongoing);

        return new GroupDto(
            group.Id,
            group.Name,
            group.Description,
            group.ImageUrl,
            group.CreatorId,
            member?.Role ?? MemberRole.Member,
            member?.TotalPoints ?? 0,
            members.Count,
            activeEvents,
            group.CreatedAt);
    }

    private async Task<Group> RequireGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        return await groups.GetByIdAsync(groupId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "group.not_found", "Group was not found.");
    }

    private async Task<GroupMember> RequireMembershipAsync(Guid groupId, Guid userId, CancellationToken cancellationToken)
    {
        return await groups.GetMemberAsync(groupId, userId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");
    }

    private async Task<GroupMember> RequireAdminAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var member = await RequireMembershipAsync(groupId, currentUser.UserId, cancellationToken);
        if (!DtoMapper.IsAdmin(member))
        {
            throw new AtxException(AtxErrorKind.Forbidden, "group.not_admin", "Only group admins can perform this action.");
        }

        return member;
    }

    private async Task RequireCreatorAsync(Group group, CancellationToken cancellationToken)
    {
        await RequireMembershipAsync(group.Id, currentUser.UserId, cancellationToken);
        if (group.CreatorId != currentUser.UserId)
        {
            throw new AtxException(AtxErrorKind.Forbidden, "group.not_creator", "Only the group creator can delete this group.");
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

    private string CreateInviteUsername()
    {
        var prefix = currentUser.Email?.Split('@')[0].Trim() ?? "atx_user";
        prefix = prefix.Length > 15 ? prefix[..15] : prefix;
        return $"{prefix}_{currentUser.UserId:N}"[..22];
    }
}

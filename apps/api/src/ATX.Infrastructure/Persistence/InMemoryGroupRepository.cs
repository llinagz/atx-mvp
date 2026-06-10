using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;

namespace ATX.Infrastructure.Persistence;

internal sealed class InMemoryGroupRepository : IGroupRepository
{
    private readonly InMemoryAtxStore store;

    public InMemoryGroupRepository(InMemoryAtxStore store)
    {
        this.store = store;
    }

    public Task<Group?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Groups.FirstOrDefault(group => group.Id == id));
        }
    }

    public Task<IReadOnlyCollection<Group>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var groupIds = store.Members.Where(member => member.UserId == userId).Select(member => member.GroupId).ToHashSet();
            return Task.FromResult<IReadOnlyCollection<Group>>(store.Groups.Where(group => groupIds.Contains(group.Id)).ToArray());
        }
    }

    public Task<IReadOnlyCollection<Group>> GetCreatedByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<Group>>(store.Groups.Where(group => group.CreatorId == userId).ToArray());
        }
    }

    public Task AddAsync(Group group, GroupMember creatorMembership, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Groups.Add(group);
            store.Members.Add(creatorMembership);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Group group, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var index = store.Groups.FindIndex(existing => existing.Id == group.Id);
            if (index >= 0)
            {
                store.Groups[index] = group;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid groupId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Groups.RemoveAll(group => group.Id == groupId);
            store.Members.RemoveAll(member => member.GroupId == groupId);
            store.Invites.RemoveAll(invite => invite.GroupId == groupId);

            var eventIds = store.Events.Where(atxEvent => atxEvent.GroupId == groupId).Select(atxEvent => atxEvent.Id).ToHashSet();
            store.Events.RemoveAll(atxEvent => atxEvent.GroupId == groupId);
            store.CheckIns.RemoveAll(checkIn => checkIn.GroupId == groupId || eventIds.Contains(checkIn.EventId));

            var checkInIds = store.CheckIns.Select(checkIn => checkIn.Id).ToHashSet();
            store.Votes.RemoveAll(vote => !checkInIds.Contains(vote.CheckInId));
        }

        return Task.CompletedTask;
    }

    public Task<GroupMember?> GetMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Members.FirstOrDefault(member => member.GroupId == groupId && member.UserId == userId));
        }
    }

    public Task<IReadOnlyCollection<GroupMember>> GetMembersAsync(Guid groupId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<GroupMember>>(store.Members.Where(member => member.GroupId == groupId).ToArray());
        }
    }

    public Task AddMemberAsync(GroupMember member, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            if (store.Members.Any(existing => existing.GroupId == member.GroupId && existing.UserId == member.UserId))
            {
                throw new AtxException(AtxErrorKind.Conflict, "member.exists", "User is already a member of this group.");
            }

            store.Members.Add(member);
        }

        return Task.CompletedTask;
    }

    public Task UpdateMemberAsync(GroupMember member, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var index = store.Members.FindIndex(existing => existing.GroupId == member.GroupId && existing.UserId == member.UserId);
            if (index >= 0)
            {
                store.Members[index] = member;
            }
        }

        return Task.CompletedTask;
    }

    public Task RemoveMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Members.RemoveAll(member => member.GroupId == groupId && member.UserId == userId);
        }

        return Task.CompletedTask;
    }

    public Task TransferCreatorAndRemoveMemberAsync(Guid groupId, Guid currentCreatorUserId, Guid newCreatorUserId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var groupIndex = store.Groups.FindIndex(group => group.Id == groupId);
            if (groupIndex < 0)
            {
                return Task.CompletedTask;
            }

            var nextCreatorIndex = store.Members.FindIndex(member => member.GroupId == groupId && member.UserId == newCreatorUserId);
            if (nextCreatorIndex >= 0)
            {
                store.Members[nextCreatorIndex].Role = ATX.Domain.Enums.MemberRole.Creator;
            }

            store.Members.RemoveAll(member => member.GroupId == groupId && member.UserId == currentCreatorUserId);
            store.Groups[groupIndex].CreatorId = newCreatorUserId;
        }

        return Task.CompletedTask;
    }

    public Task AddInviteAsync(GroupInvite invite, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Invites.Add(invite);
        }

        return Task.CompletedTask;
    }

    public Task<GroupInvite?> GetInviteByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Invites.FirstOrDefault(invite => invite.TokenHash == tokenHash));
        }
    }

    public Task AcceptInviteAsync(string tokenHash, Profile profile, DateTimeOffset acceptedAt, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var invite = store.Invites.FirstOrDefault(candidate => candidate.TokenHash == tokenHash)
                ?? throw new AtxException(AtxErrorKind.NotFound, "invite.not_found", "Invite was not found.");

            if (invite.IsRevoked)
            {
                throw new AtxException(AtxErrorKind.Conflict, "invite.revoked", "Invite is no longer active.");
            }

            if (invite.ConsumedAt is not null)
            {
                throw new AtxException(AtxErrorKind.Conflict, "invite.consumed", "Invite has already been used.");
            }

            if (invite.ExpiresAt is null || invite.ExpiresAt <= acceptedAt)
            {
                throw new AtxException(AtxErrorKind.Conflict, "invite.expired", "Invite has expired.");
            }

            if (store.Profiles.All(existing => existing.Id != profile.Id))
            {
                store.Profiles.Add(profile);
            }

            if (store.Members.All(member => member.GroupId != invite.GroupId || member.UserId != profile.Id))
            {
                store.Members.Add(new GroupMember
                {
                    GroupId = invite.GroupId,
                    UserId = profile.Id,
                    Role = ATX.Domain.Enums.MemberRole.Member,
                    TotalPoints = 0,
                    JoinedAt = acceptedAt
                });
            }

            invite.ConsumedAt = acceptedAt;
            invite.ConsumedBy = profile.Id;
        }

        return Task.CompletedTask;
    }
}

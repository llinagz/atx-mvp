using ATX.Domain.Entities;

namespace ATX.Application.Repositories;

public interface IGroupRepository
{
    Task<Group?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Group>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Group>> GetCreatedByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task AddAsync(Group group, GroupMember creatorMembership, CancellationToken cancellationToken);

    Task UpdateAsync(Group group, CancellationToken cancellationToken);

    Task DeleteAsync(Guid groupId, CancellationToken cancellationToken);

    Task<GroupMember?> GetMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<GroupMember>> GetMembersAsync(Guid groupId, CancellationToken cancellationToken);

    Task AddMemberAsync(GroupMember member, CancellationToken cancellationToken);

    Task UpdateMemberAsync(GroupMember member, CancellationToken cancellationToken);

    Task RemoveMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken);

    Task TransferCreatorAndRemoveMemberAsync(Guid groupId, Guid currentCreatorUserId, Guid newCreatorUserId, CancellationToken cancellationToken);

    Task AddInviteAsync(GroupInvite invite, CancellationToken cancellationToken);

    Task<GroupInvite?> GetInviteByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task AcceptInviteAsync(string tokenHash, Profile profile, DateTimeOffset acceptedAt, CancellationToken cancellationToken);
}

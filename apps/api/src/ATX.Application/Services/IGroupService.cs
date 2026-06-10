using ATX.Application.DTOs;
using ATX.Application.Requests;

namespace ATX.Application.Services;

public interface IGroupService
{
    Task<IReadOnlyCollection<GroupDto>> GetMyGroupsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<GroupDto>> GetCreatedGroupsAsync(CancellationToken cancellationToken);

    Task<GroupDetailDto> GetGroupAsync(Guid groupId, CancellationToken cancellationToken);

    Task<GroupDto> CreateGroupAsync(CreateGroupRequest request, CancellationToken cancellationToken);

    Task<GroupDto> UpdateGroupAsync(Guid groupId, UpdateGroupRequest request, CancellationToken cancellationToken);

    Task DeleteGroupAsync(Guid groupId, CancellationToken cancellationToken);

    Task<GroupInviteDto> CreateInviteAsync(Guid groupId, CancellationToken cancellationToken);

    Task<GroupDto> JoinByInviteAsync(string token, CancellationToken cancellationToken);

    Task<GroupMemberDto> AdjustMemberPointsAsync(Guid groupId, Guid userId, AdjustMemberPointsRequest request, CancellationToken cancellationToken);

    Task<GroupMemberDto> UpdateMemberRoleAsync(Guid groupId, Guid userId, UpdateMemberRoleRequest request, CancellationToken cancellationToken);

    Task LeaveGroupAsync(Guid groupId, LeaveGroupRequest request, CancellationToken cancellationToken);
}

using ATX.Application.Abstractions;
using ATX.Application.DTOs;
using ATX.Application.Repositories;
using ATX.Application.Services;
using ATX.Domain.Common;

namespace ATX.Services;

internal sealed class PublicInviteService : IPublicInviteService
{
    private readonly IClock clock;
    private readonly IGroupRepository groups;
    private readonly IProfileRepository profiles;

    public PublicInviteService(IClock clock, IGroupRepository groups, IProfileRepository profiles)
    {
        this.clock = clock;
        this.groups = groups;
        this.profiles = profiles;
    }

    public async Task<GroupInvitePreviewDto> GetPreviewAsync(string token, CancellationToken cancellationToken)
    {
        var invite = await groups.GetInviteByTokenHashAsync(InviteToken.Hash(token), cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "invite.not_found", "Invite was not found.");
        var group = await groups.GetByIdAsync(invite.GroupId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "group.not_found", "Group was not found.");
        var inviter = await profiles.GetByIdAsync(invite.CreatedBy, cancellationToken);

        var status = invite.IsRevoked
            ? "Revoked"
            : invite.ConsumedAt is not null
                ? "Consumed"
                : invite.ExpiresAt <= clock.UtcNow
                    ? "Expired"
                    : "Active";

        return new GroupInvitePreviewDto(
            group.Id,
            group.Name,
            group.ImageUrl,
            inviter?.Username ?? "Un miembro de ATX",
            invite.ExpiresAt ?? invite.CreatedAt,
            status);
    }
}

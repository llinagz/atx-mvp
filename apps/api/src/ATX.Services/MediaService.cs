using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Application.Services;
using ATX.Domain.Common;

namespace ATX.Services;

internal sealed class MediaService : IMediaService
{
    private readonly ICurrentUserContext currentUser;
    private readonly IProfileRepository profiles;
    private readonly IGroupRepository groups;
    private readonly IEventRepository events;
    private readonly ICheckInRepository checkIns;
    private readonly IMediaSigner signer;

    public MediaService(ICurrentUserContext currentUser, IProfileRepository profiles, IGroupRepository groups, IEventRepository events, ICheckInRepository checkIns, IMediaSigner signer)
    {
        this.currentUser = currentUser; this.profiles = profiles; this.groups = groups; this.events = events; this.checkIns = checkIns; this.signer = signer;
    }

    public async Task<string> ResolveAsync(string reference, CancellationToken cancellationToken)
    {
        var (bucket, path) = Parse(reference);
        var canRead = bucket switch
        {
            "avatars" => await IsProfileAvatarAsync(reference, cancellationToken),
            "crew-images" => (await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken)).Any(group => group.ImageUrl == reference),
            "event-images" => await ContainsEventImageAsync(reference, cancellationToken),
            "check-in-images" => (await checkIns.GetByGroupIdsAsync((await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken)).Select(group => group.Id).ToArray(), cancellationToken)).Any(checkIn => checkIn.ImageUrl == reference),
            _ => false
        };
        if (!canRead) throw new AtxException(AtxErrorKind.Forbidden, "media.not_available", "Media is not available.");
        return await signer.CreateSignedUrlAsync(bucket, path, cancellationToken);
    }

    private async Task<bool> IsProfileAvatarAsync(string reference, CancellationToken cancellationToken)
    {
        var (_, path) = Parse(reference);
        var firstSegment = path.Split('/', 2)[0];
        return Guid.TryParse(firstSegment, out var userId) && (await profiles.GetByIdAsync(userId, cancellationToken))?.AvatarUrl == reference;
    }

    private async Task<bool> ContainsEventImageAsync(string reference, CancellationToken cancellationToken)
    {
        var groupIds = (await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken)).Select(group => group.Id).ToArray();
        return (await events.GetByGroupIdsAsync(groupIds, cancellationToken)).Any(atxEvent => atxEvent.ImageUrl == reference);
    }

    private static (string Bucket, string Path) Parse(string reference)
    {
        const string prefix = "storage://";
        if (!reference.StartsWith(prefix, StringComparison.Ordinal)) throw new AtxException(AtxErrorKind.Validation, "media.reference_invalid", "Media reference is invalid.");
        var value = reference[prefix.Length..];
        var separator = value.IndexOf('/');
        if (separator <= 0 || separator == value.Length - 1) throw new AtxException(AtxErrorKind.Validation, "media.reference_invalid", "Media reference is invalid.");
        return (value[..separator], value[(separator + 1)..]);
    }
}

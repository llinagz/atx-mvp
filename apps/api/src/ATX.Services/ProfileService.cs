using ATX.Application.Abstractions;
using ATX.Application.DTOs;
using ATX.Application.Repositories;
using ATX.Application.Requests;
using ATX.Application.Services;
using ATX.Domain.Entities;

namespace ATX.Services;

internal sealed class ProfileService : IProfileService
{
    private readonly ICurrentUserContext currentUser;
    private readonly IClock clock;
    private readonly IProfileRepository profiles;
    private readonly IGroupRepository groups;
    private readonly IMediaSigner? mediaSigner;

    public ProfileService(
        ICurrentUserContext currentUser,
        IClock clock,
        IProfileRepository profiles,
        IGroupRepository groups,
        IMediaSigner? mediaSigner = null)
    {
        this.currentUser = currentUser;
        this.clock = clock;
        this.profiles = profiles;
        this.groups = groups;
        this.mediaSigner = mediaSigner;
    }

    public async Task<ProfileDto> GetMeAsync(CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(currentUser.UserId, cancellationToken)
            ?? await CreateDefaultProfileAsync(cancellationToken);

        return await ToProfileDtoAsync(profile, cancellationToken);
    }

    public async Task<ProfileDto> UpsertMeAsync(UpsertProfileRequest request, CancellationToken cancellationToken)
    {
        var previous = await profiles.GetByIdAsync(currentUser.UserId, cancellationToken);
        var username = NormalizeUsername(request.Username);
        var profile = new Profile
        {
            Id = currentUser.UserId,
            Username = username,
            FullName = request.FullName,
            AvatarUrl = request.AvatarUrl,
            City = NormalizeOptionalText(request.City, "city", 80),
            UpdatedAt = clock.UtcNow
        };

        await profiles.UpsertAsync(profile, cancellationToken);
        await StoredMedia.DeleteReplacedAsync(mediaSigner, previous?.AvatarUrl, profile.AvatarUrl, cancellationToken);
        return await ToProfileDtoAsync(profile, cancellationToken);
    }

    private async Task<Profile> CreateDefaultProfileAsync(CancellationToken cancellationToken)
    {
        var fallbackUsername = currentUser.Email?.Split('@')[0] ?? "marcos_atx";
        var profile = new Profile
        {
            Id = currentUser.UserId,
            Username = NormalizeUsername(fallbackUsername),
            FullName = currentUser.Email,
            UpdatedAt = clock.UtcNow
        };

        await profiles.UpsertAsync(profile, cancellationToken);
        return profile;
    }

    private async Task<ProfileDto> ToProfileDtoAsync(Profile profile, CancellationToken cancellationToken)
    {
        var memberships = await groups.GetByUserIdAsync(profile.Id, cancellationToken);
        var totalPoints = 0;

        foreach (var group in memberships)
        {
            var member = await groups.GetMemberAsync(group.Id, profile.Id, cancellationToken);
            totalPoints += member?.TotalPoints ?? 0;
        }

        return new ProfileDto(profile.Id, profile.Username, profile.FullName, profile.AvatarUrl, profile.City, totalPoints);
    }

    private static string NormalizeUsername(string value)
    {
        var normalized = NormalizeWhitespace(value);

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ATX.Domain.Common.AtxException(ATX.Domain.Common.AtxErrorKind.Validation, "validation.required", "username is required.");
        }

        if (normalized.Length < 3)
        {
            throw new ATX.Domain.Common.AtxException(ATX.Domain.Common.AtxErrorKind.Validation, "profile.username_short", "Username must have at least 3 characters.");
        }

        if (normalized.Length > 24)
        {
            throw new ATX.Domain.Common.AtxException(ATX.Domain.Common.AtxErrorKind.Validation, "profile.username_long", "Username can have at most 24 characters.");
        }

        return normalized;
    }

    private static string? NormalizeOptionalText(string? value, string field, int maxLength)
    {
        var normalized = NormalizeWhitespace(value);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        if (normalized.Length > maxLength)
        {
            throw new ATX.Domain.Common.AtxException(ATX.Domain.Common.AtxErrorKind.Validation, $"profile.{field}_long", $"{field} can have at most {maxLength} characters.");
        }

        return normalized;
    }

    private static string NormalizeWhitespace(string? value)
    {
        return string.Join(' ', (value ?? string.Empty).Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}

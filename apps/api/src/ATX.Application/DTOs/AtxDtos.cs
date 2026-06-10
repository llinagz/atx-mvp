using ATX.Domain.Enums;

namespace ATX.Application.DTOs;

public sealed record ProfileDto(Guid Id, string Username, string? FullName, string? AvatarUrl, string? City, int TotalPoints);

public sealed record GroupDto(
    Guid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    Guid CreatorId,
    MemberRole Role,
    int TotalPoints,
    int MemberCount,
    int ActiveEventCount,
    DateTimeOffset CreatedAt);

public sealed record GroupDetailDto(
    GroupDto Group,
    IReadOnlyCollection<GroupMemberDto> Members,
    IReadOnlyCollection<EventDto> ActiveEvents);

public sealed record GroupMemberDto(Guid UserId, string Username, string? AvatarUrl, MemberRole Role, int TotalPoints);

public sealed record GroupInviteDto(Guid Id, Guid GroupId, string JoinUrl, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt);

public sealed record GroupInvitePreviewDto(
    Guid GroupId,
    string GroupName,
    string? GroupImageUrl,
    string InvitedBy,
    DateTimeOffset ExpiresAt,
    string Status);

public sealed record EventDto(
    Guid Id,
    Guid GroupId,
    string GroupName,
    string Name,
    string? Description,
    string? ImageUrl,
    int PointsReward,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record CheckInDto(
    Guid Id,
    Guid UserId,
    string Username,
    Guid EventId,
    string EventName,
    Guid GroupId,
    string GroupName,
    string ImageUrl,
    CheckInStatus Status,
    DateTimeOffset CreatedAt,
    int PositiveVotes,
    int NegativeVotes,
    bool? CurrentUserVote);

public sealed record AvailableCheckInEventDto(Guid EventId, Guid GroupId, string GroupName, string EventName, string? Description, string? ImageUrl, int PointsReward);

public sealed record ValidationDto(Guid Id, Guid CheckInId, Guid ValidatorId, bool IsPositive, DateTimeOffset CreatedAt);

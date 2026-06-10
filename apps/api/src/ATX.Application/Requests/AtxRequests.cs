using ATX.Domain.Enums;

namespace ATX.Application.Requests;

public sealed record UpsertProfileRequest(string Username, string? FullName, string? AvatarUrl, string? City);

public sealed record CreateGroupRequest(string Name, string? Description, string? ImageUrl);

public sealed record UpdateGroupRequest(string Name, string? Description, string? ImageUrl);

public sealed record CreateEventRequest(
    string Name,
    string? Description,
    string? ImageUrl,
    int PointsReward,
    DateOnly StartDate,
    DateOnly EndDate,
    short CheckInCloseDayOffset,
    TimeOnly CheckInCloseTime);

public sealed record UpdateEventRequest(
    string Name,
    string? Description,
    string? ImageUrl,
    int PointsReward,
    bool IsActive,
    DateOnly StartDate,
    DateOnly EndDate,
    short CheckInCloseDayOffset,
    TimeOnly CheckInCloseTime);

public sealed record CreateCheckInRequest(string ImageUrl);

public sealed record CastValidationRequest(bool IsPositive);

public sealed record AdjustMemberPointsRequest(int TotalPoints);

public sealed record UpdateMemberRoleRequest(MemberRole Role);

public sealed record LeaveGroupRequest(Guid? TransferCreatorToUserId);

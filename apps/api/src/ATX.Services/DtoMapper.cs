using ATX.Application.DTOs;
using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Services;

internal static class DtoMapper
{
    public static GroupMemberDto ToDto(GroupMember member, Profile? profile)
    {
        return new GroupMemberDto(
            member.UserId,
            profile?.Username ?? "atx_user",
            profile?.AvatarUrl,
            member.Role,
            member.TotalPoints);
    }

    public static EventDto ToDto(AtxEvent atxEvent, Group group)
    {
        return new EventDto(
            atxEvent.Id,
            atxEvent.GroupId,
            group.Name,
            atxEvent.Name,
            atxEvent.Description,
            atxEvent.ImageUrl,
            atxEvent.PointsReward,
            atxEvent.IsActive,
            atxEvent.CreatedAt);
    }

    public static CheckInDto ToDto(
        CheckIn checkIn,
        Profile? profile,
        AtxEvent atxEvent,
        Group group,
        IReadOnlyCollection<ValidationVote> votes,
        bool? currentUserVote)
    {
        return new CheckInDto(
            checkIn.Id,
            checkIn.UserId,
            profile?.Username ?? "atx_user",
            checkIn.EventId,
            atxEvent.Name,
            checkIn.GroupId,
            group.Name,
            checkIn.ImageUrl,
            checkIn.Status,
            checkIn.CreatedAt,
            votes.Count(vote => vote.IsPositive),
            votes.Count(vote => !vote.IsPositive),
            currentUserVote);
    }

    public static bool IsAdmin(GroupMember member)
    {
        return member.Role is MemberRole.Creator or MemberRole.Administrator;
    }
}

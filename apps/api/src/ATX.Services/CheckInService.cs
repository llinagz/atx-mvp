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

internal sealed class CheckInService : ICheckInService
{
    private readonly ICurrentUserContext currentUser;
    private readonly IClock clock;
    private readonly IProfileRepository profiles;
    private readonly IGroupRepository groups;
    private readonly IEventRepository events;
    private readonly ICheckInRepository checkIns;
    private readonly IMediaSigner? mediaSigner;

    public CheckInService(
        ICurrentUserContext currentUser,
        IClock clock,
        IProfileRepository profiles,
        IGroupRepository groups,
        IEventRepository events,
        ICheckInRepository checkIns,
        IMediaSigner? mediaSigner = null)
    {
        this.currentUser = currentUser;
        this.clock = clock;
        this.profiles = profiles;
        this.groups = groups;
        this.events = events;
        this.checkIns = checkIns;
        this.mediaSigner = mediaSigner;
    }

    public async Task<IReadOnlyCollection<AvailableCheckInEventDto>> GetAvailableEventsAsync(CancellationToken cancellationToken)
    {
        var userGroups = await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken);
        var groupEvents = await events.GetByGroupIdsAsync(userGroups.Select(group => group.Id).ToArray(), cancellationToken);
        var availableEvents = groupEvents.Where(atxEvent => EventSchedulePolicy.AllowsCheckIn(atxEvent, clock.UtcNow));

        return availableEvents
            .OrderBy(atxEvent => userGroups.First(group => group.Id == atxEvent.GroupId).Name)
            .ThenBy(atxEvent => atxEvent.Name)
            .Select(atxEvent =>
            {
                var group = userGroups.First(group => group.Id == atxEvent.GroupId);
                return new AvailableCheckInEventDto(
                    atxEvent.Id,
                    group.Id,
                    group.Name,
                    atxEvent.Name,
                    atxEvent.Description,
                    atxEvent.ImageUrl,
                    atxEvent.PointsReward,
                    atxEvent.StartDate,
                    atxEvent.EndDate,
                    atxEvent.CheckInCloseDayOffset,
                    atxEvent.CheckInCloseTime);
            })
            .ToArray();
    }

    public async Task<CheckInDto> CreateCheckInAsync(Guid eventId, CreateCheckInRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            throw new AtxException(AtxErrorKind.Validation, "checkin.image_required", "A check-in image is required.");
        }

        var atxEvent = await events.GetByIdAsync(eventId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "event.not_found", "Event was not found.");

        var status = EventSchedulePolicy.GetStatus(atxEvent, clock.UtcNow);
        if (status == EventStatus.Paused)
        {
            throw new AtxException(AtxErrorKind.Conflict, "event.inactive", "This event is not active.");
        }

        if (status != EventStatus.Ongoing)
        {
            throw new AtxException(AtxErrorKind.Conflict, "event.checkin_closed", "Check-ins are not available outside this event's date window.");
        }

        _ = await groups.GetMemberAsync(atxEvent.GroupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");

        var checkIn = new CheckIn
        {
            Id = Guid.NewGuid(),
            UserId = currentUser.UserId,
            EventId = atxEvent.Id,
            GroupId = atxEvent.GroupId,
            ImageUrl = request.ImageUrl.Trim(),
            Status = CheckInStatus.Pending,
            CreatedAt = clock.UtcNow
        };

        await checkIns.AddAsync(checkIn, cancellationToken);
        return await MapCheckInAsync(checkIn, cancellationToken);
    }

    public async Task<IReadOnlyCollection<CheckInDto>> GetFeedAsync(CancellationToken cancellationToken)
    {
        var userGroups = await groups.GetByUserIdAsync(currentUser.UserId, cancellationToken);
        var feed = await checkIns.GetByGroupIdsAsync(userGroups.Select(group => group.Id).ToArray(), cancellationToken);

        return (await Task.WhenAll(feed
                .OrderByDescending(checkIn => checkIn.CreatedAt)
                .Select(checkIn => MapCheckInAsync(checkIn, cancellationToken))))
            .ToArray();
    }

    public async Task<CheckInDto> CastValidationAsync(Guid checkInId, CastValidationRequest request, CancellationToken cancellationToken)
    {
        if (!request.IsPositive)
        {
            throw new AtxException(AtxErrorKind.Validation, "checkin.negative_vote_disabled", "Negative validation votes are no longer allowed.");
        }

        var checkIn = await checkIns.GetByIdAsync(checkInId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "checkin.not_found", "Check-in was not found.");

        if (checkIn.UserId == currentUser.UserId)
        {
            throw new AtxException(AtxErrorKind.Forbidden, "checkin.self_vote", "You cannot validate your own check-in.");
        }

        if (checkIn.Status != CheckInStatus.Pending)
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.resolved", "This check-in is already resolved.");
        }

        var member = await groups.GetMemberAsync(checkIn.GroupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");

        EnsureCanValidateCheckIns(member.Role);

        var existingVotes = await checkIns.GetVotesAsync(checkInId, cancellationToken);
        if (existingVotes.Any(vote => vote.ValidatorId == currentUser.UserId))
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.duplicate_vote", "You have already voted on this check-in.");
        }

        await checkIns.AddVoteAsync(new ValidationVote
        {
            Id = Guid.NewGuid(),
            CheckInId = checkInId,
            ValidatorId = currentUser.UserId,
            IsPositive = request.IsPositive,
            CreatedAt = clock.UtcNow
        }, cancellationToken);

        var allVotes = await checkIns.GetVotesAsync(checkInId, cancellationToken);
        var nextStatus = CheckInResolutionPolicy.Resolve(checkIn, allVotes, clock.UtcNow);
        if (nextStatus != checkIn.Status)
        {
            checkIn.Status = nextStatus;
            checkIn.ResolvedAt = nextStatus == CheckInStatus.Pending ? null : clock.UtcNow;
            await AwardPointsIfApprovedAsync(checkIn, cancellationToken);
            await checkIns.UpdateAsync(checkIn, cancellationToken);
        }

        return await MapCheckInAsync(checkIn, cancellationToken);
    }

    public async Task<CheckInDto> WithdrawValidationAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        var checkIn = await checkIns.GetByIdAsync(checkInId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "checkin.not_found", "Check-in was not found.");

        if (checkIn.Status != CheckInStatus.Pending)
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.resolved", "This check-in is already resolved.");
        }

        var member = await groups.GetMemberAsync(checkIn.GroupId, currentUser.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.Forbidden, "group.not_member", "User is not a member of this group.");

        EnsureCanValidateCheckIns(member.Role);

        var existingVote = await checkIns.GetVoteAsync(checkInId, currentUser.UserId, cancellationToken);
        if (existingVote is null)
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.vote_not_found", "You have not voted on this check-in.");
        }

        await checkIns.RemoveVoteAsync(checkInId, currentUser.UserId, cancellationToken);
        return await MapCheckInAsync(checkIn, cancellationToken);
    }

    public async Task DeleteCheckInAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        var checkIn = await checkIns.GetByIdAsync(checkInId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "checkin.not_found", "Check-in was not found.");

        if (checkIn.UserId != currentUser.UserId)
        {
            throw new AtxException(AtxErrorKind.Forbidden, "checkin.not_owner", "You can only delete your own check-in.");
        }

        if (checkIn.Status != CheckInStatus.Pending)
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.delete_only_pending", "Only pending check-ins can be deleted.");
        }

        await checkIns.DeleteAsync(checkInId, cancellationToken);
        await StoredMedia.DeleteReplacedAsync(mediaSigner, checkIn.ImageUrl, null, cancellationToken);
    }

    public async Task<int> ExpirePendingAsync(CancellationToken cancellationToken)
    {
        var pending = await checkIns.GetByStatusAsync(CheckInStatus.Pending, cancellationToken);
        var expired = 0;

        foreach (var checkIn in pending)
        {
            var nextStatus = CheckInResolutionPolicy.Resolve(checkIn, await checkIns.GetVotesAsync(checkIn.Id, cancellationToken), clock.UtcNow);
            if (nextStatus == CheckInStatus.Expired)
            {
                checkIn.Status = CheckInStatus.Expired;
                checkIn.ResolvedAt = clock.UtcNow;
                await checkIns.UpdateAsync(checkIn, cancellationToken);
                expired++;
            }
        }

        return expired;
    }

    private async Task AwardPointsIfApprovedAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        if (checkIn.Status != CheckInStatus.Approved || checkIn.PointsAwarded)
        {
            return;
        }

        var atxEvent = await events.GetByIdAsync(checkIn.EventId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "event.not_found", "Event was not found.");
        var member = await groups.GetMemberAsync(checkIn.GroupId, checkIn.UserId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "member.not_found", "Member was not found.");

        member.TotalPoints += atxEvent.PointsReward;
        checkIn.PointsAwarded = true;
        await groups.UpdateMemberAsync(member, cancellationToken);
    }

    private async Task<CheckInDto> MapCheckInAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(checkIn.UserId, cancellationToken);
        var atxEvent = await events.GetByIdAsync(checkIn.EventId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "event.not_found", "Event was not found.");
        var group = await groups.GetByIdAsync(checkIn.GroupId, cancellationToken)
            ?? throw new AtxException(AtxErrorKind.NotFound, "group.not_found", "Group was not found.");
        var votes = await checkIns.GetVotesAsync(checkIn.Id, cancellationToken);
        var currentUserVote = votes.FirstOrDefault(vote => vote.ValidatorId == currentUser.UserId)?.IsPositive;

        return DtoMapper.ToDto(checkIn, profile, atxEvent, group, votes, currentUserVote);
    }

    private static void EnsureCanValidateCheckIns(MemberRole role)
    {
        if (role is MemberRole.Creator or MemberRole.Administrator)
        {
            return;
        }

        throw new AtxException(
            AtxErrorKind.Forbidden,
            "checkin.validation_requires_group_admin",
            "Only group creators or administrators can validate check-ins.");
    }
}

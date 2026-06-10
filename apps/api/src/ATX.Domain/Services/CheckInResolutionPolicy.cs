using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Domain.Services;

public static class CheckInResolutionPolicy
{
    private static readonly TimeSpan ExpirationWindow = TimeSpan.FromHours(24);

    public static CheckInStatus Resolve(CheckIn checkIn, IReadOnlyCollection<ValidationVote> votes, DateTimeOffset now)
    {
        if (checkIn.Status is CheckInStatus.Approved or CheckInStatus.Rejected or CheckInStatus.Expired)
        {
            return checkIn.Status;
        }

        if (now - checkIn.CreatedAt >= ExpirationWindow)
        {
            return CheckInStatus.Expired;
        }

        var positives = votes.Count(vote => vote.IsPositive);
        if (positives < 2)
        {
            return CheckInStatus.Pending;
        }

        if (positives >= 2)
        {
            return CheckInStatus.Approved;
        }

        return CheckInStatus.Pending;
    }
}

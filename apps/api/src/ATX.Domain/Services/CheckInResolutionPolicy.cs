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
        var negatives = votes.Count(vote => !vote.IsPositive);
        var total = positives + negatives;

        if (total < 2)
        {
            return CheckInStatus.Pending;
        }

        var positiveRatio = positives / (double)total;
        var negativeRatio = negatives / (double)total;

        if (positives > negatives && positives >= 2 && positiveRatio >= 0.5d)
        {
            return CheckInStatus.Approved;
        }

        if (negatives > positives && negatives >= 2 && negativeRatio >= 0.5d)
        {
            return CheckInStatus.Rejected;
        }

        return CheckInStatus.Pending;
    }
}

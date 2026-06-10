using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Infrastructure.Persistence;

internal sealed class InMemoryCheckInRepository : ICheckInRepository
{
    private readonly InMemoryAtxStore store;

    public InMemoryCheckInRepository(InMemoryAtxStore store)
    {
        this.store = store;
    }

    public Task<CheckIn?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.CheckIns.FirstOrDefault(checkIn => checkIn.Id == id));
        }
    }

    public Task<IReadOnlyCollection<CheckIn>> GetByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<CheckIn>>(store.CheckIns.Where(checkIn => groupIds.Contains(checkIn.GroupId)).ToArray());
        }
    }

    public Task<IReadOnlyCollection<CheckIn>> GetByStatusAsync(CheckInStatus status, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<CheckIn>>(store.CheckIns.Where(checkIn => checkIn.Status == status).ToArray());
        }
    }

    public Task AddAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.CheckIns.Add(checkIn);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var index = store.CheckIns.FindIndex(existing => existing.Id == checkIn.Id);
            if (index >= 0)
            {
                store.CheckIns[index] = checkIn;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.CheckIns.RemoveAll(checkIn => checkIn.Id == checkInId);
            store.Votes.RemoveAll(vote => vote.CheckInId == checkInId);
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<ValidationVote>> GetVotesAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<ValidationVote>>(store.Votes.Where(vote => vote.CheckInId == checkInId).ToArray());
        }
    }

    public Task<ValidationVote?> GetVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Votes.FirstOrDefault(vote => vote.CheckInId == checkInId && vote.ValidatorId == validatorId));
        }
    }

    public Task AddVoteAsync(ValidationVote vote, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            if (store.Votes.Any(existing => existing.CheckInId == vote.CheckInId && existing.ValidatorId == vote.ValidatorId))
            {
                throw new AtxException(AtxErrorKind.Conflict, "checkin.duplicate_vote", "You have already voted on this check-in.");
            }

            store.Votes.Add(vote);
        }

        return Task.CompletedTask;
    }

    public Task RemoveVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Votes.RemoveAll(vote => vote.CheckInId == checkInId && vote.ValidatorId == validatorId);
        }

        return Task.CompletedTask;
    }
}

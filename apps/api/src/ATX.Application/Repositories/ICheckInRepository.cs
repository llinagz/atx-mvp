using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Application.Repositories;

public interface ICheckInRepository
{
    Task<CheckIn?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<CheckIn>> GetByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<CheckIn>> GetByStatusAsync(CheckInStatus status, CancellationToken cancellationToken);

    Task AddAsync(CheckIn checkIn, CancellationToken cancellationToken);

    Task UpdateAsync(CheckIn checkIn, CancellationToken cancellationToken);

    Task DeleteAsync(Guid checkInId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ValidationVote>> GetVotesAsync(Guid checkInId, CancellationToken cancellationToken);

    Task<ValidationVote?> GetVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken);

    Task AddVoteAsync(ValidationVote vote, CancellationToken cancellationToken);

    Task RemoveVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken);
}

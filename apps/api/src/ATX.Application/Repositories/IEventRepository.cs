using ATX.Domain.Entities;

namespace ATX.Application.Repositories;

public interface IEventRepository
{
    Task<AtxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AtxEvent>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AtxEvent>> GetActiveByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken);

    Task AddAsync(AtxEvent atxEvent, CancellationToken cancellationToken);

    Task UpdateAsync(AtxEvent atxEvent, CancellationToken cancellationToken);

    Task DeleteAsync(Guid eventId, CancellationToken cancellationToken);
}

using ATX.Application.Repositories;
using ATX.Domain.Entities;

namespace ATX.Infrastructure.Persistence;

internal sealed class InMemoryEventRepository : IEventRepository
{
    private readonly InMemoryAtxStore store;

    public InMemoryEventRepository(InMemoryAtxStore store)
    {
        this.store = store;
    }

    public Task<AtxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Events.FirstOrDefault(atxEvent => atxEvent.Id == id));
        }
    }

    public Task<IReadOnlyCollection<AtxEvent>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<AtxEvent>>(store.Events.Where(atxEvent => atxEvent.GroupId == groupId).ToArray());
        }
    }

    public Task<IReadOnlyCollection<AtxEvent>> GetActiveByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<AtxEvent>>(store.Events.Where(atxEvent => atxEvent.IsActive && groupIds.Contains(atxEvent.GroupId)).ToArray());
        }
    }

    public Task AddAsync(AtxEvent atxEvent, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Events.Add(atxEvent);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(AtxEvent atxEvent, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            var index = store.Events.FindIndex(existing => existing.Id == atxEvent.Id);
            if (index >= 0)
            {
                store.Events[index] = atxEvent;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid eventId, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            store.Events.RemoveAll(atxEvent => atxEvent.Id == eventId);
        }

        return Task.CompletedTask;
    }
}

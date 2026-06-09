using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;

namespace ATX.Infrastructure.Persistence;

internal sealed class InMemoryProfileRepository : IProfileRepository
{
    private readonly InMemoryAtxStore store;

    public InMemoryProfileRepository(InMemoryAtxStore store)
    {
        this.store = store;
    }

    public Task<Profile?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult(store.Profiles.FirstOrDefault(profile => profile.Id == id));
        }
    }

    public Task<IReadOnlyCollection<Profile>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            return Task.FromResult<IReadOnlyCollection<Profile>>(store.Profiles.Where(profile => ids.Contains(profile.Id)).ToArray());
        }
    }

    public Task UpsertAsync(Profile profile, CancellationToken cancellationToken)
    {
        lock (store.Sync)
        {
            if (store.Profiles.Any(existing =>
                    existing.Id != profile.Id &&
                    existing.Username.Equals(profile.Username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new AtxException(AtxErrorKind.Conflict, "profile.username_taken", "This username is already in use.");
            }

            var index = store.Profiles.FindIndex(existing => existing.Id == profile.Id);
            if (index >= 0)
            {
                store.Profiles[index] = profile;
            }
            else
            {
                store.Profiles.Add(profile);
            }
        }

        return Task.CompletedTask;
    }
}

using ATX.Domain.Entities;

namespace ATX.Application.Repositories;

public interface IProfileRepository
{
    Task<Profile?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Profile>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task UpsertAsync(Profile profile, CancellationToken cancellationToken);
}

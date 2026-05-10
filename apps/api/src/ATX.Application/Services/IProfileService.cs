using ATX.Application.DTOs;
using ATX.Application.Requests;

namespace ATX.Application.Services;

public interface IProfileService
{
    Task<ProfileDto> GetMeAsync(CancellationToken cancellationToken);

    Task<ProfileDto> UpsertMeAsync(UpsertProfileRequest request, CancellationToken cancellationToken);
}

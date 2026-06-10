using ATX.Application.DTOs;
using ATX.Application.Requests;

namespace ATX.Application.Services;

public interface ICheckInService
{
    Task<IReadOnlyCollection<AvailableCheckInEventDto>> GetAvailableEventsAsync(CancellationToken cancellationToken);

    Task<CheckInDto> CreateCheckInAsync(Guid eventId, CreateCheckInRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<CheckInDto>> GetFeedAsync(CancellationToken cancellationToken);

    Task<CheckInDto> CastValidationAsync(Guid checkInId, CastValidationRequest request, CancellationToken cancellationToken);

    Task<CheckInDto> WithdrawValidationAsync(Guid checkInId, CancellationToken cancellationToken);

    Task DeleteCheckInAsync(Guid checkInId, CancellationToken cancellationToken);

    Task<int> ExpirePendingAsync(CancellationToken cancellationToken);
}

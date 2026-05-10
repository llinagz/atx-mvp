using ATX.Application.DTOs;
using ATX.Application.Requests;

namespace ATX.Application.Services;

public interface IEventService
{
    Task<EventDto> GetEventAsync(Guid eventId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<EventDto>> GetGroupEventsAsync(Guid groupId, CancellationToken cancellationToken);

    Task<EventDto> CreateEventAsync(Guid groupId, CreateEventRequest request, CancellationToken cancellationToken);

    Task<EventDto> UpdateEventAsync(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken);

    Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken);
}

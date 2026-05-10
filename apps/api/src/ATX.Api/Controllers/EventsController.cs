using ATX.Application.DTOs;
using ATX.Application.Requests;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController : ControllerBase
{
    private readonly IEventService events;
    private readonly ICheckInService checkIns;

    public EventsController(IEventService events, ICheckInService checkIns)
    {
        this.events = events;
        this.checkIns = checkIns;
    }

    [HttpGet("{eventId:guid}")]
    public Task<EventDto> GetEvent(Guid eventId, CancellationToken cancellationToken)
    {
        return events.GetEventAsync(eventId, cancellationToken);
    }

    [HttpPatch("{eventId:guid}")]
    public Task<EventDto> UpdateEvent(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken)
    {
        return events.UpdateEventAsync(eventId, request, cancellationToken);
    }

    [HttpDelete("{eventId:guid}")]
    public Task DeleteEvent(Guid eventId, CancellationToken cancellationToken)
    {
        return events.DeleteEventAsync(eventId, cancellationToken);
    }

    [HttpPost("{eventId:guid}/checkins")]
    public Task<CheckInDto> CreateCheckIn(Guid eventId, CreateCheckInRequest request, CancellationToken cancellationToken)
    {
        return checkIns.CreateCheckInAsync(eventId, request, cancellationToken);
    }
}

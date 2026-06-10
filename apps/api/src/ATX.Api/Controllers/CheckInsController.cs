using ATX.Application.DTOs;
using ATX.Application.Requests;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/checkins")]
public sealed class CheckInsController : ControllerBase
{
    private readonly ICheckInService checkIns;

    public CheckInsController(ICheckInService checkIns)
    {
        this.checkIns = checkIns;
    }

    [HttpGet("available")]
    public Task<IReadOnlyCollection<AvailableCheckInEventDto>> GetAvailable(CancellationToken cancellationToken)
    {
        return checkIns.GetAvailableEventsAsync(cancellationToken);
    }

    [HttpPost("{checkInId:guid}/validations")]
    public Task<CheckInDto> Validate(Guid checkInId, CastValidationRequest request, CancellationToken cancellationToken)
    {
        return checkIns.CastValidationAsync(checkInId, request, cancellationToken);
    }

    [HttpDelete("{checkInId:guid}/validations/me")]
    public Task<CheckInDto> WithdrawValidation(Guid checkInId, CancellationToken cancellationToken)
    {
        return checkIns.WithdrawValidationAsync(checkInId, cancellationToken);
    }

    [HttpDelete("{checkInId:guid}")]
    public Task Delete(Guid checkInId, CancellationToken cancellationToken)
    {
        return checkIns.DeleteCheckInAsync(checkInId, cancellationToken);
    }

    [HttpPost("expire")]
    public async Task<object> ExpirePending(CancellationToken cancellationToken)
    {
        var expired = await checkIns.ExpirePendingAsync(cancellationToken);
        return new { expired };
    }
}

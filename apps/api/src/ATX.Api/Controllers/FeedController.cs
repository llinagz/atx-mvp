using ATX.Application.DTOs;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/feed")]
public sealed class FeedController : ControllerBase
{
    private readonly ICheckInService checkIns;

    public FeedController(ICheckInService checkIns)
    {
        this.checkIns = checkIns;
    }

    [HttpGet("checkins")]
    public Task<IReadOnlyCollection<CheckInDto>> GetCheckIns(CancellationToken cancellationToken)
    {
        return checkIns.GetFeedAsync(cancellationToken);
    }
}

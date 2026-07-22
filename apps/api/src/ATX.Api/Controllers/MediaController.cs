using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/media")]
public sealed class MediaController(IMediaService media) : ControllerBase
{
    [HttpPost("sign")]
    public async Task<object> Sign([FromBody] MediaSignRequest request, CancellationToken cancellationToken)
    {
        return new { signedUrl = await media.ResolveAsync(request.Reference, cancellationToken) };
    }
}

public sealed record MediaSignRequest(string Reference);

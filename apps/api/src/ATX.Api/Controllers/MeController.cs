using ATX.Application.DTOs;
using ATX.Application.Requests;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/me")]
public sealed class MeController : ControllerBase
{
    private readonly IProfileService profiles;

    public MeController(IProfileService profiles)
    {
        this.profiles = profiles;
    }

    [HttpGet]
    public Task<ProfileDto> GetMe(CancellationToken cancellationToken)
    {
        return profiles.GetMeAsync(cancellationToken);
    }

    [HttpPost("profile")]
    public Task<ProfileDto> UpsertProfile(UpsertProfileRequest request, CancellationToken cancellationToken)
    {
        return profiles.UpsertMeAsync(request, cancellationToken);
    }
}

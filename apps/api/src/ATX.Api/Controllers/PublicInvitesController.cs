using ATX.Application.DTOs;
using ATX.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/invites")]
public sealed class PublicInvitesController : ControllerBase
{
    private readonly IPublicInviteService invites;

    public PublicInvitesController(IPublicInviteService invites)
    {
        this.invites = invites;
    }

    [AllowAnonymous]
    [HttpGet("{token}")]
    public Task<GroupInvitePreviewDto> GetPreview(string token, CancellationToken cancellationToken)
    {
        return invites.GetPreviewAsync(token, cancellationToken);
    }
}

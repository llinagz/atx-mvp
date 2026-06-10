using ATX.Application.DTOs;
using ATX.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

[ApiController]
[Route("api/invites")]
public sealed class InvitesController : ControllerBase
{
    private readonly IGroupService groups;

    public InvitesController(IGroupService groups)
    {
        this.groups = groups;
    }

    [HttpPost("{token}/join")]
    public Task<GroupDto> Join(string token, CancellationToken cancellationToken)
    {
        return groups.JoinByInviteAsync(token, cancellationToken);
    }
}

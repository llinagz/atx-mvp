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

    [HttpPost("{code}/join")]
    public Task<GroupDto> Join(string code, CancellationToken cancellationToken)
    {
        return groups.JoinByInviteAsync(code, cancellationToken);
    }
}

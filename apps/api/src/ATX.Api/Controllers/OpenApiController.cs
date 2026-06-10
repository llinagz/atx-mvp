using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ATX.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("swagger/v1")]
public sealed class OpenApiController : ControllerBase
{
    [HttpGet("swagger.json")]
    public IActionResult Get()
    {
        return Ok(new
        {
            openapi = "3.0.0",
            info = new { title = "ATX API", version = "v1" },
            description = "MVP endpoints for groups, events, check-ins and validations. Send a Supabase access token with Authorization: Bearer <token>.",
            paths = new[]
            {
                "GET /api/me",
                "POST /api/me/profile",
                "GET /api/groups",
                "GET /api/groups/created",
                "POST /api/groups",
                "GET /api/groups/{groupId}",
                "PATCH /api/groups/{groupId}",
                "DELETE /api/groups/{groupId}",
                "POST /api/groups/{groupId}/invites",
                "GET /api/invites/{token}",
                "PATCH /api/groups/{groupId}/members/{userId}/role",
                "POST /api/groups/{groupId}/leave",
                "POST /api/invites/{token}/join",
                "GET /api/groups/{groupId}/events",
                "POST /api/groups/{groupId}/events",
                "PATCH /api/events/{eventId}",
                "DELETE /api/events/{eventId}",
                "GET /api/checkins/available",
                "POST /api/events/{eventId}/checkins",
                "GET /api/feed/checkins",
                "POST /api/checkins/{checkInId}/validations",
                "DELETE /api/checkins/{checkInId}/validations/me",
                "DELETE /api/checkins/{checkInId}"
            }
        });
    }
}

using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Controllers;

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
            description = "MVP endpoints for groups, events, check-ins and validations. Run the API locally and use X-User-Id to switch demo users.",
            paths = new[]
            {
                "GET /api/me",
                "POST /api/me/profile",
                "GET /api/groups",
                "GET /api/groups/created",
                "POST /api/groups",
                "GET /api/groups/{groupId}",
                "PATCH /api/groups/{groupId}",
                "POST /api/groups/{groupId}/invites",
                "POST /api/invites/{code}/join",
                "GET /api/groups/{groupId}/events",
                "POST /api/groups/{groupId}/events",
                "PATCH /api/events/{eventId}",
                "DELETE /api/events/{eventId}",
                "GET /api/checkins/available",
                "POST /api/events/{eventId}/checkins",
                "GET /api/feed/checkins",
                "POST /api/checkins/{checkInId}/validations"
            }
        });
    }
}

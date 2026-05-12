using System.Security.Claims;
using ATX.Application.Abstractions;
using ATX.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace ATX.Infrastructure;

internal sealed class ClaimsCurrentUserContext : ICurrentUserContext
{
    public ClaimsCurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            throw new AtxException(AtxErrorKind.Unauthorized, "auth.required", "A valid Supabase access token is required.");
        }

        var subject = user.FindFirstValue("sub");
        if (!Guid.TryParse(subject, out var userId))
        {
            throw new AtxException(AtxErrorKind.Unauthorized, "auth.invalid_subject", "The authenticated subject must be a UUID.");
        }

        UserId = userId;
        Email = user.FindFirstValue("email");
    }

    public Guid UserId { get; }

    public string? Email { get; }
}

using ATX.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace ATX.Infrastructure;

internal sealed class DemoCurrentUserContext : ICurrentUserContext
{
    public DemoCurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        var headers = httpContextAccessor.HttpContext?.Request.Headers;
        if (headers is not null && headers.TryGetValue("X-User-Id", out var userIdValue) && Guid.TryParse(userIdValue, out var parsedUserId))
        {
            UserId = parsedUserId;
        }
        else
        {
            UserId = DemoIds.Marcos;
        }

        Email = headers is not null && headers.TryGetValue("X-User-Email", out var emailValue)
            ? emailValue.ToString()
            : "marcos@atx.local";
    }

    public Guid UserId { get; }

    public string? Email { get; }
}

using ATX.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace ATX.Api.Middleware;

public sealed class ApiExceptionMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<ApiExceptionMiddleware> logger;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AtxException exception)
        {
            var statusCode = exception.Kind switch
            {
                AtxErrorKind.Validation => StatusCodes.Status400BadRequest,
                AtxErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
                AtxErrorKind.Forbidden => StatusCodes.Status403Forbidden,
                AtxErrorKind.NotFound => StatusCodes.Status404NotFound,
                AtxErrorKind.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            await WriteProblemAsync(context, statusCode, exception.Code, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled API exception.");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "server.error", "Unexpected server error.");
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string code, string detail)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = code,
            Detail = detail
        });
    }
}

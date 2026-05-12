using System.Text.Json.Serialization;
using ATX.Api.Middleware;
using ATX.Infrastructure;
using ATX.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var corsSettings = CorsSettings.FromConfiguration(builder.Configuration, builder.Environment);

builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
    {
        policy
            .SetIsOriginAllowed(origin => corsSettings.IsAllowed(origin))
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAtxInfrastructure(builder.Configuration);
builder.Services.AddAtxServices();

var app = builder.Build();

app.UseMiddleware<ApiExceptionMiddleware>();
app.UseCors("web");
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { name = "ATX API", status = "ready", persistence = "postgres" }));

app.Run();

internal sealed class CorsSettings
{
    private readonly HashSet<string> allowedOrigins;

    private CorsSettings(IEnumerable<string> origins, bool allowVercelPreviewOrigins)
    {
        allowedOrigins = new HashSet<string>(origins, StringComparer.OrdinalIgnoreCase);
        AllowVercelPreviewOrigins = allowVercelPreviewOrigins;
    }

    public bool AllowVercelPreviewOrigins { get; }

    public static CorsSettings FromConfiguration(ConfigurationManager configuration, IWebHostEnvironment environment)
    {
        var configuredOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        var envOrigins = (Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS") ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var origins = configuredOrigins
            .Concat(envOrigins)
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var allowVercelPreviewOrigins = configuration.GetValue("Cors:AllowVercelPreviewOrigins", false)
            || string.Equals(Environment.GetEnvironmentVariable("CORS_ALLOW_VERCEL_PREVIEWS"), "true", StringComparison.OrdinalIgnoreCase);

        if (environment.IsDevelopment() && origins.Length == 0)
        {
            origins =
            [
                "http://localhost:3000",
                "http://127.0.0.1:3000",
                "http://localhost:3001",
                "http://127.0.0.1:3001"
            ];
        }

        return new CorsSettings(origins, allowVercelPreviewOrigins);
    }

    public bool IsAllowed(string origin)
    {
        if (string.IsNullOrWhiteSpace(origin))
        {
            return false;
        }

        if (allowedOrigins.Contains(origin))
        {
            return true;
        }

        if (!AllowVercelPreviewOrigins || !Uri.TryCreate(origin, UriKind.Absolute, out var uri))
        {
            return false;
        }

        return uri.Scheme == Uri.UriSchemeHttps
            && uri.Host.EndsWith(".vercel.app", StringComparison.OrdinalIgnoreCase);
    }
}

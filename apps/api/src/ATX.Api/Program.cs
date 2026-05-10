using System.Text.Json.Serialization;
using ATX.Api.Middleware;
using ATX.Infrastructure;
using ATX.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://127.0.0.1:3000",
                "http://localhost:3001",
                "http://127.0.0.1:3001")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAtxInfrastructure();
builder.Services.AddAtxServices();

var app = builder.Build();

app.UseMiddleware<ApiExceptionMiddleware>();
app.UseCors("web");
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { name = "ATX API", status = "ready" }));

app.Run();

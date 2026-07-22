using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Infrastructure.Persistence.Postgres;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace ATX.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAtxInfrastructure(this IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddHttpContextAccessor();
        services.AddHttpClient<ATX.Application.Abstractions.IMediaSigner, SupabaseStorageSigner>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ICurrentUserContext>(provider =>
        {
            var environment = provider.GetService<IHostEnvironment>();
            var allowDemoHeader = string.Equals(
                Environment.GetEnvironmentVariable("ATX_ALLOW_DEMO_USER_HEADER")
                    ?? configuration?["Auth:AllowDemoUserHeader"],
                "true",
                StringComparison.OrdinalIgnoreCase);

            return environment?.IsDevelopment() == true && allowDemoHeader
                ? new DemoCurrentUserContext(provider.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>())
                : new ClaimsCurrentUserContext(provider.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>());
        });

        var postgresConnectionString = GetPostgresConnectionString(configuration);
        if (string.IsNullOrWhiteSpace(postgresConnectionString))
        {
            throw new InvalidOperationException(
                "Supabase Postgres is required. Configure SUPABASE_DB_CONNECTION_STRING, DATABASE_URL, or ConnectionStrings:AtxPostgres before starting the API.");
        }

        services.AddSingleton(_ => new NpgsqlDataSourceBuilder(NormalizePostgresConnectionString(postgresConnectionString)).Build());
        services.AddScoped<IProfileRepository, PostgresProfileRepository>();
        services.AddScoped<IGroupRepository, PostgresGroupRepository>();
        services.AddScoped<IEventRepository, PostgresEventRepository>();
        services.AddScoped<ICheckInRepository, PostgresCheckInRepository>();

        return services;
    }

    private static string? GetPostgresConnectionString(IConfiguration? configuration)
    {
        return Environment.GetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING")
            ?? Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? configuration?.GetConnectionString("AtxPostgres");
    }

    private static string NormalizePostgresConnectionString(string connectionString)
    {
        if (!connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            var directConnectionBuilder = new NpgsqlConnectionStringBuilder(connectionString)
            {
                GssEncryptionMode = GssEncryptionMode.Disable
            };

            return directConnectionBuilder.ConnectionString;
        }

        var uri = new Uri(connectionString);
        var credentials = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : string.Empty,
            SslMode = SslMode.Require
        };

        foreach (var parameter in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = parameter.Split('=', 2);
            if (parts.Length == 2)
            {
                builder[Uri.UnescapeDataString(parts[0])] = Uri.UnescapeDataString(parts[1]);
            }
        }

        // Supabase uses TLS. Disable Npgsql 10's optional Kerberos probe so
        // minimal Linux containers do not attempt to load libgssapi_krb5.
        builder.GssEncryptionMode = GssEncryptionMode.Disable;
        return builder.ConnectionString;
    }
}

using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Infrastructure.Persistence;
using ATX.Infrastructure.Persistence.Postgres;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace ATX.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAtxInfrastructure(this IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ICurrentUserContext, DemoCurrentUserContext>();

        var postgresConnectionString = GetPostgresConnectionString(configuration);
        if (string.IsNullOrWhiteSpace(postgresConnectionString))
        {
            services.AddSingleton<InMemoryAtxStore>();
            services.AddScoped<IProfileRepository, InMemoryProfileRepository>();
            services.AddScoped<IGroupRepository, InMemoryGroupRepository>();
            services.AddScoped<IEventRepository, InMemoryEventRepository>();
            services.AddScoped<ICheckInRepository, InMemoryCheckInRepository>();
            return services;
        }

        services.AddSingleton(_ => new NpgsqlDataSourceBuilder(postgresConnectionString).Build());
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
}

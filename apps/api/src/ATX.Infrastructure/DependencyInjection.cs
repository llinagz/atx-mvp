using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace ATX.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAtxInfrastructure(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ICurrentUserContext, DemoCurrentUserContext>();
        services.AddSingleton<InMemoryAtxStore>();
        services.AddScoped<IProfileRepository, InMemoryProfileRepository>();
        services.AddScoped<IGroupRepository, InMemoryGroupRepository>();
        services.AddScoped<IEventRepository, InMemoryEventRepository>();
        services.AddScoped<ICheckInRepository, InMemoryCheckInRepository>();

        return services;
    }
}

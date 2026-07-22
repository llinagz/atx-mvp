using ATX.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ATX.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAtxServices(this IServiceCollection services)
    {
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IPublicInviteService, PublicInviteService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ICheckInService, CheckInService>();
        services.AddScoped<IMediaService, MediaService>();

        return services;
    }
}

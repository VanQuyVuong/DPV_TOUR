using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DPV.Infrastructure.DependencyInjection;

public static class GuideInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddGuideInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IGuideScheduleRepository, GuideScheduleRepository>();
        return services;
    }
}

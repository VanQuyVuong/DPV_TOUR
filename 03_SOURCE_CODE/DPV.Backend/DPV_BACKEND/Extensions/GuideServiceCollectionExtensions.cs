using DPV.Application.Features.Guides.Queries;
using DPV.Infrastructure.DependencyInjection;

namespace DPV_BACKEND.Extensions;

public static class GuideServiceCollectionExtensions
{
    public static IServiceCollection AddGuideServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddGuideInfrastructure();
        services.AddScoped<GetMyAssignedDeparturesQueryHandler>();
        services.AddScoped<GetGuideDepartureDetailQueryHandler>();
        services.AddScoped<GetGuideDeparturePassengersQueryHandler>();

        return services;
    }
}

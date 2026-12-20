using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.Queries;
using DPV.Infrastructure.DependencyInjection;

namespace DPV_BACKEND.Extensions;

public static class DepartmentHeadServiceCollectionExtensions
{
    public static IServiceCollection AddDepartmentHeadServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddDepartmentHeadInfrastructureServices();

        services.AddScoped<ResolveDepartmentHeadScopeService>();
        services.AddScoped<GetDepartmentHeadDashboardQueryHandler>();
        services.AddScoped<GetTourReviewQueueQueryHandler>();
        services.AddScoped<GetTourReviewDetailQueryHandler>();
        services.AddScoped<GetDepartmentToursQueryHandler>();
        services.AddScoped<ApproveTourCommandHandler>();
        services.AddScoped<RequestTourChangesCommandHandler>();
        services.AddScoped<GetDepartmentDeparturesQueryHandler>();
        services.AddScoped<GetDepartmentHeadAnalyticsQueryHandler>();
        services.AddScoped<GetDepartmentDeparturePassengersQueryHandler>();
        services.AddScoped<GetDepartmentTeamQueryHandler>();
        services.AddScoped<GetDepartmentHeadLookupsQueryHandler>();
        services.AddScoped<ProposeDepartmentTourOrDepartureCommandHandler>();

        return services;
    }
}

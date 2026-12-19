using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DPV.Infrastructure.DependencyInjection;

public static class DepartmentHeadInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddDepartmentHeadInfrastructureServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IDepartmentHeadScopeRepository, DepartmentHeadScopeRepository>();
        services.AddScoped<ITourReviewRepository, TourReviewRepository>();
        services.AddScoped<IDepartmentDepartureReadRepository, DepartmentDepartureReadRepository>();
        services.AddScoped<IDepartmentHeadOperationsRepository, DepartmentHeadOperationsRepository>();

        return services;
    }
}

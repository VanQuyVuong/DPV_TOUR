using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DPV.Infrastructure.DependencyInjection;

public static class ManagerInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddManagerInfrastructureServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ManagerLookupAndStaffRepository>();
        services.AddScoped<IManagerStaffResolver>(sp => sp.GetRequiredService<ManagerLookupAndStaffRepository>());
        services.AddScoped<IManagerLookupRepository>(sp => sp.GetRequiredService<ManagerLookupAndStaffRepository>());
        services.AddScoped<IManagerDepartmentRepository, ManagerDepartmentRepository>();
        services.AddScoped<IManagerTourRepository, ManagerTourRepository>();
        services.AddScoped<IManagerDepartureRepository, ManagerDepartureRepository>();

        return services;
    }
}

using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DPV.Infrastructure.DependencyInjection;

/// <summary>
/// Dedicated Infrastructure DI registration for ADMIN module repositories (ADM-02..ADM-05).
/// Kept separate from InfrastructureServiceCollectionExtensions.cs to prevent merge conflicts
/// with parallel TRUONG_BAN and HDV branches.
/// </summary>
public static class AdminInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddAdminInfrastructureServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IAdminRoleManagementRepository, AdminRoleManagementRepository>();
        services.AddScoped<IAdminAuditLogQueryRepository, AdminAuditLogQueryRepository>();
        services.AddScoped<IAdminProfileRepository, AdminProfileRepository>();
        services.AddScoped<IAdminDashboardRepository, AdminDashboardRepository>();
        services.AddScoped<IAdminTourManagementRepository, AdminTourManagementRepository>();
        services.AddScoped<IAdminCrudRepository, AdminCrudRepository>();
        services.AddScoped<IAdminCatalogCrudRepository, AdminCatalogCrudRepository>();

        return services;
    }
}

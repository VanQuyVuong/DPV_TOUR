using DPV.Application.Features.Reports.Queries;
using DPV.Application.Features.RolesAndPermissions.Commands;
using DPV.Application.Features.RolesAndPermissions.Queries;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Infrastructure.DependencyInjection;

namespace DPV_BACKEND.Extensions;

public static class AdminUsersServiceCollectionExtensions
{
    public static IServiceCollection AddAdminUserServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddAdminInfrastructureServices();

        // ADM-01
        services.AddScoped<GetAccountsQueryHandler>();
        services.AddScoped<GetAccountDetailQueryHandler>();
        services.AddScoped<UpdateAccountStatusCommandHandler>();
        services.AddScoped<AdminAccountCrudCommandHandler>();

        // ADM-02
        services.AddScoped<GetRoleCatalogQueryHandler>();
        services.AddScoped<GetAccountRoleAssignmentsQueryHandler>();
        services.AddScoped<AssignAccountRoleCommandHandler>();
        services.AddScoped<RevokeAccountRoleCommandHandler>();
        services.AddScoped<AdminRoleCrudCommandHandler>();

        // ADM-03
        services.AddScoped<GetAuditLogsQueryHandler>();
        services.AddScoped<GetAuditLogDetailQueryHandler>();

        // ADM-04
        services.AddScoped<GetAdminSelfProfileQueryHandler>();
        services.AddScoped<UpdateAdminSelfProfileCommandHandler>();

        // ADM-05
        services.AddScoped<GetAdminDashboardQueryHandler>();
        services.AddScoped<GetAdminCatalogQueryHandler>();

        // ADM-06
        services.AddScoped<GetAdminToursQueryHandler>();
        services.AddScoped<GetAdminTourDetailQueryHandler>();
        services.AddScoped<AdminTourDecisionCommandHandler>();
        services.AddScoped<AdminTourManagementCommandHandler>();

        return services;
    }
}

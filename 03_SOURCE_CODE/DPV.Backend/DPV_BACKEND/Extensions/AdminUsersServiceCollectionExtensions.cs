using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;

namespace DPV_BACKEND.Extensions;

public static class AdminUsersServiceCollectionExtensions
{
    public static IServiceCollection AddAdminUserServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<GetAccountsQueryHandler>();
        services.AddScoped<GetAccountDetailQueryHandler>();
        services.AddScoped<UpdateAccountStatusCommandHandler>();

        return services;
    }
}

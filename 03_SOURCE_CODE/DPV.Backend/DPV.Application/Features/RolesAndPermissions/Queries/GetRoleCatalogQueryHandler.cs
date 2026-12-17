using DPV.Application.Common.Interfaces;
using DPV.Application.Features.RolesAndPermissions.DTOs;

namespace DPV.Application.Features.RolesAndPermissions.Queries;

public sealed record GetRoleCatalogQuery(bool IncludePermissions = true);

public sealed class GetRoleCatalogQueryHandler
{
    private readonly IAdminRoleManagementRepository _roleManagementRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetRoleCatalogQueryHandler(
        IAdminRoleManagementRepository roleManagementRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _roleManagementRepository = roleManagementRepository ?? throw new ArgumentNullException(nameof(roleManagementRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public Task<IReadOnlyList<AdminRoleCatalogItemDto>> HandleAsync(
        GetRoleCatalogQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _roleManagementRepository.GetRoleCatalogAsync(
            _dateTimeProvider.UtcNow,
            query.IncludePermissions,
            cancellationToken);
    }
}

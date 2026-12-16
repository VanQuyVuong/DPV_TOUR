using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Application.Features.RolesAndPermissions.Validators;

namespace DPV.Application.Features.RolesAndPermissions.Queries;

public sealed record GetAccountRoleAssignmentsQuery(
    string AccountId,
    int HistoryLimit = AdminRoleValidators.DefaultHistoryLimit);

public sealed class GetAccountRoleAssignmentsQueryHandler
{
    private readonly IAdminRoleManagementRepository _roleManagementRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetAccountRoleAssignmentsQueryHandler(
        IAdminRoleManagementRepository roleManagementRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _roleManagementRepository = roleManagementRepository ?? throw new ArgumentNullException(nameof(roleManagementRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AccountRoleAssignmentsDto> HandleAsync(
        GetAccountRoleAssignmentsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (accountId, historyLimit) = AdminRoleValidators.ValidateGetAccountRoles(
            query.AccountId,
            query.HistoryLimit);

        var result = await _roleManagementRepository.GetAccountRoleAssignmentsAsync(
            accountId,
            _dateTimeProvider.UtcNow,
            historyLimit,
            cancellationToken);

        if (result is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
        }

        return result;
    }
}

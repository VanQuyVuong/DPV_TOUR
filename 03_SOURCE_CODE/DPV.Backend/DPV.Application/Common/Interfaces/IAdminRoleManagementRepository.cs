using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for ADM-02 role catalog, permissions lookup,
/// account role assignments (handling uq_tai_khoan_vai_tro reactivation),
/// and append-only LICH_SU_VAI_TRO history.
/// </summary>
public interface IAdminRoleManagementRepository
{
    string GenerateAssignmentId();
    string GenerateRoleHistoryId();

    Task<IReadOnlyList<AdminRoleCatalogItemDto>> GetRoleCatalogAsync(
        DateTime utcNow,
        bool includePermissions,
        CancellationToken cancellationToken = default);

    Task<AccountRoleAssignmentsDto?> GetAccountRoleAssignmentsAsync(
        string accountId,
        DateTime utcNow,
        int historyLimit,
        CancellationToken cancellationToken = default);

    Task<AccountRoleAssignment?> GetAssignmentAsync(
        string accountId,
        string roleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AccountRoleAssignment>> GetEffectiveAssignmentsByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task CreateAssignmentAsync(
        AccountRoleAssignment assignment,
        CancellationToken cancellationToken = default);

    Task ReactivateAssignmentAsync(
        AccountRoleAssignment assignment,
        CancellationToken cancellationToken = default);

    Task EndAssignmentAsync(
        string assignmentId,
        DateTime endedAtUtc,
        CancellationToken cancellationToken = default);

    Task CreateRoleHistoryAsync(
        RoleHistoryEntry historyEntry,
        CancellationToken cancellationToken = default);
}

using DPV.Application.Common.Models;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IAdminAccountRepository
{
    Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(
        AdminAccountQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<long> CountActiveAccountsWithRoleAsync(
        string roleCode,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task UpdateAdministrativeStatusAsync(
        Account account,
        CancellationToken cancellationToken = default);
}

public interface ISystemAuditLogRepository
{
    string GenerateId();

    Task CreateAsync(
        SystemAuditLog auditLog,
        CancellationToken cancellationToken = default);
}

using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;

namespace DPV.Application.Common.Interfaces;

/// <summary>
/// Read-only query persistence abstraction for ADM-03 system audit log lookup (NHAT_KY_HE_THONG).
/// Kept separate from ISystemAuditLogRepository (write-only) to avoid conflicts.
/// </summary>
public interface IAdminAuditLogQueryRepository
{
    Task<PagedResult<AdminAuditLogSummaryDto>> GetPagedAuditLogsAsync(
        AdminAuditLogQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<AdminAuditLogDetailDto?> GetAuditLogDetailByIdAsync(
        string auditLogId,
        CancellationToken cancellationToken = default);
}

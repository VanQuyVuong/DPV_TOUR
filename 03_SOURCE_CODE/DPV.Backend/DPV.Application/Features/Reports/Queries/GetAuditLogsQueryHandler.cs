using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;

namespace DPV.Application.Features.Reports.Queries;

public sealed record GetAuditLogsQuery(
    string? Action = null,
    string? ResourceType = null,
    string? TableName = null,
    string? ActorAccountId = null,
    string? ResourceId = null,
    string? Result = null,
    DateTime? FromUtc = null,
    DateTime? ToUtc = null,
    string? Search = null,
    int Page = AdminAuditLogValidators.DefaultPage,
    int PageSize = AdminAuditLogValidators.DefaultPageSize);

public sealed class GetAuditLogsQueryHandler
{
    private readonly IAdminAuditLogQueryRepository _auditLogQueryRepository;

    public GetAuditLogsQueryHandler(IAdminAuditLogQueryRepository auditLogQueryRepository)
    {
        _auditLogQueryRepository = auditLogQueryRepository ?? throw new ArgumentNullException(nameof(auditLogQueryRepository));
    }

    public Task<PagedResult<AdminAuditLogSummaryDto>> HandleAsync(
        GetAuditLogsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var criteria = AdminAuditLogValidators.ValidateListQuery(
            action: query.Action,
            resourceType: query.ResourceType,
            tableName: query.TableName,
            actorAccountId: query.ActorAccountId,
            resourceId: query.ResourceId,
            result: query.Result,
            fromUtc: query.FromUtc,
            toUtc: query.ToUtc,
            search: query.Search,
            page: query.Page,
            pageSize: query.PageSize);

        return _auditLogQueryRepository.GetPagedAuditLogsAsync(criteria, cancellationToken);
    }
}

using DPV.Application.Features.Reports.Queries;
using DPV.Application.Features.Reports.Validators;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Reports.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// ADM-03 Read-only System Audit Log lookup endpoints (NHAT_KY_HE_THONG).
/// Strictly append-only: no create/update/delete endpoints are exposed.
/// </summary>
[ApiController]
[Route("api/v1/admin/audit-logs")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminAuditLogsController : ControllerBase
{
    private readonly GetAuditLogsQueryHandler _getAuditLogsHandler;
    private readonly GetAuditLogDetailQueryHandler _getAuditLogDetailHandler;

    public AdminAuditLogsController(
        GetAuditLogsQueryHandler getAuditLogsHandler,
        GetAuditLogDetailQueryHandler getAuditLogDetailHandler)
    {
        _getAuditLogsHandler = getAuditLogsHandler;
        _getAuditLogDetailHandler = getAuditLogDetailHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedAuditLogsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedAuditLogsResponse>> GetAuditLogs(
        [FromQuery] string? action,
        [FromQuery] string? resourceType,
        [FromQuery] string? tableName,
        [FromQuery] string? actorAccountId,
        [FromQuery] string? resourceId,
        [FromQuery] string? result,
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] string? search,
        [FromQuery] int page = AdminAuditLogValidators.DefaultPage,
        [FromQuery] int pageSize = AdminAuditLogValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var paged = await _getAuditLogsHandler.HandleAsync(
            new GetAuditLogsQuery(
                Action: action,
                ResourceType: resourceType,
                TableName: tableName,
                ActorAccountId: actorAccountId,
                ResourceId: resourceId,
                Result: result,
                FromUtc: fromUtc,
                ToUtc: toUtc,
                Search: search,
                Page: page,
                PageSize: pageSize),
            cancellationToken);

        return Ok(new PagedAuditLogsResponse(
            Items: paged.Items
                .Select(i => new AdminAuditLogSummaryResponse(
                    AuditLogId: i.AuditLogId,
                    ActorAccountId: i.ActorAccountId,
                    ActorUsername: i.ActorUsername,
                    ActorEmail: i.ActorEmail,
                    Action: i.Action,
                    TableName: i.TableName,
                    RecordId: i.RecordId,
                    ResourceType: i.ResourceType,
                    ResourceId: i.ResourceId,
                    Result: i.Result,
                    IpAddress: i.IpAddress,
                    CorrelationId: i.CorrelationId,
                    CreatedAtUtc: i.CreatedAtUtc,
                    HasChanges: i.HasChanges))
                .ToList(),
            TotalCount: paged.TotalCount,
            Page: paged.Page,
            PageSize: paged.PageSize,
            TotalPages: paged.TotalPages));
    }

    [HttpGet("{auditLogId}")]
    [ProducesResponseType(typeof(AdminAuditLogDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminAuditLogDetailResponse>> GetAuditLogDetail(
        [FromRoute] string auditLogId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _getAuditLogDetailHandler.HandleAsync(
            new GetAuditLogDetailQuery(auditLogId),
            cancellationToken);

        return Ok(new AdminAuditLogDetailResponse(
            AuditLogId: detail.AuditLogId,
            ActorAccountId: detail.ActorAccountId,
            ActorUsername: detail.ActorUsername,
            ActorEmail: detail.ActorEmail,
            Action: detail.Action,
            TableName: detail.TableName,
            RecordId: detail.RecordId,
            ResourceType: detail.ResourceType,
            ResourceId: detail.ResourceId,
            Result: detail.Result,
            IpAddress: detail.IpAddress,
            CorrelationId: detail.CorrelationId,
            CreatedAtUtc: detail.CreatedAtUtc,
            OldData: detail.OldData,
            NewData: detail.NewData));
    }
}

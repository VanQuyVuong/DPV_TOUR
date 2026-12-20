namespace DPV.Application.Features.Reports.DTOs;

public sealed record AdminAuditLogQueryCriteria(
    string? Action,
    string? ResourceType,
    string? TableName,
    string? ActorAccountId,
    string? ResourceId,
    string? Result,
    DateTime? FromUtc,
    DateTime? ToUtc,
    string? Search,
    int Page,
    int PageSize);

public sealed record AdminAuditLogSummaryDto(
    string AuditLogId,
    string? ActorAccountId,
    string? ActorUsername,
    string? ActorEmail,
    string Action,
    string? TableName,
    string? RecordId,
    string? ResourceType,
    string? ResourceId,
    string? Result,
    string? IpAddress,
    string? CorrelationId,
    DateTime CreatedAtUtc,
    bool HasChanges);

public sealed record AdminAuditLogDetailDto(
    string AuditLogId,
    string? ActorAccountId,
    string? ActorUsername,
    string? ActorEmail,
    string Action,
    string? TableName,
    string? RecordId,
    string? ResourceType,
    string? ResourceId,
    string? Result,
    string? IpAddress,
    string? CorrelationId,
    DateTime CreatedAtUtc,
    IReadOnlyDictionary<string, string?>? OldData,
    IReadOnlyDictionary<string, string?>? NewData);

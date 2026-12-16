namespace DPV_BACKEND.Contracts.Reports.Responses;

public sealed record AdminAuditLogSummaryResponse(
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

public sealed record PagedAuditLogsResponse(
    IReadOnlyList<AdminAuditLogSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record AdminAuditLogDetailResponse(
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

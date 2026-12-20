namespace DPV.Domain.Entities;

/// <summary>
/// Pure domain entity representing an audit entry in Schema V2 NHAT_KY_HE_THONG.
/// Never stores password hashes, tokens, or authentication secrets.
/// </summary>
public sealed class SystemAuditLog
{
    public const string ResultSuccess = "THANH_CONG";
    public const string ActionLockAccount = "LOCK_ACCOUNT";
    public const string ActionUnlockAccount = "UNLOCK_ACCOUNT";

    public string Id { get; init; } = string.Empty;
    public string? ActorAccountId { get; init; }
    public string Action { get; init; } = string.Empty;
    public string? TableName { get; init; }
    public string? RecordId { get; init; }
    public IReadOnlyDictionary<string, string?>? OldData { get; init; }
    public IReadOnlyDictionary<string, string?>? NewData { get; init; }
    public string? IpAddress { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public string? ResourceType { get; init; }
    public string? ResourceId { get; init; }
    public string? Result { get; init; }
    public string? CorrelationId { get; init; }

    public SystemAuditLog(
        string id,
        string? actorAccountId,
        string action,
        string? tableName,
        string? recordId,
        IReadOnlyDictionary<string, string?>? oldData,
        IReadOnlyDictionary<string, string?>? newData,
        string? ipAddress,
        DateTime createdAtUtc,
        string? resourceType,
        string? resourceId,
        string? result,
        string? correlationId)
    {
        Id = id;
        ActorAccountId = actorAccountId;
        Action = action;
        TableName = tableName;
        RecordId = recordId;
        OldData = oldData;
        NewData = newData;
        IpAddress = ipAddress;
        CreatedAtUtc = createdAtUtc;
        ResourceType = resourceType;
        ResourceId = resourceId;
        Result = result;
        CorrelationId = correlationId;
    }
}

namespace DPV.Domain.Entities;

/// <summary>
/// Pure domain entity representing an append-only history record in LICH_SU_VAI_TRO (Schema V2).
/// </summary>
public sealed class RoleHistoryEntry
{
    public string Id { get; init; }
    public string AccountId { get; init; }
    public string RoleId { get; init; }
    public string Action { get; init; }
    public DateTime? StartedAtUtc { get; init; }
    public DateTime? EndedAtUtc { get; init; }
    public string? PerformedByAccountId { get; init; }
    public string? Reason { get; init; }
    public DateTime CreatedAtUtc { get; init; }

    public RoleHistoryEntry(
        string id,
        string accountId,
        string roleId,
        string action,
        DateTime? startedAtUtc,
        DateTime? endedAtUtc,
        string? performedByAccountId,
        string? reason,
        DateTime createdAtUtc)
    {
        Id = id;
        AccountId = accountId;
        RoleId = roleId;
        Action = action;
        StartedAtUtc = startedAtUtc;
        EndedAtUtc = endedAtUtc;
        PerformedByAccountId = performedByAccountId;
        Reason = reason;
        CreatedAtUtc = createdAtUtc;
    }
}

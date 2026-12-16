namespace DPV.Domain.Entities;

/// <summary>
/// Domain entity representing an entry in the official TAI_KHOAN_VAI_TRO collection.
/// </summary>
public sealed class AccountRoleAssignment
{
    public string Id { get; init; }
    public string AccountId { get; init; }
    public string RoleId { get; init; }
    public DateTime AssignedAtUtc { get; init; }
    public DateTime? EndedAtUtc { get; init; }
    public string? AssignedByAccountId { get; init; }
    public string? Reason { get; init; }

    public AccountRoleAssignment(
        string id,
        string accountId,
        string roleId,
        DateTime assignedAtUtc,
        DateTime? endedAtUtc = null,
        string? assignedByAccountId = null,
        string? reason = null)
    {
        Id = id;
        AccountId = accountId;
        RoleId = roleId;
        AssignedAtUtc = assignedAtUtc;
        EndedAtUtc = endedAtUtc;
        AssignedByAccountId = assignedByAccountId;
        Reason = reason;
    }

    public bool IsEffective(DateTime utcNow) =>
        !EndedAtUtc.HasValue || EndedAtUtc.Value > utcNow;
}

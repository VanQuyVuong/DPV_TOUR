namespace DPV.Domain.Entities;

public sealed class CustomerProfile
{
    public string Id { get; init; } = string.Empty;
    public string AccountId { get; init; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Phone { get; private set; }

    public CustomerProfile(string id, string accountId, string fullName, string? phone)
    {
        Id = id;
        AccountId = accountId;
        FullName = fullName;
        Phone = phone;
    }

    public void UpdateDetails(string fullName, string? phone)
    {
        FullName = fullName;
        Phone = phone;
    }
}

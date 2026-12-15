namespace DPV.Domain.Entities;

/// <summary>
/// Domain entity representing an entry in the official VAI_TRO collection.
/// </summary>
public sealed class Role
{
    public const string CustomerRoleCode = "KHACH_HANG";
    public const string ManagerRoleCode = "QUAN_LY_TONG";
    public const string AdminRoleCode = "ADMIN";

    public string Id { get; init; }
    public string Code { get; init; }
    public string Name { get; init; }
    public string? Description { get; init; }

    public Role(string id, string code, string name, string? description = null)
    {
        Id = id;
        Code = code;
        Name = name;
        Description = description;
    }
}

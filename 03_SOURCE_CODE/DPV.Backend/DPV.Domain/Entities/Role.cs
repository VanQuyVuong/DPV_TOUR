namespace DPV.Domain.Entities;

/// <summary>
/// Domain entity representing an entry in the official VAI_TRO collection.
/// </summary>
public sealed class Role
{
    public const string AdminRoleCode = "ADMIN";
    public const string ManagerRoleCode = "QUAN_LY_TONG";
    public const string DepartmentHeadRoleCode = "TRUONG_BAN";
    public const string GuideRoleCode = "HDV";
    public const string CustomerRoleCode = "KHACH_HANG";

    public static readonly IReadOnlyList<string> OfficialRoleCodes =
    [
        AdminRoleCode,
        ManagerRoleCode,
        DepartmentHeadRoleCode,
        GuideRoleCode,
        CustomerRoleCode
    ];

    public static bool IsOfficialRoleCode(string? roleCode) =>
        !string.IsNullOrWhiteSpace(roleCode) &&
        OfficialRoleCodes.Contains(roleCode, StringComparer.Ordinal);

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

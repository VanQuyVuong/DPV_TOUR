using DPV.Domain.Common;

namespace DPV.Application.Features.Departments.Validators;

public static class ManagerDepartmentValidators
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static (int Page, int PageSize) NormalizePagination(int page, int pageSize)
    {
        var safePage = page < 1 ? DefaultPage : page;
        var safeSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
        return (safePage, safeSize);
    }

    public static Dictionary<string, string[]> ValidateCreate(
        string? code,
        string? name,
        string? description,
        string? domainArea)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(code))
        {
            errors["code"] = ["Mã phòng ban không được để trống."];
        }
        else if (code.Trim().Length is < 2 or > 40)
        {
            errors["code"] = ["Mã phòng ban phải từ 2 đến 40 ký tự."];
        }

        ValidateMutableFields(name, description, domainArea, errors);
        return errors;
    }

    public static Dictionary<string, string[]> ValidateUpdate(
        string? name,
        string? description,
        string? domainArea)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        ValidateMutableFields(name, description, domainArea, errors);
        return errors;
    }

    public static Dictionary<string, string[]> ValidateStatus(string? status)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (!ManagerRules.IsValidDepartmentStatus(status?.Trim().ToUpperInvariant()))
        {
            errors["status"] = ["Trạng thái phòng ban chỉ chấp nhận HOAT_DONG hoặc NGUNG_HOAT_DONG."];
        }
        return errors;
    }

    public static Dictionary<string, string[]> ValidateAssignStaff(
        string? staffProfileId,
        string? position,
        string? note)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(staffProfileId))
        {
            errors["staffProfileId"] = ["Vui lòng chọn hồ sơ nhân sự."];
        }

        if (!ManagerRules.IsValidDepartmentPosition(position?.Trim().ToUpperInvariant()))
        {
            errors["position"] = ["Vị trí trong ban chỉ chấp nhận TRUONG_BAN hoặc HDV."];
        }

        if (note is not null && note.Trim().Length > 500)
        {
            errors["note"] = ["Ghi chú tối đa 500 ký tự."];
        }

        return errors;
    }

    private static void ValidateMutableFields(
        string? name,
        string? description,
        string? domainArea,
        Dictionary<string, string[]> errors)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors["name"] = ["Tên phòng ban không được để trống."];
        }
        else if (name.Trim().Length is < 2 or > 150)
        {
            errors["name"] = ["Tên phòng ban phải từ 2 đến 150 ký tự."];
        }

        if (description is not null && description.Trim().Length > 1000)
        {
            errors["description"] = ["Mô tả tối đa 1000 ký tự."];
        }

        if (domainArea is not null && domainArea.Trim().Length > 200)
        {
            errors["domainArea"] = ["Lĩnh vực phụ trách tối đa 200 ký tự."];
        }
    }
}

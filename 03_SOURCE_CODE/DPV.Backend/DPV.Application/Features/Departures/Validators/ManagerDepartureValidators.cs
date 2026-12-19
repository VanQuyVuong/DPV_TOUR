using DPV.Application.Features.Departures.DTOs;
using DPV.Domain.Common;

namespace DPV.Application.Features.Departures.Validators;

public static class ManagerDepartureValidators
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
        string? tourId,
        string? code,
        DateTime startDateUtc,
        DateTime endDateUtc,
        int maxCapacity,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice,
        string? initialStatus)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(tourId))
        {
            errors["tourId"] = ["Vui lòng chọn sản phẩm tour."];
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            errors["code"] = ["Mã đợt khởi hành không được để trống."];
        }
        else if (code.Trim().Length is < 3 or > 50)
        {
            errors["code"] = ["Mã đợt khởi hành phải từ 3 đến 50 ký tự."];
        }

        ValidateScheduleAndPricing(startDateUtc, endDateUtc, maxCapacity, adultPrice, childPrice, infantPrice, errors);

        if (!string.IsNullOrWhiteSpace(initialStatus))
        {
            var normalized = initialStatus.Trim().ToUpperInvariant();
            if (normalized != ManagerRules.DepartureStatusCreated && normalized != ManagerRules.DepartureStatusOpen)
            {
                errors["status"] = ["Đợt mới tạo chỉ được ở trạng thái MOI_TAO hoặc MO_DANG_KY."];
            }
        }

        return errors;
    }

    public static Dictionary<string, string[]> ValidateUpdate(
        DateTime startDateUtc,
        DateTime endDateUtc,
        int maxCapacity,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        ValidateScheduleAndPricing(startDateUtc, endDateUtc, maxCapacity, adultPrice, childPrice, infantPrice, errors);
        return errors;
    }

    public static Dictionary<string, string[]> ValidateItinerary(IReadOnlyList<ManagerItineraryItemInput>? items)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (items is null)
        {
            return errors;
        }

        var seenKeys = new HashSet<(int Day, int Order)>();
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (item.DayNumber < 1 || item.DayNumber > 60)
            {
                errors[$"items[{i}].dayNumber"] = ["Ngày thứ phải từ 1 đến 60."];
            }
            if (string.IsNullOrWhiteSpace(item.Title))
            {
                errors[$"items[{i}].title"] = ["Tiêu đề lịch trình không được để trống."];
            }
            else if (item.Title.Trim().Length > 200)
            {
                errors[$"items[{i}].title"] = ["Tiêu đề lịch trình tối đa 200 ký tự."];
            }
            if (item.Order < 1)
            {
                errors[$"items[{i}].order"] = ["Thứ tự hoạt động phải >= 1."];
            }
            if (!seenKeys.Add((item.DayNumber, item.Order)))
            {
                errors["items"] = ["Trùng cặp (ngày thứ, thứ tự) trong lịch trình."];
            }
        }

        return errors;
    }

    public static Dictionary<string, string[]> ValidateAssignGuide(
        string? staffProfileId,
        string? role,
        string? note)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(staffProfileId))
        {
            errors["staffProfileId"] = ["Vui lòng chọn hướng dẫn viên."];
        }
        if (!ManagerRules.IsValidGuideRole(role?.Trim().ToUpperInvariant()))
        {
            errors["role"] = ["Vai trò HDV chỉ chấp nhận HDV_CHINH, HDV_PHU hoặc HDV."];
        }
        if (note is not null && note.Trim().Length > 500)
        {
            errors["note"] = ["Ghi chú tối đa 500 ký tự."];
        }
        return errors;
    }

    private static void ValidateScheduleAndPricing(
        DateTime startDateUtc,
        DateTime endDateUtc,
        int maxCapacity,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice,
        Dictionary<string, string[]> errors)
    {
        if (startDateUtc == default)
        {
            errors["startDateUtc"] = ["Ngày khởi hành không hợp lệ."];
        }

        if (endDateUtc == default || endDateUtc < startDateUtc)
        {
            errors["endDateUtc"] = ["Ngày kết thúc phải lớn hơn hoặc bằng ngày khởi hành."];
        }

        if (maxCapacity < 1 || maxCapacity > 500)
        {
            errors["maxCapacity"] = ["Sức chứa tối đa phải từ 1 đến 500 chỗ."];
        }

        if (adultPrice <= 0)
        {
            errors["adultPrice"] = ["Giá người lớn phải lớn hơn 0."];
        }

        if (childPrice.HasValue && childPrice.Value < 0)
        {
            errors["childPrice"] = ["Giá trẻ em không được âm."];
        }

        if (infantPrice.HasValue && infantPrice.Value < 0)
        {
            errors["infantPrice"] = ["Giá em bé không được âm."];
        }
    }
}

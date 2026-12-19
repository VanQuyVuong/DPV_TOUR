using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Validators;

public static class ManagerTourValidators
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
        string? shortDescription,
        string? description,
        int days,
        int nights,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice,
        int minGuests,
        int? maxGuests,
        string? tourTypeId,
        string? departmentId,
        string? coverImageUrl,
        IReadOnlyList<ManagerTourImageInput>? images,
        IReadOnlyList<ManagerTourPlaceInput>? places)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(code))
        {
            errors["code"] = ["Mã tour không được để trống."];
        }
        else if (code.Trim().Length is < 3 or > 50)
        {
            errors["code"] = ["Mã tour phải từ 3 đến 50 ký tự."];
        }

        ValidateContent(
            name, shortDescription, description,
            days, nights, adultPrice, childPrice, infantPrice,
            minGuests, maxGuests, tourTypeId, departmentId,
            coverImageUrl, images, places, errors);

        return errors;
    }

    public static Dictionary<string, string[]> ValidateUpdate(
        string? name,
        string? shortDescription,
        string? description,
        int days,
        int nights,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice,
        int minGuests,
        int? maxGuests,
        string? tourTypeId,
        string? departmentId,
        string? coverImageUrl,
        IReadOnlyList<ManagerTourImageInput>? images,
        IReadOnlyList<ManagerTourPlaceInput>? places)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        ValidateContent(
            name, shortDescription, description,
            days, nights, adultPrice, childPrice, infantPrice,
            minGuests, maxGuests, tourTypeId, departmentId,
            coverImageUrl, images, places, errors);

        return errors;
    }

    private static void ValidateContent(
        string? name,
        string? shortDescription,
        string? description,
        int days,
        int nights,
        decimal adultPrice,
        decimal? childPrice,
        decimal? infantPrice,
        int minGuests,
        int? maxGuests,
        string? tourTypeId,
        string? departmentId,
        string? coverImageUrl,
        IReadOnlyList<ManagerTourImageInput>? images,
        IReadOnlyList<ManagerTourPlaceInput>? places,
        Dictionary<string, string[]> errors)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors["name"] = ["Tên tour không được để trống."];
        }
        else if (name.Trim().Length is < 3 or > 200)
        {
            errors["name"] = ["Tên tour phải từ 3 đến 200 ký tự."];
        }

        if (shortDescription is not null && shortDescription.Trim().Length > 500)
        {
            errors["shortDescription"] = ["Mô tả ngắn tối đa 500 ký tự."];
        }

        if (description is not null && description.Trim().Length > 5000)
        {
            errors["description"] = ["Mô tả chi tiết tối đa 5000 ký tự."];
        }

        if (days < 1 || days > 60)
        {
            errors["days"] = ["Số ngày phải từ 1 đến 60."];
        }

        if (nights < 0 || nights > 60)
        {
            errors["nights"] = ["Số đêm phải từ 0 đến 60."];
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

        if (minGuests < 1)
        {
            errors["minGuests"] = ["Số khách tối thiểu phải từ 1."];
        }

        if (maxGuests.HasValue && maxGuests.Value < minGuests)
        {
            errors["maxGuests"] = ["Số khách tối đa không được nhỏ hơn số khách tối thiểu."];
        }

        if (string.IsNullOrWhiteSpace(tourTypeId))
        {
            errors["tourTypeId"] = ["Vui lòng chọn loại tour."];
        }

        if (string.IsNullOrWhiteSpace(departmentId))
        {
            errors["departmentId"] = ["Vui lòng chọn phòng ban phụ trách."];
        }

        if (!string.IsNullOrWhiteSpace(coverImageUrl) && !IsSafeUrlOrRelativePath(coverImageUrl))
        {
            errors["coverImageUrl"] = ["URL ảnh bìa không hợp lệ (chỉ chấp nhận http/https hoặc đường dẫn nội bộ /...)."];
        }

        if (images is { Count: > 0 })
        {
            for (var i = 0; i < images.Count; i++)
            {
                var img = images[i];
                if (string.IsNullOrWhiteSpace(img.Url) || !IsSafeUrlOrRelativePath(img.Url))
                {
                    errors[$"images[{i}].url"] = ["URL hình ảnh không hợp lệ."];
                }
                if (!ManagerRules.IsValidImagePlacement(img.Placement?.Trim().ToUpperInvariant()))
                {
                    errors[$"images[{i}].placement"] = ["Vị trí ảnh phải thuộc GALLERY, GIOI_THIEU, DIEM_DEN hoặc LICH_TRINH."];
                }
            }
        }

        if (places is { Count: > 0 })
        {
            var seenOrders = new HashSet<int>();
            for (var i = 0; i < places.Count; i++)
            {
                var place = places[i];
                if (string.IsNullOrWhiteSpace(place.PlaceId))
                {
                    errors[$"places[{i}].placeId"] = ["Thiếu địa điểm."];
                }
                if (place.Order < 1)
                {
                    errors[$"places[{i}].order"] = ["Thứ tự địa điểm phải >= 1."];
                }
                else if (!seenOrders.Add(place.Order))
                {
                    errors["places"] = ["Thứ tự các địa điểm trong tour không được trùng nhau."];
                }
            }
        }
    }

    private static bool IsSafeUrlOrRelativePath(string value)
    {
        var trimmed = value.Trim();
        if (trimmed.StartsWith("/", StringComparison.Ordinal) && !trimmed.StartsWith("//", StringComparison.Ordinal))
        {
            return true;
        }
        return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}

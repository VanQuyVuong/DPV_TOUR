using DPV.Application.Common.Exceptions;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Validators;

public static class AdminTourWriteValidators
{
    public static AdminTourWriteDto Validate(AdminTourWriteDto value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var code = (value.Code ?? string.Empty).Trim().ToUpperInvariant();
        var name = value.Name.Trim();
        if (!string.IsNullOrEmpty(code) && (code.Length is < 3 or > 50 || code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))) Add(errors, "code", "Mã tour gồm 3–50 ký tự chữ, số hoặc dấu gạch ngang.");
        if (name.Length is < 3 or > 200) Add(errors, "name", "Tên tour gồm 3–200 ký tự.");
        if (value.Days < 1 || value.Days > 60) Add(errors, "days", "Số ngày phải từ 1 đến 60.");
        if (value.Nights < 0 || value.Nights > 59 || value.Nights >= value.Days) Add(errors, "nights", "Số đêm phải nhỏ hơn số ngày và không vượt quá 59.");
        if (value.AdultPrice < 0 || value.AdultPrice > 1_000_000_000m) Add(errors, "adultPrice", "Giá người lớn không hợp lệ.");
        if (value.ChildPrice < 0 || value.InfantPrice < 0) Add(errors, "childPrice", "Giá trẻ em/em bé không được âm.");
        if (value.MinGuests < 1 || value.MinGuests > 500) Add(errors, "minGuests", "Số khách tối thiểu phải từ 1 đến 500.");
        if (value.MaxGuests.HasValue && (value.MaxGuests < value.MinGuests || value.MaxGuests > 500)) Add(errors, "maxGuests", "Số khách tối đa phải lớn hơn hoặc bằng mức tối thiểu và không vượt quá 500.");
        if (!ObjectIdText(value.TourTypeId)) Add(errors, "tourTypeId", "Mã loại tour không hợp lệ.");
        if (!ObjectIdText(value.DepartmentId)) Add(errors, "departmentId", "Mã phòng ban không hợp lệ.");
        if (value.ShortDescription?.Length > 500) Add(errors, "shortDescription", "Mô tả ngắn không vượt quá 500 ký tự.");
        if (value.Description?.Length > 20_000) Add(errors, "description", "Mô tả chi tiết không vượt quá 20.000 ký tự.");
        if (value.CoverImageUrl?.Length > 2_000) Add(errors, "coverImageUrl", "Đường dẫn ảnh bìa không vượt quá 2.000 ký tự.");
        if (value.PlaceIds.Count > 50) Add(errors, "placeIds", "Mỗi tour tối đa 50 điểm đến.");
        if (value.Images.Count > 30) Add(errors, "images", "Mỗi tour tối đa 30 ảnh.");
        foreach (var image in value.Images)
        {
            if (string.IsNullOrWhiteSpace(image.Url) || image.Url.Length > 2_000) Add(errors, "images", "URL ảnh bắt buộc và tối đa 2.000 ký tự.");
            if (!TourImagePlacements.IsValid(image.Placement)) Add(errors, "images", "Vị trí ảnh không hợp lệ.");
            if (image.Title?.Length > 200 || image.Caption?.Length > 500) Add(errors, "images", "Tiêu đề ảnh tối đa 200 và chú thích tối đa 500 ký tự.");
        }
        if (errors.Count > 0) throw new ValidationAppException(errors.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal), "Thông tin tour chưa hợp lệ.");
        return value with { Code = code, Name = name, PlaceIds = value.PlaceIds.Distinct(StringComparer.Ordinal).ToArray() };
    }

    private static bool ObjectIdText(string? value) => value is { Length: 24 } && value.All(Uri.IsHexDigit);
    private static void Add(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list)) errors[key] = list = [];
        list.Add(message);
    }
}

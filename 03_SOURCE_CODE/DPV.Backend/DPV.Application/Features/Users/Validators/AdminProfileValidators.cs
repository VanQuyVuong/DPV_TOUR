using System.Text.RegularExpressions;
using DPV.Application.Common.Exceptions;

namespace DPV.Application.Features.Users.Validators;

public sealed record ValidatedAdminSelfProfileUpdate(
    bool HasPhoneNumber,
    string? PhoneNumber,
    bool HasFullName,
    string? FullName,
    bool HasBirthDateUtc,
    DateTime? BirthDateUtc,
    bool HasGender,
    string? Gender,
    bool HasAddress,
    string? Address,
    bool HasNote,
    string? Note)
{
    public bool HasAnyStaffOnlyField =>
        HasFullName || HasBirthDateUtc || HasGender || HasAddress || HasNote;
}

public static partial class AdminProfileValidators
{
    public const int MaxPhoneLength = 20;
    public const int MaxFullNameLength = 150;
    public const int MaxGenderLength = 30;
    public const int MaxAddressLength = 300;
    public const int MaxNoteLength = 500;

    private static readonly DateTime MinBirthDateUtc = new(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static ValidatedAdminSelfProfileUpdate ValidateSelfProfileUpdate(
        string? phoneNumber,
        bool phoneNumberProvided,
        string? fullName,
        bool fullNameProvided,
        DateTime? birthDateUtc,
        bool birthDateProvided,
        string? gender,
        bool genderProvided,
        string? address,
        bool addressProvided,
        string? note,
        bool noteProvided,
        DateTime utcNow)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        if (!phoneNumberProvided &&
            !fullNameProvided &&
            !birthDateProvided &&
            !genderProvided &&
            !addressProvided &&
            !noteProvided)
        {
            AddError(errors, "payload", "Cần cung cấp ít nhất một trường hợp lệ để cập nhật hồ sơ.");
        }

        string? normalizedPhone = null;
        if (phoneNumberProvided)
        {
            var trimmed = phoneNumber?.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                if (trimmed.Length > MaxPhoneLength || !PhoneRegex().IsMatch(trimmed))
                {
                    AddError(errors, "phoneNumber", "Số điện thoại phải từ 8 đến 20 ký tự và chỉ chứa chữ số hoặc ký tự +, -, khoảng trắng, dấu ngoặc.");
                }
                else
                {
                    normalizedPhone = trimmed;
                }
            }
        }

        string? normalizedFullName = null;
        if (fullNameProvided)
        {
            var trimmed = fullName?.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                AddError(errors, "fullName", "Họ tên không được để trống.");
            }
            else if (trimmed.Length > MaxFullNameLength)
            {
                AddError(errors, "fullName", $"Họ tên không được vượt quá {MaxFullNameLength} ký tự.");
            }
            else
            {
                normalizedFullName = trimmed;
            }
        }

        DateTime? normalizedBirthDate = null;
        if (birthDateProvided && birthDateUtc.HasValue)
        {
            var utcBirth = birthDateUtc.Value.Kind == DateTimeKind.Utc
                ? birthDateUtc.Value
                : birthDateUtc.Value.ToUniversalTime();

            if (utcBirth < MinBirthDateUtc || utcBirth >= utcNow)
            {
                AddError(errors, "birthDateUtc", "Ngày sinh không hợp lệ (phải từ năm 1900 đến trước thời điểm hiện tại).");
            }
            else
            {
                normalizedBirthDate = utcBirth;
            }
        }

        string? normalizedGender = null;
        if (genderProvided)
        {
            var trimmed = gender?.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                if (trimmed.Length > MaxGenderLength)
                {
                    AddError(errors, "gender", $"Giới tính không được vượt quá {MaxGenderLength} ký tự.");
                }
                else
                {
                    normalizedGender = trimmed;
                }
            }
        }

        string? normalizedAddress = null;
        if (addressProvided)
        {
            var trimmed = address?.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                if (trimmed.Length > MaxAddressLength)
                {
                    AddError(errors, "address", $"Địa chỉ không được vượt quá {MaxAddressLength} ký tự.");
                }
                else
                {
                    normalizedAddress = trimmed;
                }
            }
        }

        string? normalizedNote = null;
        if (noteProvided)
        {
            var trimmed = note?.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                if (trimmed.Length > MaxNoteLength)
                {
                    AddError(errors, "note", $"Ghi chú không được vượt quá {MaxNoteLength} ký tự.");
                }
                else
                {
                    normalizedNote = trimmed;
                }
            }
        }

        ThrowIfErrors(errors);

        return new ValidatedAdminSelfProfileUpdate(
            HasPhoneNumber: phoneNumberProvided,
            PhoneNumber: normalizedPhone,
            HasFullName: fullNameProvided,
            FullName: normalizedFullName,
            HasBirthDateUtc: birthDateProvided,
            BirthDateUtc: normalizedBirthDate,
            HasGender: genderProvided,
            Gender: normalizedGender,
            HasAddress: addressProvided,
            Address: normalizedAddress,
            HasNote: noteProvided,
            Note: normalizedNote);
    }

    [GeneratedRegex("^[0-9+\\-\\s().]{8,20}$", RegexOptions.CultureInvariant)]
    private static partial Regex PhoneRegex();

    private static void AddError(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = [];
            errors[key] = list;
        }

        list.Add(message);
    }

    private static void ThrowIfErrors(Dictionary<string, List<string>> errors)
    {
        if (errors.Count == 0)
        {
            return;
        }

        var mapped = errors.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.ToArray(),
            StringComparer.Ordinal);

        throw new ValidationAppException(mapped);
    }
}

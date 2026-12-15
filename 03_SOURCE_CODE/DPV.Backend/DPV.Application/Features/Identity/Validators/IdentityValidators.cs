using System.Text.RegularExpressions;
using DPV.Application.Common.Exceptions;
using DPV.Application.Features.Identity.Commands;

namespace DPV.Application.Features.Identity.Validators;

public static partial class IdentityValidators
{
    public static void ValidateRegister(RegisterCommand command)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        var username = command.Username?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(username))
        {
            AddError(errors, "username", "Tên đăng nhập không được để trống.");
        }
        else
        {
            if (username.Length < 3 || username.Length > 100)
            {
                AddError(errors, "username", "Tên đăng nhập phải từ 3 đến 100 ký tự.");
            }

            if (username.Any(char.IsWhiteSpace))
            {
                AddError(errors, "username", "Tên đăng nhập không được chứa khoảng trắng.");
            }
        }

        var email = command.Email?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(email))
        {
            AddError(errors, "email", "Email không được để trống.");
        }
        else if (email.Length > 255 || !EmailRegex().IsMatch(email))
        {
            AddError(errors, "email", "Email không đúng định dạng.");
        }

        var password = command.Password ?? string.Empty;
        if (string.IsNullOrEmpty(password))
        {
            AddError(errors, "password", "Mật khẩu không được để trống.");
        }
        else
        {
            if (password.Length < 8)
            {
                AddError(errors, "password", "Mật khẩu phải có ít nhất 8 ký tự.");
            }

            if (!password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            {
                AddError(errors, "password", "Mật khẩu phải bao gồm chữ hoa, chữ thường và chữ số.");
            }
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(
                errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray(), StringComparer.Ordinal));
        }
    }

    public static void ValidateLogin(string? username, string? password)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        var trimmedUsername = username?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedUsername))
        {
            AddError(errors, "username", "Tên đăng nhập không được để trống.");
        }
        else if (trimmedUsername.Length < 3 || trimmedUsername.Length > 100 || trimmedUsername.Any(char.IsWhiteSpace))
        {
            AddError(errors, "username", "Tên đăng nhập không hợp lệ.");
        }

        if (string.IsNullOrEmpty(password))
        {
            AddError(errors, "password", "Mật khẩu không được để trống.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(
                errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray(), StringComparer.Ordinal));
        }
    }

    private static void AddError(Dictionary<string, List<string>> errors, string field, string message)
    {
        if (!errors.TryGetValue(field, out var list))
        {
            list = [];
            errors[field] = list;
        }

        list.Add(message);
    }

    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}

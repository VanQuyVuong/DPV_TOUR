using DPV.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DPV.Infrastructure.Security;

/// <summary>
/// Wraps Microsoft's ASP.NET Core Identity PasswordHasher (PBKDF2-HMAC-SHA512 with random salt).
/// </summary>
public sealed class MicrosoftPasswordHasher : IPasswordHasher
{
    private static readonly object SentinelUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string plainPassword)
    {
        ArgumentException.ThrowIfNullOrEmpty(plainPassword);
        return _hasher.HashPassword(SentinelUser, plainPassword);
    }

    public bool Verify(string plainPassword, string passwordHash)
    {
        if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        var result = _hasher.VerifyHashedPassword(SentinelUser, passwordHash, plainPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

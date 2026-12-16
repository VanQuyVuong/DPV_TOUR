using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IPasswordHasher
{
    string Hash(string plainPassword);
    bool Verify(string plainPassword, string passwordHash);
}

public sealed record AccessTokenResult(
    string AccessToken,
    int ExpiresInSeconds,
    DateTime ExpiresAtUtc);

public interface ITokenService
{
    AccessTokenResult GenerateAccessToken(Account account, IReadOnlyList<string> roleCodes);
}

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? AccountId { get; }
    string? Email { get; }
    IReadOnlyList<string> Roles { get; }
}

namespace DPV.Application.Features.Identity.DTOs;

public sealed record RegisterResultDto(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified);

public sealed record AuthenticatedUserDto(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified);

public sealed record LoginResultDto(
    string AccessToken,
    string TokenType,
    int ExpiresInSeconds,
    AuthenticatedUserDto User);

public sealed record CurrentUserDto(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified,
    DateTime? LastLoginAtUtc);

namespace DPV_BACKEND.Contracts.Identity.Responses;

public sealed record RegisterResponse(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified);

public sealed record AuthenticatedUserResponse(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified);

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    int ExpiresInSeconds,
    AuthenticatedUserResponse User);

public sealed record CurrentUserResponse(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified,
    DateTime? LastLoginAtUtc);

using System.Text.Json.Serialization;

namespace DPV_BACKEND.Contracts.Identity.Responses;

public sealed record RequestRegisterOtpResponse(
    string Email,
    int OtpExpiresInSeconds,
    int ResendAfterSeconds,
    DateTime RegistrationExpiresAtUtc,
    string Message);

public sealed record VerifyRegisterOtpResponse(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified,
    string Message);

public sealed record ResendRegisterOtpResponse(
    string Email,
    int OtpExpiresInSeconds,
    int ResendAfterSeconds,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    int? RemainingResends,
    string Message);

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

public sealed record RoleWorkspaceAccessResponse(
    string RoleCode,
    string RoleDisplayName,
    string AccountId,
    string Username,
    IReadOnlyList<string> ActiveRoles);

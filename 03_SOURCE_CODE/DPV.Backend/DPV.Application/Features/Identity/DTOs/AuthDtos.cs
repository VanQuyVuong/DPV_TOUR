namespace DPV.Application.Features.Identity.DTOs;

public sealed record RequestRegisterOtpResultDto(
    string Email,
    int OtpExpiresInSeconds,
    int ResendAfterSeconds,
    DateTime RegistrationExpiresAtUtc,
    string Message);

public sealed record VerifyRegisterOtpResultDto(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified,
    string Message);

public sealed record ResendRegisterOtpResultDto(
    string Email,
    int OtpExpiresInSeconds,
    int ResendAfterSeconds,
    int? RemainingResends,
    string Message);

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

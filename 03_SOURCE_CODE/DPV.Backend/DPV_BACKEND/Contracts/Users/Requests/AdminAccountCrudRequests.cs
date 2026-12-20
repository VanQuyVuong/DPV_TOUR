namespace DPV_BACKEND.Contracts.Users.Requests;

public sealed record CreateAdminAccountRequest(
    string Username,
    string Email,
    string Password,
    string? PhoneNumber,
    string? FullName,
    IReadOnlyList<string> RoleCodes);

public sealed record UpdateAdminAccountRequest(
    string Email,
    string? PhoneNumber,
    string? NewPassword,
    string? FullName);

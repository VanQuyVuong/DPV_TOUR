namespace DPV.Application.Common.Interfaces;

public sealed record CreateAdminAccountRecord(
    string Username,
    string NormalizedEmail,
    string PasswordHash,
    string? PhoneNumber,
    string? FullName,
    IReadOnlyList<string> RoleCodes,
    string? CreatedByAccountId,
    DateTime CreatedAtUtc);

public sealed record AdminAccountCrudResultDto(
    string AccountId,
    string Username,
    string Email,
    string Status,
    string? PhoneNumber,
    IReadOnlyList<string> Roles,
    string? StaffFullName,
    DateTime OccurredAtUtc,
    string Message);

public sealed record UpdateAdminAccountRecord(
    string Email,
    string? PhoneNumber,
    string? NewPasswordHash,
    string? FullName,
    DateTime UpdatedAtUtc);

public sealed record AdminRoleCrudResultDto(
    string RoleId,
    string RoleCode,
    string RoleName,
    string? Description,
    string Message);

public interface IAdminCrudRepository
{
    Task<AdminAccountCrudResultDto> CreateAccountAsync(
        CreateAdminAccountRecord record,
        CancellationToken cancellationToken = default);

    Task<AdminAccountCrudResultDto?> UpdateAccountAsync(
        string accountId,
        UpdateAdminAccountRecord record,
        CancellationToken cancellationToken = default);

    Task<(bool Deleted, string? Username, string? Email)> DeleteAccountAsync(
        string accountId,
        CancellationToken cancellationToken = default);

    Task<AdminRoleCrudResultDto> CreateRoleAsync(
        string roleCode,
        string roleName,
        string? description,
        CancellationToken cancellationToken = default);

    Task<AdminRoleCrudResultDto?> UpdateRoleAsync(
        string roleId,
        string roleName,
        string? description,
        CancellationToken cancellationToken = default);

    Task<(bool Deleted, string? RoleCode)> DeleteRoleAsync(
        string roleId,
        CancellationToken cancellationToken = default);
}

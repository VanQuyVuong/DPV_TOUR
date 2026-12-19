using System.Text.RegularExpressions;
using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;

namespace DPV.Application.Features.RolesAndPermissions.Commands;

public sealed record CreateAdminRoleCommand(
    string RoleCode,
    string RoleName,
    string? Description,
    string? IpAddress,
    string? CorrelationId);

public sealed record UpdateAdminRoleCommand(
    string RoleId,
    string RoleName,
    string? Description,
    string? IpAddress,
    string? CorrelationId);

public sealed record DeleteAdminRoleCommand(
    string RoleId,
    string? IpAddress,
    string? CorrelationId);

public sealed class AdminRoleCrudCommandHandler
{
    private static readonly Regex RoleCodeRegex = new("^[A-Z][A-Z0-9_]{1,39}$", RegexOptions.Compiled);

    private readonly IAdminCrudRepository _crudRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AdminRoleCrudCommandHandler(
        IAdminCrudRepository crudRepository,
        ISystemAuditLogRepository auditLogRepository,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _crudRepository = crudRepository ?? throw new ArgumentNullException(nameof(crudRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AdminRoleCrudResultDto> CreateAsync(
        CreateAdminRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var code = command.RoleCode?.Trim().ToUpperInvariant() ?? string.Empty;
        var name = command.RoleName?.Trim() ?? string.Empty;
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        if (!RoleCodeRegex.IsMatch(code))
        {
            errors["roleCode"] = ["Mã vai trò phải viết HOA, bắt đầu bằng chữ cái, dài 2–40 ký tự (chỉ gồm A-Z, 0-9, _)."];
        }
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 100)
        {
            errors["roleName"] = ["Tên vai trò phải có từ 2 đến 100 ký tự."];
        }
        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }

        var created = await _crudRepository.CreateRoleAsync(
            code,
            name,
            string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            cancellationToken);

        await _auditLogRepository.CreateAsync(
            new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: _currentUserService.AccountId,
                action: "CREATE_ROLE",
                tableName: "VAI_TRO",
                recordId: created.RoleId,
                oldData: null,
                newData: new Dictionary<string, string?>
                {
                    ["ma_vai_tro"] = created.RoleCode,
                    ["ten_vai_tro"] = created.RoleName
                },
                ipAddress: command.IpAddress,
                createdAtUtc: _dateTimeProvider.UtcNow,
                resourceType: "VAI_TRO",
                resourceId: created.RoleId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: command.CorrelationId),
            cancellationToken);

        return created;
    }

    public async Task<AdminRoleCrudResultDto> UpdateAsync(
        UpdateAdminRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var name = command.RoleName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 100)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["roleName"] = ["Tên vai trò phải có từ 2 đến 100 ký tự."]
            });
        }

        var updated = await _crudRepository.UpdateRoleAsync(
            command.RoleId.Trim(),
            name,
            string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            cancellationToken);

        if (updated is null)
        {
            throw new NotFoundAppException("ROLE_NOT_FOUND", "Không tìm thấy vai trò cần cập nhật.");
        }

        await _auditLogRepository.CreateAsync(
            new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: _currentUserService.AccountId,
                action: "UPDATE_ROLE",
                tableName: "VAI_TRO",
                recordId: updated.RoleId,
                oldData: null,
                newData: new Dictionary<string, string?>
                {
                    ["ma_vai_tro"] = updated.RoleCode,
                    ["ten_vai_tro"] = updated.RoleName
                },
                ipAddress: command.IpAddress,
                createdAtUtc: _dateTimeProvider.UtcNow,
                resourceType: "VAI_TRO",
                resourceId: updated.RoleId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: command.CorrelationId),
            cancellationToken);

        return updated;
    }

    public async Task DeleteAsync(
        DeleteAdminRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (deleted, roleCode) = await _crudRepository.DeleteRoleAsync(command.RoleId.Trim(), cancellationToken);
        if (!deleted)
        {
            throw new NotFoundAppException("ROLE_NOT_FOUND", "Không tìm thấy vai trò cần xóa.");
        }

        await _auditLogRepository.CreateAsync(
            new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: _currentUserService.AccountId,
                action: "DELETE_ROLE",
                tableName: "VAI_TRO",
                recordId: command.RoleId.Trim(),
                oldData: new Dictionary<string, string?> { ["ma_vai_tro"] = roleCode },
                newData: null,
                ipAddress: command.IpAddress,
                createdAtUtc: _dateTimeProvider.UtcNow,
                resourceType: "VAI_TRO",
                resourceId: command.RoleId.Trim(),
                result: SystemAuditLog.ResultSuccess,
                correlationId: command.CorrelationId),
            cancellationToken);
    }
}

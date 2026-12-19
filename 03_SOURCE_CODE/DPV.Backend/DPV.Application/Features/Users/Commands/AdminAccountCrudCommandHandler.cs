using System.Text.RegularExpressions;
using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Users.Commands;

public sealed record CreateAdminAccountCommand(
    string Username,
    string Email,
    string Password,
    string? PhoneNumber,
    string? FullName,
    IReadOnlyList<string> RoleCodes,
    string? IpAddress,
    string? CorrelationId);

public sealed record UpdateAdminAccountCommand(
    string AccountId,
    string Email,
    string? PhoneNumber,
    string? NewPassword,
    string? FullName,
    string? IpAddress,
    string? CorrelationId);

public sealed record DeleteAdminAccountCommand(
    string AccountId,
    string? IpAddress,
    string? CorrelationId);

public sealed class AdminAccountCrudCommandHandler
{
    private static readonly Regex UsernameRegex = new("^[a-zA-Z0-9._-]{3,50}$", RegexOptions.Compiled);

    private readonly IAdminCrudRepository _crudRepository;
    private readonly IAdminAccountRepository _adminAccountRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AdminAccountCrudCommandHandler(
        IAdminCrudRepository crudRepository,
        IAdminAccountRepository adminAccountRepository,
        IAccountRepository accountRepository,
        IPasswordHasher passwordHasher,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _crudRepository = crudRepository ?? throw new ArgumentNullException(nameof(crudRepository));
        _adminAccountRepository = adminAccountRepository ?? throw new ArgumentNullException(nameof(adminAccountRepository));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AdminAccountCrudResultDto> CreateAsync(
        CreateAdminAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var username = command.Username?.Trim() ?? string.Empty;
        var email = command.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = command.Password ?? string.Empty;
        var roleCodes = (command.RoleCodes ?? [])
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim().ToUpperInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (!UsernameRegex.IsMatch(username))
        {
            errors["username"] = ["Tên đăng nhập phải dài 3–50 ký tự (chữ, số, '.', '_', '-')."];
        }
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || email.Length > 150)
        {
            errors["email"] = ["Địa chỉ email không hợp lệ."];
        }
        if (password.Length < 6 || password.Length > 100)
        {
            errors["password"] = ["Mật khẩu phải có từ 6 đến 100 ký tự."];
        }
        if (roleCodes.Count == 0)
        {
            errors["roleCodes"] = ["Vui lòng chọn ít nhất một vai trò cho tài khoản."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }

        var now = _dateTimeProvider.UtcNow;
        var passwordHash = _passwordHasher.Hash(password);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var created = await _crudRepository.CreateAccountAsync(
                new CreateAdminAccountRecord(
                    Username: username,
                    NormalizedEmail: email,
                    PasswordHash: passwordHash,
                    PhoneNumber: string.IsNullOrWhiteSpace(command.PhoneNumber) ? null : command.PhoneNumber.Trim(),
                    FullName: string.IsNullOrWhiteSpace(command.FullName) ? null : command.FullName.Trim(),
                    RoleCodes: roleCodes,
                    CreatedByAccountId: _currentUserService.AccountId,
                    CreatedAtUtc: now),
                ct);

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: "CREATE_ACCOUNT",
                    tableName: "TAI_KHOAN",
                    recordId: created.AccountId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["ten_dang_nhap"] = created.Username,
                        ["email"] = created.Email,
                        ["vai_tro"] = string.Join(",", created.Roles)
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: "TAI_KHOAN",
                    resourceId: created.AccountId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                ct);

            return created;
        }, cancellationToken);
    }

    public async Task<AdminAccountCrudResultDto> UpdateAsync(
        UpdateAdminAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
        var email = command.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || email.Length > 150)
        {
            errors["email"] = ["Địa chỉ email không hợp lệ."];
        }
        if (!string.IsNullOrEmpty(command.NewPassword) && (command.NewPassword.Length < 6 || command.NewPassword.Length > 100))
        {
            errors["newPassword"] = ["Mật khẩu mới phải có từ 6 đến 100 ký tự."];
        }
        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }

        var now = _dateTimeProvider.UtcNow;
        var newHash = string.IsNullOrEmpty(command.NewPassword)
            ? null
            : _passwordHasher.Hash(command.NewPassword);

        var updated = await _crudRepository.UpdateAccountAsync(
            command.AccountId.Trim(),
            new UpdateAdminAccountRecord(
                Email: email,
                PhoneNumber: string.IsNullOrWhiteSpace(command.PhoneNumber) ? null : command.PhoneNumber.Trim(),
                NewPasswordHash: newHash,
                FullName: string.IsNullOrWhiteSpace(command.FullName) ? null : command.FullName.Trim(),
                UpdatedAtUtc: now),
            cancellationToken);

        if (updated is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản cần cập nhật.");
        }

        await _auditLogRepository.CreateAsync(
            new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: _currentUserService.AccountId,
                action: "UPDATE_ACCOUNT",
                tableName: "TAI_KHOAN",
                recordId: updated.AccountId,
                oldData: null,
                newData: new Dictionary<string, string?>
                {
                    ["email"] = updated.Email,
                    ["so_dien_thoai"] = updated.PhoneNumber,
                    ["doi_mat_khau"] = newHash is not null ? "true" : "false"
                },
                ipAddress: command.IpAddress,
                createdAtUtc: now,
                resourceType: "TAI_KHOAN",
                resourceId: updated.AccountId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: command.CorrelationId),
            cancellationToken);

        return updated;
    }

    public async Task DeleteAsync(
        DeleteAdminAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var targetId = command.AccountId.Trim();
        if (string.Equals(targetId, _currentUserService.AccountId, StringComparison.Ordinal))
        {
            throw new ConflictAppException("CANNOT_DELETE_SELF", "Không thể tự xóa tài khoản quản trị đang đăng nhập.");
        }

        var now = _dateTimeProvider.UtcNow;
        var detail = await _adminAccountRepository.GetAccountDetailByIdAsync(targetId, now, cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản cần xóa.");
        }

        var isActiveAdmin = string.Equals(detail.Status, Account.ActiveStatus, StringComparison.Ordinal) &&
            detail.ActiveRoles.Any(r => string.Equals(r.RoleCode, Role.AdminRoleCode, StringComparison.Ordinal));
        if (isActiveAdmin)
        {
            var activeAdminCount = await _adminAccountRepository.CountActiveAccountsWithRoleAsync(
                Role.AdminRoleCode, now, cancellationToken);
            if (activeAdminCount <= 1)
            {
                throw new ConflictAppException(
                    "CANNOT_DELETE_LAST_ADMIN",
                    "Không thể xóa tài khoản ADMIN hoạt động cuối cùng của hệ thống.");
            }
        }

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var (deleted, username, email) = await _crudRepository.DeleteAccountAsync(targetId, ct);
            if (!deleted)
            {
                throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản cần xóa.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: "DELETE_ACCOUNT",
                    tableName: "TAI_KHOAN",
                    recordId: targetId,
                    oldData: new Dictionary<string, string?>
                    {
                        ["ten_dang_nhap"] = username,
                        ["email"] = email
                    },
                    newData: null,
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: "TAI_KHOAN",
                    resourceId: targetId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                ct);

            return true;
        }, cancellationToken);
    }
}

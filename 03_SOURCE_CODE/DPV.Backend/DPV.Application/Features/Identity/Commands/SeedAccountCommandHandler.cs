using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Identity.Commands;

public sealed record SeedAccountCommand(
    string Username,
    string Email,
    string PlainPassword,
    IReadOnlyList<string> RoleCodes,
    string Reason);

public sealed record SeedAccountResultDto(
    bool Created,
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Message);

/// <summary>
/// Idempotent Application use case for bootstrapping the initial ADMIN account (--seed-admin)
/// or optional local demo role accounts (--seed-demo-users).
/// Creates TAI_KHOAN and TAI_KHOAN_VAI_TRO atomically inside a MongoDB Replica Set transaction
/// using the application's IPasswordHasher. Does NOT create HO_SO_NHAN_SU or KHACH_HANG.
/// </summary>
public sealed class SeedAccountCommandHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public SeedAccountCommandHandler(
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<SeedAccountResultDto> HandleAsync(
        SeedAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        IdentityValidators.ValidateRequestRegisterOtp(
            new RequestRegisterOtpCommand(command.Username, command.Email, command.PlainPassword));

        if (command.RoleCodes is null || command.RoleCodes.Count == 0)
        {
            throw new BadRequestAppException("INVALID_ROLE_CODES", "Danh sách vai trò seed không được để trống.");
        }

        var distinctRoles = command.RoleCodes
            .Select(r => r?.Trim() ?? string.Empty)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var roleCode in distinctRoles)
        {
            if (!Role.IsOfficialRoleCode(roleCode))
            {
                throw new BadRequestAppException(
                    "INVALID_ROLE_CODE",
                    $"Mã vai trò '{roleCode}' không thuộc 5 vai trò chính thức của Schema V2.");
            }
        }

        var username = command.Username.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var utcNow = _dateTimeProvider.UtcNow;

        // Idempotent pre-check: skip cleanly if username or email already exists (never overwrite).
        var existingByUsername = await _accountRepository.GetByUsernameAsync(username, cancellationToken);
        if (existingByUsername is not null)
        {
            var existingRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
                existingByUsername.Id, utcNow, cancellationToken);
            return new SeedAccountResultDto(
                Created: false,
                AccountId: existingByUsername.Id,
                Username: existingByUsername.Username,
                Email: existingByUsername.Email,
                Roles: existingRoles,
                Message: $"Bỏ qua: tên đăng nhập '{username}' đã tồn tại (không ghi đè).");
        }

        var existingByEmail = await _accountRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingByEmail is not null)
        {
            var existingRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
                existingByEmail.Id, utcNow, cancellationToken);
            return new SeedAccountResultDto(
                Created: false,
                AccountId: existingByEmail.Id,
                Username: existingByEmail.Username,
                Email: existingByEmail.Email,
                Roles: existingRoles,
                Message: $"Bỏ qua: email '{normalizedEmail}' đã tồn tại (không ghi đè).");
        }

        var passwordHash = _passwordHasher.Hash(command.PlainPassword);
        var reason = string.IsNullOrWhiteSpace(command.Reason)
            ? "Khởi tạo tài khoản qua Backend CLI Seed"
            : command.Reason.Trim();

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var txNow = _dateTimeProvider.UtcNow;

            var raceByUsername = await _accountRepository.GetByUsernameAsync(username, ct);
            if (raceByUsername is not null)
            {
                var roles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(raceByUsername.Id, txNow, ct);
                return new SeedAccountResultDto(
                    Created: false,
                    AccountId: raceByUsername.Id,
                    Username: raceByUsername.Username,
                    Email: raceByUsername.Email,
                    Roles: roles,
                    Message: $"Bỏ qua: tên đăng nhập '{username}' đã tồn tại.");
            }

            var raceByEmail = await _accountRepository.GetByEmailAsync(normalizedEmail, ct);
            if (raceByEmail is not null)
            {
                var roles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(raceByEmail.Id, txNow, ct);
                return new SeedAccountResultDto(
                    Created: false,
                    AccountId: raceByEmail.Id,
                    Username: raceByEmail.Username,
                    Email: raceByEmail.Email,
                    Roles: roles,
                    Message: $"Bỏ qua: email '{normalizedEmail}' đã tồn tại.");
            }

            var resolvedRoles = new List<Role>(distinctRoles.Count);
            foreach (var roleCode in distinctRoles)
            {
                var role = await _roleRepository.GetByCodeAsync(roleCode, ct)
                    ?? throw new InvalidOperationException(
                        $"Không tìm thấy vai trò '{roleCode}' trong collection VAI_TRO. Vui lòng chạy 04_DATABASE/seed/01_seed_reference_data.js trước.");
                resolvedRoles.Add(role);
            }

            var account = Account.CreateSeededAccount(
                id: _accountRepository.GenerateId(),
                username: username,
                normalizedEmail: normalizedEmail,
                passwordHash: passwordHash,
                utcNow: txNow);

            await _accountRepository.CreateAsync(account, ct);

            foreach (var role in resolvedRoles)
            {
                var assignment = new AccountRoleAssignment(
                    id: _roleRepository.GenerateAssignmentId(),
                    accountId: account.Id,
                    roleId: role.Id,
                    assignedAtUtc: txNow,
                    endedAtUtc: null,
                    assignedByAccountId: null,
                    reason: reason);
                await _roleRepository.AssignRoleAsync(assignment, ct);
            }

            return new SeedAccountResultDto(
                Created: true,
                AccountId: account.Id,
                Username: account.Username,
                Email: account.Email,
                Roles: resolvedRoles.Select(r => r.Code).OrderBy(c => c, StringComparer.Ordinal).ToList(),
                Message: $"Đã tạo mới tài khoản '{account.Username}' ({string.Join(", ", distinctRoles)}) trong MongoDB Transaction.");
        }, cancellationToken);
    }
}

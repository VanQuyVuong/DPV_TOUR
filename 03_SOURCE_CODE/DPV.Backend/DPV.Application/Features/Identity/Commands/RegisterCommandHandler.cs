using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;
using DPV.Application.Features.Identity.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Identity.Commands;

public sealed record RegisterCommand(
    string Username,
    string Email,
    string Password);

public sealed class RegisterCommandHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ITransactionUnitOfWork _transactionUnitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterCommandHandler(
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        ITransactionUnitOfWork transactionUnitOfWork,
        IPasswordHasher passwordHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _transactionUnitOfWork = transactionUnitOfWork ?? throw new ArgumentNullException(nameof(transactionUnitOfWork));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<RegisterResultDto> HandleAsync(
        RegisterCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        IdentityValidators.ValidateRegister(command);

        var normalizedUsername = command.Username.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();

        if (await _accountRepository.ExistsByUsernameAsync(normalizedUsername, cancellationToken))
        {
            throw new ConflictAppException("USERNAME_ALREADY_EXISTS", "Tên đăng nhập đã tồn tại.");
        }

        if (await _accountRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new ConflictAppException("EMAIL_ALREADY_EXISTS", "Email đã được đăng ký.");
        }

        // Public registration always assigns the fixed KHACH_HANG role from VAI_TRO.
        var customerRole = await _roleRepository.GetByCodeAsync(Role.CustomerRoleCode, cancellationToken);
        if (customerRole is null)
        {
            throw new InvalidOperationException(
                $"Vai trò mặc định '{Role.CustomerRoleCode}' chưa được khởi tạo trong collection VAI_TRO.");
        }

        var passwordHash = _passwordHasher.Hash(command.Password);
        var utcNow = _dateTimeProvider.UtcNow;

        var account = Account.CreateForPublicRegistration(
            id: _accountRepository.GenerateId(),
            username: normalizedUsername,
            normalizedEmail: normalizedEmail,
            passwordHash: passwordHash,
            utcNow: utcNow);

        var roleAssignment = new AccountRoleAssignment(
            id: _roleRepository.GenerateAssignmentId(),
            accountId: account.Id,
            roleId: customerRole.Id,
            assignedAtUtc: utcNow,
            endedAtUtc: null,
            assignedByAccountId: null,
            reason: "Public customer registration");

        // Atomic MongoDB Transaction: both TAI_KHOAN and TAI_KHOAN_VAI_TRO succeed or rollback together.
        // Customer profile (KHACH_HANG) is intentionally NOT created here; Booking handles it on first booking.
        return await _transactionUnitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _accountRepository.CreateAsync(account, ct);
            await _roleRepository.AssignRoleAsync(roleAssignment, ct);

            return new RegisterResultDto(
                AccountId: account.Id,
                Username: account.Username,
                Email: account.Email,
                Roles: [customerRole.Code],
                Status: account.Status,
                EmailVerified: account.IsEmailVerified);
        }, cancellationToken);
    }
}

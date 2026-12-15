using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;
using DPV.Application.Features.Identity.Validators;

namespace DPV.Application.Features.Identity.Commands;

public sealed record LoginCommand(
    string Username,
    string Password);

public sealed class LoginCommandHandler
{
    public const int MaxFailedLoginAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoginCommandHandler(
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<LoginResultDto> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        IdentityValidators.ValidateLogin(command.Username, command.Password);

        var normalizedUsername = command.Username.Trim();
        var account = await _accountRepository.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (account is null)
        {
            throw new UnauthorizedAppException("INVALID_CREDENTIALS", "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        // Only accounts with trang_thai == "HOAT_DONG" may sign in.
        if (!account.IsActive())
        {
            throw new ForbiddenAppException("ACCOUNT_NOT_ACTIVE", "Tài khoản hiện không ở trạng thái hoạt động.");
        }

        var utcNow = _dateTimeProvider.UtcNow;

        // Temporary lockout check using khoa_den without altering business trang_thai.
        if (account.IsLocked(utcNow))
        {
            throw new LockedAppException(
                "ACCOUNT_LOCKED",
                "Tài khoản đang tạm khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau.",
                account.LockedUntilUtc);
        }

        var passwordValid = _passwordHasher.Verify(command.Password, account.PasswordHash);
        if (!passwordValid)
        {
            var lockedNow = account.RecordFailedLogin(utcNow, MaxFailedLoginAttempts, LockoutDuration);
            await _accountRepository.UpdateLoginStateAsync(account, cancellationToken);

            if (lockedNow)
            {
                throw new LockedAppException(
                    "ACCOUNT_LOCKED",
                    "Tài khoản đã bị tạm khóa 15 phút do nhập sai mật khẩu 5 lần liên tiếp.",
                    account.LockedUntilUtc);
            }

            throw new UnauthorizedAppException("INVALID_CREDENTIALS", "Tên đăng nhập hoặc mật khẩu không đúng.");
        }

        account.RecordSuccessfulLogin(utcNow);
        await _accountRepository.UpdateLoginStateAsync(account, cancellationToken);

        var activeRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
            account.Id,
            utcNow,
            cancellationToken);

        var tokenResult = _tokenService.GenerateAccessToken(account, activeRoles);

        return new LoginResultDto(
            AccessToken: tokenResult.AccessToken,
            TokenType: "Bearer",
            ExpiresInSeconds: tokenResult.ExpiresInSeconds,
            User: new AuthenticatedUserDto(
                AccountId: account.Id,
                Username: account.Username,
                Email: account.Email,
                Roles: activeRoles,
                Status: account.Status,
                EmailVerified: account.IsEmailVerified));
    }
}

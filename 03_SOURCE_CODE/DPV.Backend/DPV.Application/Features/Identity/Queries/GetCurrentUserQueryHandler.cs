using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;

namespace DPV.Application.Features.Identity.Queries;

public sealed record GetCurrentUserQuery;

public sealed class GetCurrentUserQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetCurrentUserQueryHandler(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<CurrentUserDto> HandleAsync(
        GetCurrentUserQuery _,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để truy cập tài nguyên này.");
        }

        var account = await _accountRepository.GetByIdAsync(_currentUserService.AccountId, cancellationToken);
        if (account is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
        }

        if (!account.IsActive())
        {
            throw new ForbiddenAppException("ACCOUNT_NOT_ACTIVE", "Tài khoản hiện không ở trạng thái hoạt động.");
        }

        var activeRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
            account.Id,
            _dateTimeProvider.UtcNow,
            cancellationToken);

        return new CurrentUserDto(
            AccountId: account.Id,
            Username: account.Username,
            Email: account.Email,
            Roles: activeRoles,
            Status: account.Status,
            EmailVerified: account.IsEmailVerified,
            LastLoginAtUtc: account.LastLoginAtUtc);
    }
}

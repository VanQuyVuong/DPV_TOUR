using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Users.Queries;

public sealed record GetAdminSelfProfileQuery;

/// <summary>
/// Loads the authenticated ADMIN's own account profile, active roles, optional HO_SO_NHAN_SU record,
/// and privileged account provisioning policy. Identity is derived strictly from ICurrentUserService.
/// </summary>
public sealed class GetAdminSelfProfileQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAdminProfileRepository _adminProfileRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetAdminSelfProfileQueryHandler(
        ICurrentUserService currentUserService,
        IAdminProfileRepository adminProfileRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _adminProfileRepository = adminProfileRepository ?? throw new ArgumentNullException(nameof(adminProfileRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AdminSelfProfileDto> HandleAsync(
        GetAdminSelfProfileQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để truy cập hồ sơ quản trị.");
        }

        var profile = await _adminProfileRepository.GetAdminSelfProfileAsync(
            _currentUserService.AccountId,
            _dateTimeProvider.UtcNow,
            cancellationToken);

        if (profile is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản quản trị.");
        }

        if (!string.Equals(profile.Account.Status, Account.ActiveStatus, StringComparison.Ordinal))
        {
            throw new ForbiddenAppException("ACCOUNT_NOT_ACTIVE", "Tài khoản quản trị hiện không ở trạng thái hoạt động.");
        }

        return profile;
    }
}

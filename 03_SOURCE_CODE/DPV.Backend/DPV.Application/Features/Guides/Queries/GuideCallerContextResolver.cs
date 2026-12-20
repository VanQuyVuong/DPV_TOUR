using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Guides.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Guides.Queries;

internal static class GuideCallerContextResolver
{
    public static async Task<GuideStaffProfileSummaryDto?> ResolveGuideProfileOrNullAsync(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IGuideScheduleRepository guideScheduleRepository,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(currentUserService.AccountId))
        {
            throw new UnauthorizedAppException(
                "UNAUTHORIZED",
                "Yêu cầu xác thực để truy cập phân hệ Hướng dẫn viên.");
        }

        var account = await accountRepository.GetByIdAsync(currentUserService.AccountId, cancellationToken);
        if (account is null || !account.IsActive())
        {
            throw new ForbiddenAppException(
                "ACCOUNT_NOT_ACTIVE",
                "Tài khoản hiện không ở trạng thái hoạt động.");
        }

        var activeRoles = await roleRepository.GetActiveRoleCodesByAccountIdAsync(
            account.Id,
            dateTimeProvider.UtcNow,
            cancellationToken);

        if (!activeRoles.Contains(Role.GuideRoleCode, StringComparer.Ordinal))
        {
            throw new ForbiddenAppException(
                "GUIDE_ROLE_REQUIRED",
                "Tài khoản không có vai trò HDV đang hiệu lực.");
        }

        return await guideScheduleRepository.GetGuideProfileByAccountIdAsync(
            account.Id,
            cancellationToken);
    }
}

using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;

namespace DPV.Application.Features.Departments.Queries;

/// <summary>
/// Resolves the authenticated TRUONG_BAN caller's active staff profile and assigned department scope
/// strictly from server-side authentication context and MongoDB assignments.
/// </summary>
public sealed class ResolveDepartmentHeadScopeService
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDepartmentHeadScopeRepository _scopeRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ResolveDepartmentHeadScopeService(
        ICurrentUserService currentUserService,
        IDepartmentHeadScopeRepository scopeRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _scopeRepository = scopeRepository ?? throw new ArgumentNullException(nameof(scopeRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<DepartmentHeadScopeDto> ResolveRequiredScopeAsync(
        CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để thực hiện thao tác này.");
        }

        var scope = await _scopeRepository.GetActiveScopeByAccountIdAsync(
            _currentUserService.AccountId,
            _dateTimeProvider.UtcNow,
            cancellationToken);

        if (scope is null || scope.Departments.Count == 0)
        {
            throw new ForbiddenAppException(
                "DEPARTMENT_SCOPE_NOT_ASSIGNED",
                "Tài khoản Trưởng ban chưa có hồ sơ nhân sự hoạt động hoặc chưa được phân công phụ trách phòng ban nào.");
        }

        return scope;
    }

    public static IReadOnlyList<string> FilterDepartmentIds(
        DepartmentHeadScopeDto scope,
        string? requestedDepartmentId)
    {
        if (string.IsNullOrWhiteSpace(requestedDepartmentId))
        {
            return scope.DepartmentIds;
        }

        if (!scope.ContainsDepartment(requestedDepartmentId))
        {
            throw new ForbiddenAppException(
                "DEPARTMENT_SCOPE_FORBIDDEN",
                "Bạn không có quyền truy cập dữ liệu của phòng ban ngoài phạm vi được phân công.");
        }

        return [requestedDepartmentId];
    }
}

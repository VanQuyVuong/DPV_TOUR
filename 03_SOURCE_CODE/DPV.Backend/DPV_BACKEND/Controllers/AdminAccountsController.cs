using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Queries;
using DPV.Application.Features.Users.Validators;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Users.Requests;
using DPV_BACKEND.Contracts.Users.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// ADM-01 Account Management endpoints protected strictly by JWT authentication and live ADMIN policy.
/// Never returns password hashes or authentication secrets.
/// </summary>
[ApiController]
[Route("api/v1/admin/accounts")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminAccountsController : ControllerBase
{
    private readonly GetAccountsQueryHandler _getAccountsHandler;
    private readonly GetAccountDetailQueryHandler _getAccountDetailHandler;
    private readonly UpdateAccountStatusCommandHandler _updateAccountStatusHandler;
    private readonly AdminAccountCrudCommandHandler _crudHandler;

    public AdminAccountsController(
        GetAccountsQueryHandler getAccountsHandler,
        GetAccountDetailQueryHandler getAccountDetailHandler,
        UpdateAccountStatusCommandHandler updateAccountStatusHandler,
        AdminAccountCrudCommandHandler crudHandler)
    {
        _getAccountsHandler = getAccountsHandler;
        _getAccountDetailHandler = getAccountDetailHandler;
        _updateAccountStatusHandler = updateAccountStatusHandler;
        _crudHandler = crudHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedAccountsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedAccountsResponse>> GetAccounts(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] string? status,
        [FromQuery] int page = AdminAccountValidators.DefaultPage,
        [FromQuery] int pageSize = AdminAccountValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _getAccountsHandler.HandleAsync(
            new GetAccountsQuery(search, role, status, page, pageSize),
            cancellationToken);

        var items = result.Items
            .Select(item => new AdminAccountSummaryResponse(
                AccountId: item.AccountId,
                Username: item.Username,
                Email: item.Email,
                Status: item.Status,
                EmailVerified: item.EmailVerified,
                PhoneNumber: item.PhoneNumber,
                Roles: item.Roles,
                IsTemporarilyLocked: item.IsTemporarilyLocked,
                LockedUntilUtc: item.LockedUntilUtc,
                LastLoginAtUtc: item.LastLoginAtUtc,
                CreatedAtUtc: item.CreatedAtUtc,
                UpdatedAtUtc: item.UpdatedAtUtc,
                StaffName: item.StaffName,
                DepartmentAssignments: (item.DepartmentAssignments ?? Array.Empty<AdminAccountDepartmentAssignmentDto>())
                    .Select(assignment => new AdminAccountDepartmentAssignmentResponse(
                        DepartmentId: assignment.DepartmentId,
                        DepartmentCode: assignment.DepartmentCode,
                        DepartmentName: assignment.DepartmentName,
                        DepartmentStatus: assignment.DepartmentStatus,
                        Position: assignment.Position,
                        AssignedAtUtc: assignment.AssignedAtUtc))
                    .ToList()))
            .ToList();

        return Ok(new PagedAccountsResponse(
            Items: items,
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("{accountId}")]
    [ProducesResponseType(typeof(AdminAccountDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminAccountDetailResponse>> GetAccountDetail(
        [FromRoute] string accountId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _getAccountDetailHandler.HandleAsync(
            new GetAccountDetailQuery(accountId),
            cancellationToken);

        return Ok(new AdminAccountDetailResponse(
            AccountId: detail.AccountId,
            Username: detail.Username,
            Email: detail.Email,
            Status: detail.Status,
            EmailVerified: detail.EmailVerified,
            PhoneNumber: detail.PhoneNumber,
            FailedLoginCount: detail.FailedLoginCount,
            IsTemporarilyLocked: detail.IsTemporarilyLocked,
            LockedUntilUtc: detail.LockedUntilUtc,
            LastLoginAtUtc: detail.LastLoginAtUtc,
            CreatedAtUtc: detail.CreatedAtUtc,
            UpdatedAtUtc: detail.UpdatedAtUtc,
            ActiveRoles: detail.ActiveRoles
                .Select(r => new AdminAccountRoleResponse(
                    RoleCode: r.RoleCode,
                    RoleName: r.RoleName,
                    AssignedAtUtc: r.AssignedAtUtc,
                    EndsAtUtc: r.EndsAtUtc))
                .ToList(),
            StaffProfile: detail.StaffProfile is null
                ? null
                : new LinkedStaffProfileResponse(
                    StaffProfileId: detail.StaffProfile.StaffProfileId,
                    StaffCode: detail.StaffProfile.StaffCode,
                    FullName: detail.StaffProfile.FullName,
                    PhoneNumber: detail.StaffProfile.PhoneNumber,
                    Status: detail.StaffProfile.Status,
                    JoinedAtUtc: detail.StaffProfile.JoinedAtUtc,
                    DepartmentAssignments: (detail.StaffProfile.DepartmentAssignments ?? Array.Empty<AdminAccountDepartmentAssignmentDto>())
                        .Select(assignment => new AdminAccountDepartmentAssignmentResponse(
                            DepartmentId: assignment.DepartmentId,
                            DepartmentCode: assignment.DepartmentCode,
                            DepartmentName: assignment.DepartmentName,
                            DepartmentStatus: assignment.DepartmentStatus,
                            Position: assignment.Position,
                            AssignedAtUtc: assignment.AssignedAtUtc))
                        .ToList()),
            CustomerProfile: detail.CustomerProfile is null
                ? null
                : new LinkedCustomerProfileResponse(
                    CustomerProfileId: detail.CustomerProfile.CustomerProfileId,
                    CustomerCode: detail.CustomerProfile.CustomerCode,
                    FullName: detail.CustomerProfile.FullName,
                    PhoneNumber: detail.CustomerProfile.PhoneNumber,
                    Nationality: detail.CustomerProfile.Nationality,
                    CreatedAtUtc: detail.CustomerProfile.CreatedAtUtc)));
    }

    [HttpPatch("{accountId}/status")]
    [ProducesResponseType(typeof(UpdateAccountStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UpdateAccountStatusResponse>> UpdateAccountStatus(
        [FromRoute] string accountId,
        [FromBody] UpdateAccountStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _updateAccountStatusHandler.HandleAsync(
            new UpdateAccountStatusCommand(
                AccountId: accountId,
                Status: request.Status,
                Reason: request.Reason,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(new UpdateAccountStatusResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            PreviousStatus: result.PreviousStatus,
            Status: result.Status,
            FailedLoginCount: result.FailedLoginCount,
            LockedUntilUtc: result.LockedUntilUtc,
            UpdatedAtUtc: result.UpdatedAtUtc,
            AuditLogId: result.AuditLogId,
            Message: result.Message));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAccount(
        [FromBody] CreateAdminAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _crudHandler.CreateAsync(
            new CreateAdminAccountCommand(
                Username: request.Username,
                Email: request.Email,
                Password: request.Password,
                PhoneNumber: request.PhoneNumber,
                FullName: request.FullName,
                RoleCodes: request.RoleCodes,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{accountId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAccount(
        [FromRoute] string accountId,
        [FromBody] UpdateAdminAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _crudHandler.UpdateAsync(
            new UpdateAdminAccountCommand(
                AccountId: accountId,
                Email: request.Email,
                PhoneNumber: request.PhoneNumber,
                NewPassword: request.NewPassword,
                FullName: request.FullName,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{accountId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAccount(
        [FromRoute] string accountId,
        CancellationToken cancellationToken = default)
    {
        await _crudHandler.DeleteAsync(
            new DeleteAdminAccountCommand(
                AccountId: accountId,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return NoContent();
    }
}

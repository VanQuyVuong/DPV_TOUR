using DPV.Application.Features.RolesAndPermissions.Commands;
using DPV.Application.Features.RolesAndPermissions.Queries;
using DPV.Application.Features.RolesAndPermissions.Validators;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.RolesAndPermissions.Requests;
using DPV_BACKEND.Contracts.RolesAndPermissions.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// ADM-02 Role Catalog & Account Role Assignment/Revocation endpoints.
/// Protected strictly by JWT authentication and live ADMIN authorization policy.
/// </summary>
[ApiController]
[Route("api/v1/admin")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminRolesController : ControllerBase
{
    private readonly GetRoleCatalogQueryHandler _getRoleCatalogHandler;
    private readonly GetAccountRoleAssignmentsQueryHandler _getAccountRolesHandler;
    private readonly AssignAccountRoleCommandHandler _assignRoleHandler;
    private readonly RevokeAccountRoleCommandHandler _revokeRoleHandler;
    private readonly AdminRoleCrudCommandHandler _roleCrudHandler;

    public AdminRolesController(
        GetRoleCatalogQueryHandler getRoleCatalogHandler,
        GetAccountRoleAssignmentsQueryHandler getAccountRolesHandler,
        AssignAccountRoleCommandHandler assignRoleHandler,
        RevokeAccountRoleCommandHandler revokeRoleHandler,
        AdminRoleCrudCommandHandler roleCrudHandler)
    {
        _getRoleCatalogHandler = getRoleCatalogHandler;
        _getAccountRolesHandler = getAccountRolesHandler;
        _assignRoleHandler = assignRoleHandler;
        _revokeRoleHandler = revokeRoleHandler;
        _roleCrudHandler = roleCrudHandler;
    }

    [HttpGet("roles")]
    [ProducesResponseType(typeof(AdminRoleCatalogResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminRoleCatalogResponse>> GetRoles(
        [FromQuery] bool includePermissions = true,
        CancellationToken cancellationToken = default)
    {
        var items = await _getRoleCatalogHandler.HandleAsync(
            new GetRoleCatalogQuery(includePermissions),
            cancellationToken);

        return Ok(new AdminRoleCatalogResponse(
            Items: items
                .Select(r => new AdminRoleCatalogItemResponse(
                    RoleId: r.RoleId,
                    RoleCode: r.RoleCode,
                    RoleName: r.RoleName,
                    Description: r.Description,
                    ActiveAccountCount: r.ActiveAccountCount,
                    TotalAssignedCount: r.TotalAssignedCount,
                    Permissions: r.Permissions
                        .Select(p => new AdminPermissionItemResponse(
                            PermissionId: p.PermissionId,
                            Code: p.Code,
                            Name: p.Name,
                            Group: p.Group,
                            Description: p.Description))
                        .ToList()))
                .ToList()));
    }

    [HttpPost("roles")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateRole(
        [FromBody] CreateAdminRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _roleCrudHandler.CreateAsync(
            new CreateAdminRoleCommand(
                RoleCode: request.RoleCode,
                RoleName: request.RoleName,
                Description: request.Description,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("roles/{roleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRole(
        [FromRoute] string roleId,
        [FromBody] UpdateAdminRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _roleCrudHandler.UpdateAsync(
            new UpdateAdminRoleCommand(
                RoleId: roleId,
                RoleName: request.RoleName,
                Description: request.Description,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("roles/{roleId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteRole(
        [FromRoute] string roleId,
        CancellationToken cancellationToken = default)
    {
        await _roleCrudHandler.DeleteAsync(
            new DeleteAdminRoleCommand(
                RoleId: roleId,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("accounts/{accountId}/roles")]
    [ProducesResponseType(typeof(AccountRoleAssignmentsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountRoleAssignmentsResponse>> GetAccountRoles(
        [FromRoute] string accountId,
        [FromQuery] int historyLimit = AdminRoleValidators.DefaultHistoryLimit,
        CancellationToken cancellationToken = default)
    {
        var result = await _getAccountRolesHandler.HandleAsync(
            new GetAccountRoleAssignmentsQuery(accountId, historyLimit),
            cancellationToken);

        return Ok(new AccountRoleAssignmentsResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            Email: result.Email,
            Status: result.Status,
            ActiveRoles: result.ActiveRoles
                .Select(r => new AccountActiveRoleItemResponse(
                    AssignmentId: r.AssignmentId,
                    RoleId: r.RoleId,
                    RoleCode: r.RoleCode,
                    RoleName: r.RoleName,
                    AssignedAtUtc: r.AssignedAtUtc,
                    EndsAtUtc: r.EndsAtUtc,
                    AssignedByAccountId: r.AssignedByAccountId,
                    AssignedByUsername: r.AssignedByUsername,
                    Reason: r.Reason))
                .ToList(),
            RoleHistory: result.RoleHistory
                .Select(h => new AccountRoleHistoryItemResponse(
                    HistoryId: h.HistoryId,
                    RoleId: h.RoleId,
                    RoleCode: h.RoleCode,
                    RoleName: h.RoleName,
                    Action: h.Action,
                    StartedAtUtc: h.StartedAtUtc,
                    EndedAtUtc: h.EndedAtUtc,
                    PerformedByAccountId: h.PerformedByAccountId,
                    PerformedByUsername: h.PerformedByUsername,
                    Reason: h.Reason,
                    CreatedAtUtc: h.CreatedAtUtc))
                .ToList()));
    }

    [HttpPost("accounts/{accountId}/roles")]
    [ProducesResponseType(typeof(AssignAccountRoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AssignAccountRoleResponse>> AssignAccountRole(
        [FromRoute] string accountId,
        [FromBody] AssignAccountRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _assignRoleHandler.HandleAsync(
            new AssignAccountRoleCommand(
                AccountId: accountId,
                RoleCode: request.RoleCode,
                Reason: request.Reason,
                EndsAtUtc: request.EndsAtUtc,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(new AssignAccountRoleResponse(
            AssignmentId: result.AssignmentId,
            AccountId: result.AccountId,
            Username: result.Username,
            RoleCode: result.RoleCode,
            RoleName: result.RoleName,
            Reactivated: result.Reactivated,
            AssignedAtUtc: result.AssignedAtUtc,
            EndsAtUtc: result.EndsAtUtc,
            RoleHistoryId: result.RoleHistoryId,
            AuditLogId: result.AuditLogId,
            ActiveRoles: result.ActiveRoles,
            Message: result.Message));
    }

    [HttpPost("accounts/{accountId}/roles/{roleCode}/revoke")]
    [ProducesResponseType(typeof(RevokeAccountRoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RevokeAccountRoleResponse>> RevokeAccountRole(
        [FromRoute] string accountId,
        [FromRoute] string roleCode,
        [FromBody] RevokeAccountRoleRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _revokeRoleHandler.HandleAsync(
            new RevokeAccountRoleCommand(
                AccountId: accountId,
                RoleCode: roleCode,
                Reason: request?.Reason,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(new RevokeAccountRoleResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            RevokedRoleCode: result.RevokedRoleCode,
            RevokedRoleName: result.RevokedRoleName,
            RevokedAtUtc: result.RevokedAtUtc,
            RoleHistoryId: result.RoleHistoryId,
            AuditLogId: result.AuditLogId,
            RemainingActiveRoles: result.RemainingActiveRoles,
            Message: result.Message));
    }
}

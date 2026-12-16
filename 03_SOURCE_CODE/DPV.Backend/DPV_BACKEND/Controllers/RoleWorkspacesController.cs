using DPV.Application.Features.Identity.Queries;
using DPV.Domain.Entities;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// Server-enforced role workspace endpoints protected by JWT authentication and strict
/// per-role ASP.NET Core Authorization Policies (verifying live MongoDB status & active role).
/// Ensures users cannot access another role's data by tampering with frontend URLs.
/// </summary>
[ApiController]
[Route("api/v1/workspaces")]
public sealed class RoleWorkspacesController : ControllerBase
{
    private readonly GetCurrentUserQueryHandler _currentUserHandler;

    public RoleWorkspacesController(GetCurrentUserQueryHandler currentUserHandler)
    {
        _currentUserHandler = currentUserHandler;
    }

    [HttpGet("admin")]
    [Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
    [ProducesResponseType(typeof(RoleWorkspaceAccessResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<RoleWorkspaceAccessResponse>> GetAdminWorkspace(CancellationToken cancellationToken) =>
        BuildWorkspaceResponseAsync(Role.AdminRoleCode, "Quản trị viên", cancellationToken);

    [HttpGet("quan-ly-tong")]
    [Authorize(Policy = AuthServiceCollectionExtensions.RequireQuanLyTongPolicy)]
    [ProducesResponseType(typeof(RoleWorkspaceAccessResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<RoleWorkspaceAccessResponse>> GetManagerWorkspace(CancellationToken cancellationToken) =>
        BuildWorkspaceResponseAsync(Role.ManagerRoleCode, "Quản lý tổng", cancellationToken);

    [HttpGet("truong-ban")]
    [Authorize(Policy = AuthServiceCollectionExtensions.RequireTruongBanPolicy)]
    [ProducesResponseType(typeof(RoleWorkspaceAccessResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<RoleWorkspaceAccessResponse>> GetDepartmentHeadWorkspace(CancellationToken cancellationToken) =>
        BuildWorkspaceResponseAsync(Role.DepartmentHeadRoleCode, "Trưởng ban", cancellationToken);

    [HttpGet("hdv")]
    [Authorize(Policy = AuthServiceCollectionExtensions.RequireHdvPolicy)]
    [ProducesResponseType(typeof(RoleWorkspaceAccessResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<RoleWorkspaceAccessResponse>> GetGuideWorkspace(CancellationToken cancellationToken) =>
        BuildWorkspaceResponseAsync(Role.GuideRoleCode, "Hướng dẫn viên", cancellationToken);

    [HttpGet("khach-hang")]
    [Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
    [ProducesResponseType(typeof(RoleWorkspaceAccessResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<RoleWorkspaceAccessResponse>> GetCustomerWorkspace(CancellationToken cancellationToken) =>
        BuildWorkspaceResponseAsync(Role.CustomerRoleCode, "Khách hàng", cancellationToken);

    private async Task<ActionResult<RoleWorkspaceAccessResponse>> BuildWorkspaceResponseAsync(
        string roleCode,
        string displayName,
        CancellationToken cancellationToken)
    {
        var currentUser = await _currentUserHandler.HandleAsync(new GetCurrentUserQuery(), cancellationToken);
        return Ok(new RoleWorkspaceAccessResponse(
            RoleCode: roleCode,
            RoleDisplayName: displayName,
            AccountId: currentUser.AccountId,
            Username: currentUser.Username,
            ActiveRoles: currentUser.Roles));
    }
}

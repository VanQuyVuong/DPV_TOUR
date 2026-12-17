using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Queries;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Users.Requests;
using DPV_BACKEND.Contracts.Users.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// ADM-04 Admin Self-Profile view/update and privileged account provisioning policy endpoints.
/// Identity is derived strictly from the authenticated JWT principal (ICurrentUserService);
/// never accepts client-supplied accountId.
/// </summary>
[ApiController]
[Route("api/v1/admin/profile")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminProfileController : ControllerBase
{
    private readonly GetAdminSelfProfileQueryHandler _getSelfProfileHandler;
    private readonly UpdateAdminSelfProfileCommandHandler _updateSelfProfileHandler;

    public AdminProfileController(
        GetAdminSelfProfileQueryHandler getSelfProfileHandler,
        UpdateAdminSelfProfileCommandHandler updateSelfProfileHandler)
    {
        _getSelfProfileHandler = getSelfProfileHandler;
        _updateSelfProfileHandler = updateSelfProfileHandler;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(AdminSelfProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminSelfProfileResponse>> GetMyProfile(
        CancellationToken cancellationToken = default)
    {
        var dto = await _getSelfProfileHandler.HandleAsync(new GetAdminSelfProfileQuery(), cancellationToken);
        return Ok(MapProfile(dto));
    }

    [HttpPatch("me")]
    [ProducesResponseType(typeof(UpdateAdminSelfProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UpdateAdminSelfProfileResponse>> UpdateMyProfile(
        [FromBody] UpdateAdminSelfProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _updateSelfProfileHandler.HandleAsync(
            new UpdateAdminSelfProfileCommand(
                PhoneNumber: request.PhoneNumber,
                PhoneNumberProvided: request.PhoneNumber is not null,
                FullName: request.FullName,
                FullNameProvided: request.FullName is not null,
                BirthDateUtc: request.ClearBirthDate ? null : request.BirthDateUtc,
                BirthDateProvided: request.ClearBirthDate || request.BirthDateUtc.HasValue,
                Gender: request.Gender,
                GenderProvided: request.Gender is not null,
                Address: request.Address,
                AddressProvided: request.Address is not null,
                Note: request.Note,
                NoteProvided: request.Note is not null,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(new UpdateAdminSelfProfileResponse(
            Profile: MapProfile(result.Profile),
            AuditLogId: result.AuditLogId,
            Message: result.Message));
    }

    private static AdminSelfProfileResponse MapProfile(AdminSelfProfileDto dto) =>
        new(
            Account: new AdminSelfAccountResponse(
                AccountId: dto.Account.AccountId,
                Username: dto.Account.Username,
                Email: dto.Account.Email,
                Status: dto.Account.Status,
                EmailVerified: dto.Account.EmailVerified,
                PhoneNumber: dto.Account.PhoneNumber,
                FailedLoginCount: dto.Account.FailedLoginCount,
                LastLoginAtUtc: dto.Account.LastLoginAtUtc,
                CreatedAtUtc: dto.Account.CreatedAtUtc,
                UpdatedAtUtc: dto.Account.UpdatedAtUtc),
            ActiveRoles: dto.ActiveRoles
                .Select(r => new AdminAccountRoleResponse(
                    RoleCode: r.RoleCode,
                    RoleName: r.RoleName,
                    AssignedAtUtc: r.AssignedAtUtc,
                    EndsAtUtc: r.EndsAtUtc))
                .ToList(),
            StaffProfile: dto.StaffProfile is null
                ? null
                : new AdminStaffProfileDetailResponse(
                    StaffProfileId: dto.StaffProfile.StaffProfileId,
                    StaffCode: dto.StaffProfile.StaffCode,
                    FullName: dto.StaffProfile.FullName,
                    BirthDateUtc: dto.StaffProfile.BirthDateUtc,
                    Gender: dto.StaffProfile.Gender,
                    PhoneNumber: dto.StaffProfile.PhoneNumber,
                    Address: dto.StaffProfile.Address,
                    JoinedAtUtc: dto.StaffProfile.JoinedAtUtc,
                    Status: dto.StaffProfile.Status,
                    Note: dto.StaffProfile.Note),
            PrivilegedPolicy: new PrivilegedProvisioningPolicyResponse(
                PublicSignupAllowedRoles: dto.PrivilegedPolicy.PublicSignupAllowedRoles,
                PrivilegedBootstrapMethod: dto.PrivilegedPolicy.PrivilegedBootstrapMethod,
                WebPrivilegedCreationEnabled: dto.PrivilegedPolicy.WebPrivilegedCreationEnabled,
                BootstrapCommandHint: dto.PrivilegedPolicy.BootstrapCommandHint,
                ActiveAdminCount: dto.PrivilegedPolicy.ActiveAdminCount,
                InternalRoleCounts: dto.PrivilegedPolicy.InternalRoleCounts
                    .Select(c => new InternalRoleCountResponse(
                        RoleCode: c.RoleCode,
                        RoleName: c.RoleName,
                        ActiveAccountCount: c.ActiveAccountCount))
                    .ToList()));
}

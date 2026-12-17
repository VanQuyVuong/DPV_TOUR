using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Queries;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

public sealed record UpdateCustomerProfileHttpRequest(
    string FullName,
    DateTime? DateOfBirthUtc,
    string? Gender,
    string? Phone,
    string? Address,
    string? Nationality);

[ApiController]
[Route("api/v1/customer/profile")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
public sealed class CustomerProfileController : ControllerBase
{
    private readonly GetMyProfileQueryHandler _getProfileHandler;
    private readonly UpdateMyProfileCommandHandler _updateProfileHandler;

    public CustomerProfileController(
        GetMyProfileQueryHandler getProfileHandler,
        UpdateMyProfileCommandHandler updateProfileHandler)
    {
        _getProfileHandler = getProfileHandler;
        _updateProfileHandler = updateProfileHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerProfileDto>> GetMyProfile(CancellationToken cancellationToken)
    {
        var dto = await _getProfileHandler.HandleAsync(new GetMyProfileQuery(), cancellationToken);
        return Ok(dto);
    }

    [HttpPut]
    [ProducesResponseType(typeof(CustomerProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerProfileDto>> UpdateMyProfile(
        [FromBody] UpdateCustomerProfileHttpRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _updateProfileHandler.HandleAsync(
            new UpdateMyProfileCommand(
                request.FullName,
                request.DateOfBirthUtc,
                request.Gender,
                request.Phone,
                request.Address,
                request.Nationality),
            cancellationToken);

        return Ok(dto);
    }
}

using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV_BACKEND.Contracts.Users.Requests;
using DPV_BACKEND.Contracts.Users.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/customer/profile")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
public sealed class CustomerProfileController : ControllerBase
{
    private readonly GetMyProfileQueryHandler _getMyProfileHandler;
    private readonly UpdateMyProfileCommandHandler _updateMyProfileHandler;

    public CustomerProfileController(
        GetMyProfileQueryHandler getMyProfileHandler,
        UpdateMyProfileCommandHandler updateMyProfileHandler)
    {
        _getMyProfileHandler = getMyProfileHandler;
        _updateMyProfileHandler = updateMyProfileHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CustomerProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerProfileResponse>> GetMyProfile(CancellationToken cancellationToken)
    {
        var dto = await _getMyProfileHandler.HandleAsync(new GetMyProfileQuery(), cancellationToken);

        return Ok(new CustomerProfileResponse(dto.Id, dto.AccountId, dto.Email, dto.FullName, dto.Phone));
    }

    [HttpPut]
    [ProducesResponseType(typeof(CustomerProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerProfileResponse>> UpdateMyProfile(
        [FromBody] UpdateCustomerProfileRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _updateMyProfileHandler.HandleAsync(
            new UpdateMyProfileCommand(request.FullName, request.Phone),
            cancellationToken);

        return Ok(new CustomerProfileResponse(dto.Id, dto.AccountId, dto.Email, dto.FullName, dto.Phone));
    }
}

using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/admin/tours")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminToursController(GetAdminToursQueryHandler handler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicTourDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PublicTourDto>>> GetTours(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await handler.HandleAsync(
            new GetAdminToursQuery(search, status, page, pageSize), cancellationToken);
        return Ok(result);
    }
}

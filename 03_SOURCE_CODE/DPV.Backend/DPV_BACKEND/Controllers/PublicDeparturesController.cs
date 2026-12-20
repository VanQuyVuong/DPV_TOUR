using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/departures/public")]
[AllowAnonymous]
public sealed class PublicDeparturesController : ControllerBase
{
    private readonly GetPublicDeparturesQueryHandler _getListHandler;
    private readonly GetPublicDepartureDetailQueryHandler _getDetailHandler;

    public PublicDeparturesController(
        GetPublicDeparturesQueryHandler getListHandler,
        GetPublicDepartureDetailQueryHandler getDetailHandler)
    {
        _getListHandler = getListHandler;
        _getDetailHandler = getDetailHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicDepartureCardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PublicDepartureCardDto>>> GetPublicDepartures(
        [FromQuery] string? search,
        [FromQuery] string? tourTypeId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _getListHandler.HandleAsync(
            new GetPublicDeparturesQuery(search, tourTypeId, minPrice, maxPrice, fromDate, toDate, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{departureId}")]
    [ProducesResponseType(typeof(PublicDepartureDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicDepartureDetailDto>> GetPublicDepartureDetail(
        [FromRoute] string departureId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _getDetailHandler.HandleAsync(
            new GetPublicDepartureDetailQuery(departureId),
            cancellationToken);

        return Ok(detail);
    }
}

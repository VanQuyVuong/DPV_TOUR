using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/tours")]
[AllowAnonymous]
public sealed class ToursController : ControllerBase
{
    private readonly GetPublicToursQueryHandler _getPublicToursHandler;
    private readonly GetPublicTourDetailQueryHandler _getPublicTourDetailHandler;
    private readonly GetPublicTourDeparturesQueryHandler _getPublicTourDeparturesHandler;

    public ToursController(
        GetPublicToursQueryHandler getPublicToursHandler,
        GetPublicTourDetailQueryHandler getPublicTourDetailHandler,
        GetPublicTourDeparturesQueryHandler getPublicTourDeparturesHandler)
    {
        _getPublicToursHandler = getPublicToursHandler;
        _getPublicTourDetailHandler = getPublicTourDetailHandler;
        _getPublicTourDeparturesHandler = getPublicTourDeparturesHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicTourDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PublicTourDto>>> GetPublicTours(
        [FromQuery] string? search,
        [FromQuery] string? tourTypeId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await _getPublicToursHandler.HandleAsync(
            new GetPublicToursQuery(search, tourTypeId, minPrice, maxPrice, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{tourId}")]
    [ProducesResponseType(typeof(PublicTourDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicTourDto>> GetPublicTourDetail(
        [FromRoute] string tourId,
        CancellationToken cancellationToken)
    {
        var tour = await _getPublicTourDetailHandler.HandleAsync(
            new GetPublicTourDetailQuery(tourId),
            cancellationToken);

        return Ok(tour);
    }

    [HttpGet("{tourId}/departures")]
    [ProducesResponseType(typeof(IReadOnlyList<PublicDepartureDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PublicDepartureDto>>> GetPublicTourDepartures(
        [FromRoute] string tourId,
        CancellationToken cancellationToken)
    {
        var departures = await _getPublicTourDeparturesHandler.HandleAsync(
            new GetPublicTourDeparturesQuery(tourId),
            cancellationToken);

        return Ok(departures);
    }
}

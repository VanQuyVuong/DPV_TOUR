using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Tours.Responses;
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
    [ProducesResponseType(typeof(IReadOnlyList<PublicTourResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PublicTourResponse>>> GetPublicTours(
        CancellationToken cancellationToken)
    {
        var tours = await _getPublicToursHandler.HandleAsync(new GetPublicToursQuery(), cancellationToken);

        var response = tours
            .Select(t => new PublicTourResponse(t.Id, t.Code, t.Name, t.DepartmentId, t.Status))
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PublicTourResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicTourResponse>> GetPublicTourDetail(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var tour = await _getPublicTourDetailHandler.HandleAsync(
            new GetPublicTourDetailQuery(id),
            cancellationToken);

        return Ok(new PublicTourResponse(tour.Id, tour.Code, tour.Name, tour.DepartmentId, tour.Status));
    }

    [HttpGet("{id}/departures")]
    [ProducesResponseType(typeof(IReadOnlyList<PublicDepartureResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PublicDepartureResponse>>> GetPublicTourDepartures(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var departures = await _getPublicTourDeparturesHandler.HandleAsync(
            new GetPublicTourDeparturesQuery(id),
            cancellationToken);

        var response = departures
            .Select(d => new PublicDepartureResponse(d.Id, d.TourId, d.StartDateUtc, d.Capacity, d.Status))
            .ToArray();

        return Ok(response);
    }
}

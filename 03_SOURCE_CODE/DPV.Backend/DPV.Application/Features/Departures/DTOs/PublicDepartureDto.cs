namespace DPV.Application.Features.Departures.DTOs;

public sealed record PublicDepartureDto(
    string Id,
    string TourId,
    DateTime StartDateUtc,
    int Capacity,
    string Status);

namespace DPV.Application.Features.Departures.DTOs;

public sealed record PublicDepartureDto(
    string Id,
    string TourId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxSeats,
    int BookedSeats,
    int RemainingSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status);

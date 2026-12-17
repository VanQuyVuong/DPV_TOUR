namespace DPV_BACKEND.Contracts.Departures.Responses;

public sealed record PublicDepartureResponse(
    string Id,
    string TourId,
    DateTime StartDateUtc,
    int Capacity,
    string Status);

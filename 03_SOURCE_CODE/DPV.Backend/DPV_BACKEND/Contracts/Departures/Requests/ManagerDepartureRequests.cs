namespace DPV_BACKEND.Contracts.Departures.Requests;

public sealed record CreateManagerDepartureRequest(
    string TourId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string? Status);

public sealed record UpdateManagerDepartureRequest(
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice);

public sealed record UpdateManagerDepartureStatusRequest(
    string Status);

public sealed record ManagerItineraryItemRequest(
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? StartTime,
    string? EndTime,
    int Order);

public sealed record SaveDepartureItineraryRequest(
    IReadOnlyList<ManagerItineraryItemRequest> Items);

public sealed record AssignDepartureGuideRequest(
    string StaffProfileId,
    string Role,
    string? Note);

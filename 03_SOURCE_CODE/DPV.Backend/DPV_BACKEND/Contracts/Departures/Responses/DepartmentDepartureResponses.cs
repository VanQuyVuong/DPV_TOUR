namespace DPV_BACKEND.Contracts.Departures.Responses;

public sealed record DepartmentDepartureSummaryResponse(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int Capacity,
    int BookedSeats,
    int AvailableSeats,
    string Status,
    long BookingCount,
    long GuestCount);

public sealed record PagedDepartmentDeparturesResponse(
    IReadOnlyList<DepartmentDepartureSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

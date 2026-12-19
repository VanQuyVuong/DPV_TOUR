namespace DPV_BACKEND.Contracts.Departures.Responses;

public sealed record ManagerDepartureSummaryResponse(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    string DepartmentId,
    string DepartmentName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    int AvailableSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    DateTime CreatedAtUtc,
    long ActiveGuideCount);

public sealed record PagedManagerDeparturesResponse(
    IReadOnlyList<ManagerDepartureSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerDepartureItineraryItemResponse(
    string ItineraryId,
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? PlaceName,
    string? StartTime,
    string? EndTime,
    int Order);

public sealed record ManagerDepartureGuideAssignmentResponse(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Role,
    DateTime AssignedAtUtc,
    string Status,
    string? Note);

public sealed record ManagerDepartureDetailResponse(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    string DepartmentId,
    string DepartmentName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    int AvailableSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    DateTime CreatedAtUtc,
    IReadOnlyList<ManagerDepartureItineraryItemResponse> Itinerary,
    IReadOnlyList<ManagerDepartureGuideAssignmentResponse> GuideAssignments,
    IReadOnlyList<string> AllowedTransitions,
    bool CanEdit);

namespace DPV_BACKEND.Contracts.Tours.Responses;

public sealed record ManagerTourSummaryResponse(
    string TourId,
    string Code,
    string Name,
    string DepartmentId,
    string DepartmentName,
    string TourTypeId,
    string TourTypeName,
    int Days,
    int Nights,
    decimal AdultPrice,
    string Status,
    string CreatedByName,
    DateTime CreatedAtUtc,
    long DepartureCount,
    string? CoverImageUrl);

public sealed record PagedManagerToursResponse(
    IReadOnlyList<ManagerTourSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerTourPlaceResponse(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record ManagerTourImageResponse(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record ManagerTourDepartureBriefResponse(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    decimal AdultPrice,
    string Status);

public sealed record ManagerTourHistoryItemResponse(
    string AuditLogId,
    string Action,
    string? ActorName,
    string? PreviousStatus,
    string? NewStatus,
    string? Reason,
    DateTime OccurredAtUtc);

public sealed record ManagerTourDetailResponse(
    string TourId,
    string Code,
    string Name,
    string? ShortDescription,
    string? Description,
    int Days,
    int Nights,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    int MinGuests,
    int? MaxGuests,
    string DepartmentId,
    string DepartmentName,
    string TourTypeId,
    string TourTypeName,
    string Status,
    string CreatedByStaffId,
    string CreatedByName,
    DateTime CreatedAtUtc,
    string? ReviewerName,
    DateTime? ReviewedAtUtc,
    string? RejectionReason,
    IReadOnlyList<ManagerTourPlaceResponse> Places,
    IReadOnlyList<ManagerTourDepartureBriefResponse> Departures,
    IReadOnlyList<ManagerTourHistoryItemResponse> History,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageResponse> Images);

public sealed record ManagerTourActionResponse(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    DateTime OccurredAtUtc,
    string Message);

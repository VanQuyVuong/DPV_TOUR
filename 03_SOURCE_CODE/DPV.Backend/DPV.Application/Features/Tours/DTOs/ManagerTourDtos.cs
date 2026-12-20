namespace DPV.Application.Features.Tours.DTOs;

public sealed record ManagerTourPlaceInput(
    string PlaceId,
    int Order,
    string? Note);

public sealed record ManagerTourImageInput(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record ManagerTourSummaryDto(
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

public sealed record ManagerTourPlaceDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record ManagerTourImageDto(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record ManagerTourDepartureBriefDto(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    decimal AdultPrice,
    string Status);

public sealed record ManagerTourHistoryItemDto(
    string AuditLogId,
    string Action,
    string? ActorName,
    string? PreviousStatus,
    string? NewStatus,
    string? Reason,
    DateTime OccurredAtUtc);

public sealed record ManagerTourDetailDto(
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
    IReadOnlyList<ManagerTourPlaceDto> Places,
    IReadOnlyList<ManagerTourDepartureBriefDto> Departures,
    IReadOnlyList<ManagerTourHistoryItemDto> History,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageDto> Images);

public sealed record ManagerTourSnapshotDto(
    string TourId,
    string Code,
    string Name,
    string DepartmentId,
    string Status);

public sealed record ManagerTourQueryCriteria(
    string? Status,
    string? DepartmentId,
    string? TourTypeId,
    string? Search,
    int Page,
    int PageSize);

public sealed record CreateManagerTourRecord(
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
    string TourTypeId,
    string DepartmentId,
    string CreatedByStaffProfileId,
    DateTime CreatedAtUtc,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageInput> Images,
    IReadOnlyList<ManagerTourPlaceInput> Places);

public sealed record UpdateManagerTourRecord(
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
    string TourTypeId,
    string DepartmentId,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageInput> Images,
    IReadOnlyList<ManagerTourPlaceInput> Places);

public sealed record ManagerTourActionResultDto(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    DateTime OccurredAtUtc,
    string Message);

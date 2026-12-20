namespace DPV.Application.Features.Departures.DTOs;

public sealed record ManagerItineraryItemInput(
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? StartTime,
    string? EndTime,
    int Order);

public sealed record ManagerDepartureItineraryItemDto(
    string ItineraryId,
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? PlaceName,
    string? StartTime,
    string? EndTime,
    int Order);

public sealed record ManagerDepartureGuideAssignmentDto(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Role,
    DateTime AssignedAtUtc,
    string Status,
    string? Note);

public sealed record ManagerDepartureSummaryDto(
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

public sealed record ManagerDepartureDetailDto(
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
    IReadOnlyList<ManagerDepartureItineraryItemDto> Itinerary,
    IReadOnlyList<ManagerDepartureGuideAssignmentDto> GuideAssignments,
    IReadOnlyList<string> AllowedTransitions,
    bool CanEdit);

public sealed record ManagerDepartureSnapshotDto(
    string DepartureId,
    string Code,
    string TourId,
    string Status,
    int MaxCapacity,
    int BookedSeats);

public sealed record ManagerDepartureQueryCriteria(
    string? TourId,
    string? Status,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    string? Search,
    int Page,
    int PageSize);

public sealed record CreateManagerDepartureRecord(
    string TourId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    DateTime CreatedAtUtc);

public sealed record UpdateManagerDepartureRecord(
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice);

public sealed record AssignDepartureGuideRecord(
    string DepartureId,
    string StaffProfileId,
    string Role,
    DateTime AssignedAtUtc,
    string? Note);

public enum ManagerGuideAssignmentOutcome
{
    Success,
    DepartureNotFound,
    StaffNotFound,
    GuideAlreadyAssigned
}

public sealed record ManagerGuideAssignmentResult(
    ManagerGuideAssignmentOutcome Outcome,
    ManagerDepartureGuideAssignmentDto? Assignment = null);

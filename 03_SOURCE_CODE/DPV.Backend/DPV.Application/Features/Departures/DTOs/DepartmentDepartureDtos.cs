namespace DPV.Application.Features.Departures.DTOs;

public sealed record DepartmentDepartureQueryCriteria(
    IReadOnlyList<string> DepartmentIds,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    string? Status,
    string? TourId,
    int Page,
    int PageSize);

public sealed record DepartmentDepartureSummaryDto(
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

namespace DPV.Application.Features.Departments.DTOs;

public sealed record DepartmentMonthlyStatDto(
    int Year,
    int Month,
    string Label,
    long BookingCount,
    long GuestCount,
    decimal Revenue);

public sealed record DepartmentTopTourStatDto(
    string TourId,
    string TourCode,
    string TourName,
    long BookingCount,
    long GuestCount,
    decimal Revenue);

public sealed record DepartmentHeadAnalyticsDto(
    decimal TotalRevenue,
    long TotalBookings,
    long TotalGuests,
    IReadOnlyList<DepartmentMonthlyStatDto> MonthlyStats,
    IReadOnlyList<DepartmentTopTourStatDto> TopTours);

public sealed record DepartmentDeparturePassengerItemDto(
    string PassengerId,
    string FullName,
    string PassengerType,
    string? Gender,
    DateTime? BirthDateUtc,
    string? DocumentNumber,
    string? Phone,
    string? Email,
    bool IsContact,
    string? Note,
    decimal TicketPrice);

public sealed record DepartmentDepartureBookingItemDto(
    string BookingId,
    string BookingCode,
    DateTime BookedAtUtc,
    string Status,
    string PaymentStatus,
    int AdultCount,
    int ChildCount,
    int InfantCount,
    int TotalGuests,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    decimal TotalAmount,
    string? Note,
    IReadOnlyList<DepartmentDeparturePassengerItemDto> Passengers);

public sealed record DepartmentDeparturePassengersDetailDto(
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
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    IReadOnlyList<string> GuideNames,
    int TotalAdults,
    int TotalChildren,
    int TotalInfants,
    int TotalGuests,
    long TotalBookings,
    decimal TotalRevenue,
    IReadOnlyList<DepartmentDepartureBookingItemDto> Bookings);

public sealed record DepartmentTeamAssignmentItemDto(
    string DepartureId,
    string DepartureCode,
    string TourId,
    string TourCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string DepartureStatus,
    string GuideRole,
    string AssignmentStatus,
    int BookedSeats,
    int Capacity);

public sealed record DepartmentTeamMemberDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string DepartmentId,
    string DepartmentName,
    string PositionInDepartment,
    string? Phone,
    string? Email,
    string AvailabilityStatus,
    IReadOnlyList<DepartmentTeamAssignmentItemDto> ScheduledDepartures);

public sealed record DepartmentLookupOptionDto(
    string Id,
    string Code,
    string Name);

public sealed record DepartmentGuideCandidateDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string? DepartmentName);

public sealed record DepartmentHeadLookupsDto(
    IReadOnlyList<AssignedDepartmentDto> Departments,
    IReadOnlyList<DepartmentLookupOptionDto> TourTypes,
    IReadOnlyList<DepartmentGuideCandidateDto> Guides);

public sealed record CreateDepartmentProposalRecord(
    string? ExistingTourId,
    string DepartmentId,
    string? TourCode,
    string? TourName,
    string? ShortDescription,
    string? Description,
    int Days,
    int Nights,
    string? TourTypeId,
    string? DepartureCode,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string? ProposedGuideStaffId,
    string? Note,
    string CreatedByStaffProfileId,
    DateTime CreatedAtUtc);

public sealed record DepartmentProposalPersistenceResult(
    string ProposalType,
    string TourId,
    string TourCode,
    string TourName,
    string TourStatus,
    string? DepartureId,
    string? DepartureCode,
    string? DepartureStatus,
    string? ProposedGuideName);

public sealed record DepartmentProposalResultDto(
    string ProposalType,
    string TourId,
    string TourCode,
    string TourName,
    string TourStatus,
    string? DepartureId,
    string? DepartureCode,
    string? DepartureStatus,
    string? ProposedGuideName,
    string AuditLogId,
    string Message);

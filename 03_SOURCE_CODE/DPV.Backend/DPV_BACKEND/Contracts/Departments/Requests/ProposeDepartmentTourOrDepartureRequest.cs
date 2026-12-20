namespace DPV_BACKEND.Contracts.Departments.Requests;

public sealed record ProposeDepartmentTourOrDepartureRequest(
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
    int? MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string? ProposedGuideStaffId,
    string? Note);

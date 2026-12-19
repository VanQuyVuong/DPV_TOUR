namespace DPV_BACKEND.Contracts.Tours.Requests;

public sealed record ManagerTourPlaceRequest(
    string PlaceId,
    int Order,
    string? Note);

public sealed record ManagerTourImageRequest(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record CreateManagerTourRequest(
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
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageRequest>? Images,
    IReadOnlyList<ManagerTourPlaceRequest>? Places);

public sealed record UpdateManagerTourRequest(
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
    IReadOnlyList<ManagerTourImageRequest>? Images,
    IReadOnlyList<ManagerTourPlaceRequest>? Places);

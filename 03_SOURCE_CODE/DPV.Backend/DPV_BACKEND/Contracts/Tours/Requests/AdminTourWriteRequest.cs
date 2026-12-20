namespace DPV_BACKEND.Contracts.Tours.Requests;

public sealed record AdminTourImageWriteRequest(string Url, string? Title, string? Caption, string Placement, int Order);

public sealed record AdminTourWriteRequest(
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
    IReadOnlyList<string> PlaceIds,
    IReadOnlyList<AdminTourImageWriteRequest> Images);

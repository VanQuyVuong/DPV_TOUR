namespace DPV.Application.Features.Tours.DTOs;

public sealed record AdminTourImageWriteDto(string Url, string? Title, string? Caption, string Placement, int Order);

public sealed record AdminTourWriteDto(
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
    IReadOnlyList<AdminTourImageWriteDto> Images);

public sealed record AdminTourDeleteResultDto(string TourId, bool Retired, string Status, string Message);

public sealed record AdminTourWriteResultDto(string TourId, string Code, string Name, string Status, string Message);

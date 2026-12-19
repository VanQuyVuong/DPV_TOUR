namespace DPV.Application.Features.Tours.DTOs;

public sealed record TourImageDto(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record PublicTourDestinationDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record PublicTourDto(
    string Id,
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
    string? TourTypeName,
    string DepartmentId,
    string Status,
    int OpenDepartureCount,
    IReadOnlyList<PublicTourDestinationDto> Destinations,
    string? CoverImageUrl = null,
    IReadOnlyList<TourImageDto>? Images = null);

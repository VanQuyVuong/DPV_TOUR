namespace DPV.Application.Common.Interfaces;

public sealed record AdminCountryWriteRecord(
    string Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record AdminPlaceWriteRecord(
    string Name,
    string? ProvinceId,
    string? Address,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicCountryDestinationDto(
    string Id,
    string Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicPlaceDestinationDto(
    string Id,
    string Name,
    string? ProvinceName,
    string? CountryName,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicDestinationsCatalogDto(
    IReadOnlyList<PublicCountryDestinationDto> Countries,
    IReadOnlyList<PublicPlaceDestinationDto> Places);

public interface IAdminCatalogCrudRepository
{
    Task<PublicCountryDestinationDto> CreateCountryAsync(AdminCountryWriteRecord record, CancellationToken cancellationToken = default);
    Task<PublicCountryDestinationDto?> UpdateCountryAsync(string id, AdminCountryWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteCountryAsync(string id, CancellationToken cancellationToken = default);

    Task<PublicPlaceDestinationDto> CreatePlaceAsync(AdminPlaceWriteRecord record, CancellationToken cancellationToken = default);
    Task<PublicPlaceDestinationDto?> UpdatePlaceAsync(string id, AdminPlaceWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeletePlaceAsync(string id, CancellationToken cancellationToken = default);

    Task<PublicDestinationsCatalogDto> GetPublicDestinationsAsync(CancellationToken cancellationToken = default);
}

namespace DPV.Application.Common.Interfaces;

public sealed record AdminCountryWriteRecord(
    string Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record AdminProvinceWriteRecord(
    string CountryId,
    string? Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record AdminPlaceWriteRecord(
    string Name,
    string? ProvinceId,
    string? Address,
    string? Description,
    string? BannerImageUrl);

public sealed record AdminSimpleCatalogWriteRecord(
    string Code,
    string Name,
    string? Description);

public sealed record AdminQuickDepartureWriteRecord(
    DateTime StartDateUtc,
    int MaxSeats,
    decimal? AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice);

public sealed record AdminQuickDepartureResultDto(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxSeats,
    decimal AdultPrice,
    string Status);

public sealed record PublicCountryDestinationDto(
    string Id,
    string Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicProvinceDestinationDto(
    string Id,
    string CountryId,
    string? CountryName,
    string? Code,
    string Name,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicPlaceDestinationDto(
    string Id,
    string Name,
    string? ProvinceId,
    string? ProvinceName,
    string? CountryId,
    string? CountryName,
    string? Address,
    string? Description,
    string? BannerImageUrl);

public sealed record PublicDestinationsCatalogDto(
    IReadOnlyList<PublicCountryDestinationDto> Countries,
    IReadOnlyList<PublicProvinceDestinationDto> Provinces,
    IReadOnlyList<PublicPlaceDestinationDto> Places);

public sealed record SimpleCatalogItemDto(
    string Id,
    string Code,
    string Name,
    string? Description,
    string Status);

public interface IAdminCatalogCrudRepository
{
    Task<PublicCountryDestinationDto> CreateCountryAsync(AdminCountryWriteRecord record, CancellationToken cancellationToken = default);
    Task<PublicCountryDestinationDto?> UpdateCountryAsync(string id, AdminCountryWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteCountryAsync(string id, CancellationToken cancellationToken = default);

    Task<PublicProvinceDestinationDto> CreateProvinceAsync(AdminProvinceWriteRecord record, CancellationToken cancellationToken = default);
    Task<PublicProvinceDestinationDto?> UpdateProvinceAsync(string id, AdminProvinceWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteProvinceAsync(string id, CancellationToken cancellationToken = default);

    Task<PublicPlaceDestinationDto> CreatePlaceAsync(AdminPlaceWriteRecord record, CancellationToken cancellationToken = default);
    Task<PublicPlaceDestinationDto?> UpdatePlaceAsync(string id, AdminPlaceWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeletePlaceAsync(string id, CancellationToken cancellationToken = default);

    Task<SimpleCatalogItemDto> CreateTourTypeAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<SimpleCatalogItemDto?> UpdateTourTypeAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteTourTypeAsync(string id, CancellationToken cancellationToken = default);

    Task<SimpleCatalogItemDto> CreateDepartmentAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<SimpleCatalogItemDto?> UpdateDepartmentAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteDepartmentAsync(string id, CancellationToken cancellationToken = default);

    Task<SimpleCatalogItemDto> CreateLanguageAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<SimpleCatalogItemDto?> UpdateLanguageAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteLanguageAsync(string id, CancellationToken cancellationToken = default);

    Task<AdminQuickDepartureResultDto> CreateQuickDepartureForTourAsync(string tourId, AdminQuickDepartureWriteRecord record, CancellationToken cancellationToken = default);
    Task<bool> DeleteDepartureAsync(string departureId, CancellationToken cancellationToken = default);
    Task AssignStaffDepartmentAsync(string accountId, string departmentId, string position, string? fullName, string? actorAccountId, CancellationToken cancellationToken = default);

    Task<PublicDestinationsCatalogDto> GetPublicDestinationsAsync(CancellationToken cancellationToken = default);
}

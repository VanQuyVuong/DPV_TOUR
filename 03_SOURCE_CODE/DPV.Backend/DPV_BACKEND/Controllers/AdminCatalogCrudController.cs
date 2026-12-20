using DPV.Application.Common.Interfaces;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

public sealed record AdminCountryWriteRequest(string Code, string Name, string? Description, string? BannerImageUrl);
public sealed record AdminProvinceWriteRequest(string CountryId, string? Code, string Name, string? Description, string? BannerImageUrl);
public sealed record AdminPlaceWriteRequest(string Name, string? ProvinceId, string? Address, string? Description, string? BannerImageUrl);
public sealed record AdminSimpleCatalogWriteRequest(string Code, string Name, string? Description);
public sealed record AdminQuickDepartureWriteRequest(DateTime StartDateUtc, int MaxSeats, decimal? AdultPrice, decimal? ChildPrice, decimal? InfantPrice);
public sealed record AdminAssignDepartmentRequest(string DepartmentId, string Position, string? FullName);

[ApiController]
[Route("api/v1/admin/catalogs")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminCatalogCrudController(IAdminCatalogCrudRepository repository) : ControllerBase
{
    // Countries (QUOC_GIA)
    [HttpPost("countries")]
    public async Task<IActionResult> CreateCountry([FromBody] AdminCountryWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateCountryAsync(
            new AdminCountryWriteRecord(request.Code, request.Name, request.Description, request.BannerImageUrl), ct));

    [HttpPut("countries/{id}")]
    public async Task<IActionResult> UpdateCountry([FromRoute] string id, [FromBody] AdminCountryWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateCountryAsync(id, new AdminCountryWriteRecord(request.Code, request.Name, request.Description, request.BannerImageUrl), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("countries/{id}")]
    public async Task<IActionResult> DeleteCountry([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteCountryAsync(id, ct) ? NoContent() : NotFound();

    // Provinces (TINH_THANH)
    [HttpPost("provinces")]
    public async Task<IActionResult> CreateProvince([FromBody] AdminProvinceWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateProvinceAsync(
            new AdminProvinceWriteRecord(request.CountryId, request.Code, request.Name, request.Description, request.BannerImageUrl), ct));

    [HttpPut("provinces/{id}")]
    public async Task<IActionResult> UpdateProvince([FromRoute] string id, [FromBody] AdminProvinceWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateProvinceAsync(id, new AdminProvinceWriteRecord(request.CountryId, request.Code, request.Name, request.Description, request.BannerImageUrl), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("provinces/{id}")]
    public async Task<IActionResult> DeleteProvince([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteProvinceAsync(id, ct) ? NoContent() : NotFound();

    // Places (DIA_DIEM)
    [HttpPost("places")]
    public async Task<IActionResult> CreatePlace([FromBody] AdminPlaceWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreatePlaceAsync(
            new AdminPlaceWriteRecord(request.Name, request.ProvinceId, request.Address, request.Description, request.BannerImageUrl), ct));

    [HttpPut("places/{id}")]
    public async Task<IActionResult> UpdatePlace([FromRoute] string id, [FromBody] AdminPlaceWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdatePlaceAsync(id, new AdminPlaceWriteRecord(request.Name, request.ProvinceId, request.Address, request.Description, request.BannerImageUrl), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("places/{id}")]
    public async Task<IActionResult> DeletePlace([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeletePlaceAsync(id, ct) ? NoContent() : NotFound();

    // Tour Types (LOAI_TOUR)
    [HttpPost("tour-types")]
    public async Task<IActionResult> CreateTourType([FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateTourTypeAsync(
            new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct));

    [HttpPut("tour-types/{id}")]
    public async Task<IActionResult> UpdateTourType([FromRoute] string id, [FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateTourTypeAsync(id, new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("tour-types/{id}")]
    public async Task<IActionResult> DeleteTourType([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteTourTypeAsync(id, ct) ? NoContent() : NotFound();

    // Departments (BAN)
    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateDepartmentAsync(
            new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct));

    [HttpPut("departments/{id}")]
    public async Task<IActionResult> UpdateDepartment([FromRoute] string id, [FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateDepartmentAsync(id, new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("departments/{id}")]
    public async Task<IActionResult> DeleteDepartment([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteDepartmentAsync(id, ct) ? NoContent() : NotFound();

    // Languages (NGON_NGU)
    [HttpPost("languages")]
    public async Task<IActionResult> CreateLanguage([FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateLanguageAsync(
            new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct));

    [HttpPut("languages/{id}")]
    public async Task<IActionResult> UpdateLanguage([FromRoute] string id, [FromBody] AdminSimpleCatalogWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateLanguageAsync(id, new AdminSimpleCatalogWriteRecord(request.Code, request.Name, request.Description), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("languages/{id}")]
    public async Task<IActionResult> DeleteLanguage([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteLanguageAsync(id, ct) ? NoContent() : NotFound();

    // Quick Departure Creation & Deletion for Admin
    [HttpPost("/api/v1/admin/tours/{tourId}/departures")]
    public async Task<IActionResult> CreateQuickDepartureForTour(
        [FromRoute] string tourId,
        [FromBody] AdminQuickDepartureWriteRequest request,
        CancellationToken ct = default) =>
        StatusCode(StatusCodes.Status201Created, await repository.CreateQuickDepartureForTourAsync(
            tourId,
            new AdminQuickDepartureWriteRecord(request.StartDateUtc, request.MaxSeats, request.AdultPrice, request.ChildPrice, request.InfantPrice),
            ct));

    [HttpDelete("/api/v1/admin/tours/departures/{departureId}")]
    public async Task<IActionResult> DeleteDeparture([FromRoute] string departureId, CancellationToken ct = default) =>
        await repository.DeleteDepartureAsync(departureId, ct) ? NoContent() : NotFound();

    [HttpPost("/api/v1/admin/accounts/{accountId}/department-assignment")]
    public async Task<IActionResult> AssignStaffDepartment(
        [FromRoute] string accountId,
        [FromBody] AdminAssignDepartmentRequest request,
        CancellationToken ct = default)
    {
        var actorId = User.FindFirst("sub")?.Value
            ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        await repository.AssignStaffDepartmentAsync(accountId, request.DepartmentId, request.Position, request.FullName, actorId, ct);
        return Ok(new { message = "Đã phân công phòng ban cho nhân sự thành công." });
    }
}

[ApiController]
[Route("api/v1/destinations")]
[AllowAnonymous]
public sealed class PublicDestinationsController(IAdminCatalogCrudRepository repository) : ControllerBase
{
    [HttpGet("public")]
    public async Task<ActionResult<PublicDestinationsCatalogDto>> GetPublicDestinations(CancellationToken ct = default) =>
        Ok(await repository.GetPublicDestinationsAsync(ct));
}

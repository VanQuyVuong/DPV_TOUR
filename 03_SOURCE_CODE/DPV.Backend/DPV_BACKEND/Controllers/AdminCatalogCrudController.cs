using DPV.Application.Common.Interfaces;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

public sealed record AdminCountryWriteRequest(string Code, string Name, string? Description, string? BannerImageUrl);
public sealed record AdminPlaceWriteRequest(string Name, string? ProvinceId, string? Address, string? Description, string? BannerImageUrl);

[ApiController]
[Route("api/v1/admin/catalogs")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminCatalogCrudController(IAdminCatalogCrudRepository repository) : ControllerBase
{
    [HttpPost("countries")]
    public async Task<IActionResult> CreateCountry([FromBody] AdminCountryWriteRequest request, CancellationToken ct = default)
    {
        var created = await repository.CreateCountryAsync(
            new AdminCountryWriteRecord(request.Code, request.Name, request.Description, request.BannerImageUrl), ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("countries/{id}")]
    public async Task<IActionResult> UpdateCountry([FromRoute] string id, [FromBody] AdminCountryWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdateCountryAsync(
            id, new AdminCountryWriteRecord(request.Code, request.Name, request.Description, request.BannerImageUrl), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("countries/{id}")]
    public async Task<IActionResult> DeleteCountry([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeleteCountryAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("places")]
    public async Task<IActionResult> CreatePlace([FromBody] AdminPlaceWriteRequest request, CancellationToken ct = default)
    {
        var created = await repository.CreatePlaceAsync(
            new AdminPlaceWriteRecord(request.Name, request.ProvinceId, request.Address, request.Description, request.BannerImageUrl), ct);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("places/{id}")]
    public async Task<IActionResult> UpdatePlace([FromRoute] string id, [FromBody] AdminPlaceWriteRequest request, CancellationToken ct = default)
    {
        var updated = await repository.UpdatePlaceAsync(
            id, new AdminPlaceWriteRecord(request.Name, request.ProvinceId, request.Address, request.Description, request.BannerImageUrl), ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("places/{id}")]
    public async Task<IActionResult> DeletePlace([FromRoute] string id, CancellationToken ct = default) =>
        await repository.DeletePlaceAsync(id, ct) ? NoContent() : NotFound();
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

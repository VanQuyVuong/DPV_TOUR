using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV_BACKEND.Common;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

public sealed record UploadedTourMediaResponse(
    string Url,
    string FileName,
    string ContentType,
    long SizeBytes);

[ApiController]
[Route("api/v1/media")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireManagerOrAdminPolicy)]
public sealed class MediaController : ControllerBase
{
    private readonly ITourMediaStorageService _mediaStorage;

    public MediaController(ITourMediaStorageService mediaStorage)
    {
        _mediaStorage = mediaStorage;
    }

    [HttpPost("tours")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadedTourMediaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UploadedTourMediaResponse>> UploadTourImage(
        IFormFile? file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new BadRequestAppException("MISSING_MEDIA_FILE", "Vui lòng chọn file ảnh để tải lên.");
        }

        await using var stream = file.OpenReadStream();
        var saved = await _mediaStorage.SaveTourImageAsync(
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new UploadedTourMediaResponse(saved.Url, saved.FileName, saved.ContentType, saved.SizeBytes));
    }
}

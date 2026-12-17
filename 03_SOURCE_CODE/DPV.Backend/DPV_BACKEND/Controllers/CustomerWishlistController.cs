using DPV.Application.Features.Tours.Queries;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/customer/wishlist")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
public sealed class CustomerWishlistController : ControllerBase
{
    private readonly GetMyWishlistQueryHandler _getWishlistHandler;
    private readonly AddToWishlistCommandHandler _addHandler;
    private readonly RemoveFromWishlistCommandHandler _removeHandler;

    public CustomerWishlistController(
        GetMyWishlistQueryHandler getWishlistHandler,
        AddToWishlistCommandHandler addHandler,
        RemoveFromWishlistCommandHandler removeHandler)
    {
        _getWishlistHandler = getWishlistHandler;
        _addHandler = addHandler;
        _removeHandler = removeHandler;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WishlistItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WishlistItemDto>>> GetMyWishlist(CancellationToken cancellationToken)
    {
        var items = await _getWishlistHandler.HandleAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("{tourId}")]
    [ProducesResponseType(typeof(WishlistItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WishlistItemDto>> AddToWishlist(
        [FromRoute] string tourId,
        CancellationToken cancellationToken)
    {
        var item = await _addHandler.HandleAsync(tourId, cancellationToken);
        return Ok(item);
    }

    [HttpDelete("{tourId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveFromWishlist(
        [FromRoute] string tourId,
        CancellationToken cancellationToken)
    {
        await _removeHandler.HandleAsync(tourId, cancellationToken);
        return NoContent();
    }
}

namespace DPV.Domain.Entities;

public sealed class TourWishlistItem
{
    public string Id { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string TourId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

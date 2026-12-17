namespace DPV.Domain.Entities;

public sealed class Tour
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public int Days { get; set; }
    public int Nights { get; set; }
    public decimal AdultPrice { get; set; }
    public decimal? ChildPrice { get; set; }
    public decimal? InfantPrice { get; set; }
    public int MinGuests { get; set; }
    public int? MaxGuests { get; set; }
    public string TourTypeId { get; set; } = string.Empty;
    public string? TourTypeName { get; set; }
    public string DepartmentId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public int OpenDepartureCount { get; set; }
    public IReadOnlyList<TourDestinationItem> Destinations { get; set; } = [];
}

public sealed class TourDestinationItem
{
    public string PlaceId { get; set; } = string.Empty;
    public string PlaceName { get; set; } = string.Empty;
    public string? ProvinceName { get; set; }
    public int Order { get; set; }
    public string? Note { get; set; }
}

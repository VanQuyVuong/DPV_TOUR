namespace DPV.Domain.Entities;

public sealed class Booking
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string DepartureId { get; set; } = string.Empty;
    public DateTime BookedAtUtc { get; set; }
    public DateTime? HoldExpiresAtUtc { get; set; }
    public int AdultCount { get; set; }
    public int ChildCount { get; set; }
    public int InfantCount { get; set; }
    public int TotalGuests { get; set; }
    public decimal AdultUnitPrice { get; set; }
    public decimal? ChildUnitPrice { get; set; }
    public decimal? InfantUnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string Currency { get; set; } = "VND";
    public int CapacitySeats { get; set; }
    public DateTime PriceSnapshotAtUtc { get; set; }
    public IReadOnlyList<BookingPassenger> Passengers { get; set; } = [];
    public IReadOnlyList<PaymentTransaction> Payments { get; set; } = [];
}

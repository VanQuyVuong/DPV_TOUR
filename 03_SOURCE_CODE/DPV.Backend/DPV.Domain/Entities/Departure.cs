namespace DPV.Domain.Entities;

public sealed class Departure
{
    public string Id { get; set; } = string.Empty;
    public string TourId { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int MaxSeats { get; set; }
    public int BookedSeats { get; set; }
    public int RemainingSeats => Math.Max(0, MaxSeats - BookedSeats);
    public decimal AdultPrice { get; set; }
    public decimal? ChildPrice { get; set; }
    public decimal? InfantPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

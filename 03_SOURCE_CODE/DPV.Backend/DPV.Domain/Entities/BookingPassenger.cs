namespace DPV.Domain.Entities;

public sealed class BookingPassenger
{
    public string Id { get; set; } = string.Empty;
    public string BookingId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirthUtc { get; set; }
    public string? Gender { get; set; }
    public string PassengerType { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public string? Nationality { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsContactPerson { get; set; }
    public string? Note { get; set; }
}

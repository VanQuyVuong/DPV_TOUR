using DPV.Domain.Enums;

namespace DPV.Domain.Entities;

public sealed class Booking
{
    public string Id { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string CustomerId { get; init; } = string.Empty;
    public string DepartureId { get; init; } = string.Empty;
    public BookingStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }

    public Booking(
        string id,
        string code,
        string customerId,
        string departureId,
        BookingStatus status,
        DateTime createdAtUtc)
    {
        Id = id;
        Code = code;
        CustomerId = customerId;
        DepartureId = departureId;
        Status = status;
        CreatedAtUtc = createdAtUtc;
    }

    public bool IsOwnedBy(string accountId) =>
        string.Equals(CustomerId, accountId, StringComparison.Ordinal);
}

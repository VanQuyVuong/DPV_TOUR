namespace DPV_BACKEND.Contracts.Bookings.Responses;

public sealed record BookingResponse(
    string Id,
    string Code,
    string CustomerId,
    string DepartureId,
    string Status,
    DateTime CreatedAtUtc);

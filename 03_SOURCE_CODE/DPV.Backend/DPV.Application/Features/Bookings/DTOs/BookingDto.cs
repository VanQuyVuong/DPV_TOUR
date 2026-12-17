namespace DPV.Application.Features.Bookings.DTOs;

public sealed record BookingDto(
    string Id,
    string Code,
    string CustomerId,
    string DepartureId,
    string Status,
    DateTime CreatedAtUtc);

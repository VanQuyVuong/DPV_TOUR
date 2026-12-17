using DPV.Domain.Enums;

namespace DPV.Domain.Entities;

public sealed class Departure
{
    public string Id { get; init; } = string.Empty;
    public string TourId { get; init; } = string.Empty;
    public DateTime StartDateUtc { get; init; }
    public int Capacity { get; init; }
    public DepartureStatus Status { get; init; }

    public Departure(string id, string tourId, DateTime startDateUtc, int capacity, DepartureStatus status)
    {
        Id = id;
        TourId = tourId;
        StartDateUtc = startDateUtc;
        Capacity = capacity;
        Status = status;
    }

    public bool IsPubliclyVisible() => Status is DepartureStatus.OPEN or DepartureStatus.FULL;
}

using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.UnitTests.Application.Tours;

public sealed class PublicToursQueryHandlersTests
{
    [Fact]
    public async Task GetPublicTours_ReturnsOnlyPublishedTours()
    {
        var tours = new[]
        {
            new Tour("t1", "TOUR-01", "Da Nang 3N2D", "d1", TourStatus.PUBLISHED),
            new Tour("t2", "TOUR-02", "Draft Tour", "d1", TourStatus.DRAFT),
            new Tour("t3", "TOUR-03", "Inactive Tour", "d1", TourStatus.INACTIVE)
        };
        var handler = new GetPublicToursQueryHandler(new FakeTourRepository(tours));

        var result = await handler.HandleAsync(new GetPublicToursQuery(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("t1", result[0].Id);
        Assert.Equal("PUBLISHED", result[0].Status);
    }

    [Fact]
    public async Task GetPublicTourDetail_ThrowsNotFound_WhenTourIsDraftOrMissing()
    {
        var tours = new[]
        {
            new Tour("t2", "TOUR-02", "Draft Tour", "d1", TourStatus.DRAFT)
        };
        var handler = new GetPublicTourDetailQueryHandler(new FakeTourRepository(tours));

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicTourDetailQuery("t2"), CancellationToken.None));

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicTourDetailQuery("missing"), CancellationToken.None));
    }

    [Fact]
    public async Task GetPublicTourDepartures_ReturnsOnlyOpenAndFullDepartures_ForPublishedTour()
    {
        var tours = new[]
        {
            new Tour("t1", "TOUR-01", "Da Nang 3N2D", "d1", TourStatus.PUBLISHED)
        };
        var departures = new[]
        {
            new Departure("dep1", "t1", new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), 20, DepartureStatus.OPEN),
            new Departure("dep2", "t1", new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc), 20, DepartureStatus.FULL),
            new Departure("dep3", "t1", new DateTime(2026, 7, 15, 0, 0, 0, DateTimeKind.Utc), 20, DepartureStatus.CANCELLED),
            new Departure("dep4", "t1", new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), 20, DepartureStatus.COMPLETED),
            new Departure("dep5", "other", new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc), 20, DepartureStatus.OPEN)
        };

        var handler = new GetPublicTourDeparturesQueryHandler(
            new FakeTourRepository(tours),
            new FakeDepartureRepository(departures));

        var result = await handler.HandleAsync(new GetPublicTourDeparturesQuery("t1"), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, d => d.Id == "dep1" && d.Status == "OPEN");
        Assert.Contains(result, d => d.Id == "dep2" && d.Status == "FULL");
    }

    [Fact]
    public async Task GetPublicTourDepartures_ThrowsNotFound_WhenTourIsNotPublished()
    {
        var tours = new[]
        {
            new Tour("t2", "TOUR-02", "Draft Tour", "d1", TourStatus.DRAFT)
        };
        var handler = new GetPublicTourDeparturesQueryHandler(
            new FakeTourRepository(tours),
            new FakeDepartureRepository(Array.Empty<Departure>()));

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicTourDeparturesQuery("t2"), CancellationToken.None));
    }

    private sealed class FakeTourRepository : ITourRepository
    {
        private readonly IReadOnlyList<Tour> _tours;

        public FakeTourRepository(IReadOnlyList<Tour> tours) => _tours = tours;

        public Task<IReadOnlyList<Tour>> GetPublishedAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Tour>>(_tours.Where(t => t.IsPublished()).ToArray());

        public Task<Tour?> GetPublishedByIdAsync(string id, CancellationToken cancellationToken) =>
            Task.FromResult(_tours.FirstOrDefault(t => t.Id == id && t.IsPublished()));
    }

    private sealed class FakeDepartureRepository : IDepartureRepository
    {
        private readonly IReadOnlyList<Departure> _departures;

        public FakeDepartureRepository(IReadOnlyList<Departure> departures) => _departures = departures;

        public Task<IReadOnlyList<Departure>> GetPublicByTourIdAsync(string tourId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Departure>>(
                _departures.Where(d => d.TourId == tourId && d.IsPubliclyVisible()).ToArray());

        public Task<Departure?> GetByIdAsync(string id, CancellationToken cancellationToken) =>
            Task.FromResult(_departures.FirstOrDefault(d => d.Id == id));
    }
}

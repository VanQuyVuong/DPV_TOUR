using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.UnitTests.Application.Tours;

public sealed class PublicToursQueryHandlersTests
{
    [Fact]
    public async Task GetPublicTours_ReturnsOnlyCongKhaiToursWithPaging()
    {
        var repo = new FakeTourRepository(
        [
            new Tour { Id = "t1", Code = "TOUR-01", Name = "Đà Lạt", Status = TourStatus.CongKhai, AdultPrice = 3_000_000m, Days = 3, Nights = 2 },
            new Tour { Id = "t2", Code = "TOUR-02", Name = "Phú Quốc", Status = TourStatus.Nhap, AdultPrice = 5_000_000m, Days = 4, Nights = 3 }
        ]);

        var handler = new GetPublicToursQueryHandler(repo);
        var result = await handler.HandleAsync(new GetPublicToursQuery(Search: "Đà Lạt"), CancellationToken.None);

        Assert.Single(result.Items);
        Assert.Equal("TOUR-01", result.Items[0].Code);
        Assert.Equal(TourStatus.CongKhai, result.Items[0].Status);
    }

    [Fact]
    public async Task GetPublicTourDetail_WhenNotPublic_ThrowsNotFound()
    {
        var repo = new FakeTourRepository(
        [
            new Tour { Id = "t2", Code = "TOUR-02", Name = "Draft Tour", Status = TourStatus.Nhap }
        ]);

        var handler = new GetPublicTourDetailQueryHandler(repo);
        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicTourDetailQuery("t2"), CancellationToken.None));
    }

    [Fact]
    public async Task GetPublicTourDepartures_ReturnsOnlyMoDangKyDepartures()
    {
        var tourRepo = new FakeTourRepository(
        [
            new Tour { Id = "t1", Code = "TOUR-01", Name = "Đà Lạt", Status = TourStatus.CongKhai }
        ]);
        var depRepo = new FakeDepartureRepository(
        [
            new Departure { Id = "d1", TourId = "t1", Code = "DEP-01", MaxSeats = 20, BookedSeats = 5, Status = DepartureStatus.MoDangKy },
            new Departure { Id = "d2", TourId = "t1", Code = "DEP-02", MaxSeats = 20, BookedSeats = 20, Status = DepartureStatus.DaDay }
        ]);

        var handler = new GetPublicTourDeparturesQueryHandler(tourRepo, depRepo);
        var result = await handler.HandleAsync(new GetPublicTourDeparturesQuery("t1"), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("d1", result[0].Id);
        Assert.Equal(15, result[0].RemainingSeats);
    }

    private sealed class FakeTourRepository(IReadOnlyList<Tour> tours) : ITourRepository
    {
        public Task<PagedResult<Tour>> GetPublicToursAsync(PublicTourFilter filter, CancellationToken cancellationToken)
        {
            var items = tours
                .Where(t => t.Status == TourStatus.CongKhai)
                .Where(t => string.IsNullOrWhiteSpace(filter.Search) ||
                            t.Name.Contains(filter.Search, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            return Task.FromResult(new PagedResult<Tour>(items, items.Length, filter.Page, filter.PageSize));
        }

        public Task<Tour?> GetPublicTourByIdAsync(string tourId, CancellationToken cancellationToken) =>
            Task.FromResult(tours.FirstOrDefault(t => t.Id == tourId && t.Status == TourStatus.CongKhai));

        public Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(IReadOnlyCollection<string> tourIds, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Tour>>(tours.Where(t => tourIds.Contains(t.Id) && t.Status == TourStatus.CongKhai).ToArray());
    }

    private sealed class FakeDepartureRepository(IReadOnlyList<Departure> departures) : IDepartureRepository
    {
        public Task<IReadOnlyList<Departure>> GetOpenByTourIdAsync(string tourId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Departure>>(
                departures.Where(d => d.TourId == tourId && d.Status == DepartureStatus.MoDangKy).ToArray());

        public Task<Departure?> GetByIdAsync(string departureId, CancellationToken cancellationToken) =>
            Task.FromResult(departures.FirstOrDefault(d => d.Id == departureId));

        public Task<bool> TryReserveSeatsAsync(string departureId, int seats, CancellationToken cancellationToken) =>
            Task.FromResult(true);
    }
}

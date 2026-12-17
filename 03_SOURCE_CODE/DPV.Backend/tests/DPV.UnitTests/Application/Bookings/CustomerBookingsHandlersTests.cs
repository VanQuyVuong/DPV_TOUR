using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.UnitTests.Application.Bookings;

public sealed class CustomerBookingsHandlersTests
{
    [Fact]
    public async Task CreateBooking_CreatesPendingBookingOwnedByCurrentCustomer()
    {
        var tours = new[] { new Tour("t1", "TOUR-01", "Phu Quoc", "d1", TourStatus.PUBLISHED) };
        var departures = new[] { new Departure("dep1", "t1", new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc), 15, DepartureStatus.OPEN) };
        var bookingRepo = new InMemoryBookingRepository();

        var handler = new CreateBookingCommandHandler(
            new FakeCurrentUserService(true, "cust1"),
            new FakeDepartureRepository(departures),
            new FakeTourRepository(tours),
            bookingRepo,
            new FixedDateTimeProvider(new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc)));

        var result = await handler.HandleAsync(new CreateBookingCommand("dep1"), CancellationToken.None);

        Assert.Equal("cust1", result.CustomerId);
        Assert.Equal("dep1", result.DepartureId);
        Assert.Equal("PENDING", result.Status);
        Assert.StartsWith("BK-20260615-", result.Code);
    }

    [Fact]
    public async Task CreateBooking_RejectsNonOpenOrMissingDeparture()
    {
        var tours = new[] { new Tour("t1", "TOUR-01", "Phu Quoc", "d1", TourStatus.PUBLISHED) };
        var departures = new[]
        {
            new Departure("dep-full", "t1", new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc), 15, DepartureStatus.FULL),
            new Departure("dep-cancel", "t1", new DateTime(2026, 8, 2, 0, 0, 0, DateTimeKind.Utc), 15, DepartureStatus.CANCELLED)
        };

        var handler = new CreateBookingCommandHandler(
            new FakeCurrentUserService(true, "cust1"),
            new FakeDepartureRepository(departures),
            new FakeTourRepository(tours),
            new InMemoryBookingRepository(),
            new FixedDateTimeProvider(DateTime.UtcNow));

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new CreateBookingCommand("missing"), CancellationToken.None));

        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            handler.HandleAsync(new CreateBookingCommand("dep-full"), CancellationToken.None));

        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            handler.HandleAsync(new CreateBookingCommand("dep-cancel"), CancellationToken.None));
    }

    [Fact]
    public async Task GetMyBookings_And_Detail_EnforceCustomerOwnership()
    {
        var repo = new InMemoryBookingRepository(
            new Booking("b1", "BK-1", "cust1", "dep1", BookingStatus.PENDING, DateTime.UtcNow),
            new Booking("b2", "BK-2", "cust2", "dep1", BookingStatus.CONFIRMED, DateTime.UtcNow));

        var listHandler = new GetMyBookingsQueryHandler(new FakeCurrentUserService(true, "cust1"), repo);
        var list = await listHandler.HandleAsync(new GetMyBookingsQuery(), CancellationToken.None);

        Assert.Single(list);
        Assert.Equal("b1", list[0].Id);

        var detailHandler = new GetMyBookingDetailQueryHandler(new FakeCurrentUserService(true, "cust1"), repo);
        var own = await detailHandler.HandleAsync(new GetMyBookingDetailQuery("b1"), CancellationToken.None);
        Assert.Equal("b1", own.Id);

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            detailHandler.HandleAsync(new GetMyBookingDetailQuery("b2"), CancellationToken.None));
    }

    private sealed class FakeCurrentUserService : ICurrentUserService
    {
        public bool IsAuthenticated { get; }
        public string? AccountId { get; }
        public string? Email => "cust@example.com";
        public IReadOnlyList<string> Roles { get; } = ["KHACH_HANG"];

        public FakeCurrentUserService(bool isAuthenticated, string? accountId)
        {
            IsAuthenticated = isAuthenticated;
            AccountId = accountId;
        }
    }

    private sealed class FixedDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow { get; }
        public FixedDateTimeProvider(DateTime utcNow) => UtcNow = utcNow;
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
            Task.FromResult<IReadOnlyList<Departure>>(_departures.Where(d => d.TourId == tourId && d.IsPubliclyVisible()).ToArray());
        public Task<Departure?> GetByIdAsync(string id, CancellationToken cancellationToken) =>
            Task.FromResult(_departures.FirstOrDefault(d => d.Id == id));
    }

    private sealed class InMemoryBookingRepository : IBookingRepository
    {
        private readonly List<Booking> _items = new();
        public InMemoryBookingRepository(params Booking[] seed) => _items.AddRange(seed);

        public Task<Booking> CreateAsync(string code, string customerId, string departureId, DateTime createdAtUtc, CancellationToken cancellationToken)
        {
            var booking = new Booking(Guid.NewGuid().ToString("N"), code, customerId, departureId, BookingStatus.PENDING, createdAtUtc);
            _items.Add(booking);
            return Task.FromResult(booking);
        }

        public Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Booking>>(_items.Where(b => b.CustomerId == customerId).ToArray());

        public Task<Booking?> GetByIdAndCustomerIdAsync(string id, string customerId, CancellationToken cancellationToken) =>
            Task.FromResult(_items.FirstOrDefault(b => b.Id == id && b.CustomerId == customerId));
    }
}

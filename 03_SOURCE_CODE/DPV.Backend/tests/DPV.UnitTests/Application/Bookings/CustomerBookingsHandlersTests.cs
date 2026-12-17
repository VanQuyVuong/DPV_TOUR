using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.UnitTests.Application.Bookings;

public sealed class CustomerBookingsHandlersTests
{
    [Fact]
    public async Task CreateBooking_SimulatePayment_And_GetInvoice_EndToEnd_WithIdorProtection()
    {
        var customerRepo = new InMemoryCustomerRepo();
        var tourRepo = new FakeTourRepo();
        var depRepo = new InMemoryDepartureRepo();
        var bookingRepo = new InMemoryBookingRepo();
        var paymentRepo = new InMemoryPaymentRepo(bookingRepo);
        var uow = new NoOpTransactionUnitOfWork();
        var clock = new FixedClock(new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc));

        var userA = new FakeCurrentUser("acc-A");
        var userB = new FakeCurrentUser("acc-B");

        var createHandler = new CreateBookingCommandHandler(
            userA, customerRepo, depRepo, tourRepo, bookingRepo, uow, clock);

        var created = await createHandler.HandleAsync(new CreateBookingCommand(
            "dep-1",
            "Ăn chay",
            [
                new CreateBookingPassengerInput("Nguyễn A", PassengerType.NguoiLon, null, "NAM", "VN", "0123456789", true, "0901234567", "a@test.com", null),
                new CreateBookingPassengerInput("Bé B", PassengerType.TreEm, null, "NU", "VN", null, false, null, null, null)
            ]), CancellationToken.None);

        Assert.Equal(BookingStatus.ChoThanhToan, created.Status);
        Assert.Equal(PaymentStatus.ChoThanhToan, created.PaymentStatus);
        Assert.Equal(2, created.TotalGuests);
        Assert.Equal(5_000_000m, created.TotalAmount); // 3M adult + 2M child
        Assert.Equal(2, depRepo.BookedSeats);

        // Customer B cannot read Customer A's booking (IDOR protection)
        await customerRepo.EnsureByAccountIdAsync("acc-B", "Khách B", CancellationToken.None);
        var detailForB = new GetMyBookingDetailQueryHandler(userB, customerRepo, bookingRepo);
        await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            detailForB.HandleAsync(new GetMyBookingDetailQuery(created.Id), CancellationToken.None));

        // Customer A simulates payment (3A)
        var payHandler = new SimulateBookingPaymentCommandHandler(
            userA, customerRepo, bookingRepo, paymentRepo, uow, clock);
        var tx = await payHandler.HandleAsync(
            new SimulateBookingPaymentCommand(created.Id, "CHUYEN_KHOAN_QR_MO_PHONG", PaymentStatus.ThanhCong, "idem-1"),
            CancellationToken.None);

        Assert.Equal(PaymentStatus.ThanhCong, tx.Status);
        Assert.Equal(5_000_000m, tx.Amount);

        // Idempotent retry returns same transaction without duplicating
        var txRetry = await payHandler.HandleAsync(
            new SimulateBookingPaymentCommand(created.Id, "CHUYEN_KHOAN_QR_MO_PHONG", PaymentStatus.ThanhCong, "idem-1"),
            CancellationToken.None);
        Assert.Equal(tx.TransactionCode, txRetry.TransactionCode);

        // Customer A fetches invoice + QR (2A)
        var invoiceHandler = new GetBookingInvoiceQueryHandler(
            userA, customerRepo, bookingRepo, depRepo, tourRepo);
        var invoice = await invoiceHandler.HandleAsync(new GetBookingInvoiceQuery(created.Id), CancellationToken.None);

        Assert.Equal(BookingStatus.DaThanhToan, invoice.BookingStatus);
        Assert.Equal(tx.TransactionCode, invoice.TransactionCode);
        Assert.Contains(created.Code, invoice.QrPayload);
    }

    private sealed class FakeCurrentUser(string accountId) : ICurrentUserService
    {
        public bool IsAuthenticated => true;
        public string? AccountId => accountId;
        public string? Email => $"{accountId}@test.local";
        public IReadOnlyList<string> Roles => ["KHACH_HANG"];
        public string? CorrelationId => "corr";
        public string? IpAddress => "127.0.0.1";
    }

    private sealed class FixedClock(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow => utcNow;
    }

    private sealed class NoOpTransactionUnitOfWork : ITransactionUnitOfWork
    {
        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken = default) =>
            operation(cancellationToken);
    }

    private sealed class InMemoryCustomerRepo : ICustomerProfileRepository
    {
        private readonly Dictionary<string, CustomerProfile> _byAccount = new();
        private int _seq;
        public Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken ct) =>
            Task.FromResult(_byAccount.GetValueOrDefault(accountId));
        public Task<CustomerProfile> EnsureByAccountIdAsync(string accountId, string defaultFullName, CancellationToken ct)
        {
            if (_byAccount.TryGetValue(accountId, out var c)) return Task.FromResult(c);
            _seq++;
            var created = new CustomerProfile { Id = $"kh-{_seq}", AccountId = accountId, CustomerCode = $"KH-{_seq:D6}", FullName = defaultFullName };
            _byAccount[accountId] = created;
            return Task.FromResult(created);
        }
        public Task<CustomerProfile> UpsertByAccountIdAsync(string accountId, string fullName, DateTime? dob, string? gender, string? phone, string? address, string? nationality, CancellationToken ct) =>
            EnsureByAccountIdAsync(accountId, fullName, ct);
    }

    private sealed class FakeTourRepo : ITourRepository
    {
        private readonly Tour _tour = new() { Id = "t1", Code = "TOUR-01", Name = "Đà Lạt", Status = TourStatus.CongKhai, AdultPrice = 3_000_000m, ChildPrice = 2_000_000m };
        public Task<PagedResult<Tour>> GetPublicToursAsync(PublicTourFilter filter, CancellationToken ct) =>
            Task.FromResult(new PagedResult<Tour>([_tour], 1, 1, 12));
        public Task<Tour?> GetPublicTourByIdAsync(string tourId, CancellationToken ct) =>
            Task.FromResult<Tour?>(tourId == "t1" ? _tour : null);
        public Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(IReadOnlyCollection<string> tourIds, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Tour>>([_tour]);
    }

    private sealed class InMemoryDepartureRepo : IDepartureRepository
    {
        public int BookedSeats { get; private set; }
        private readonly Departure _dep = new()
        {
            Id = "dep-1", TourId = "t1", Code = "DEP-01", MaxSeats = 10, BookedSeats = 0,
            AdultPrice = 3_000_000m, ChildPrice = 2_000_000m, InfantPrice = 0m, Status = DepartureStatus.MoDangKy
        };
        public Task<IReadOnlyList<Departure>> GetOpenByTourIdAsync(string tourId, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Departure>>([_dep]);
        public Task<Departure?> GetByIdAsync(string departureId, CancellationToken ct) =>
            Task.FromResult<Departure?>(departureId == "dep-1" ? _dep : null);
        public Task<bool> TryReserveSeatsAsync(string departureId, int seats, CancellationToken ct)
        {
            if (BookedSeats + seats > _dep.MaxSeats) return Task.FromResult(false);
            BookedSeats += seats;
            _dep.BookedSeats = BookedSeats;
            return Task.FromResult(true);
        }
    }

    private sealed class InMemoryBookingRepo : IBookingRepository
    {
        public readonly Dictionary<string, Booking> Store = new();
        public Task<Booking> CreateWithPassengersAsync(Booking booking, IReadOnlyList<BookingPassenger> passengers, CancellationToken ct)
        {
            booking.Id = $"bk-{Store.Count + 1}";
            booking.Passengers = passengers;
            Store[booking.Id] = booking;
            return Task.FromResult(booking);
        }
        public Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(string customerId, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Booking>>(Store.Values.Where(b => b.CustomerId == customerId).ToArray());
        public Task<Booking?> GetByIdAsync(string bookingId, CancellationToken ct) =>
            Task.FromResult(Store.GetValueOrDefault(bookingId));
        public Task<bool> TryUpdatePaymentOutcomeAsync(string bookingId, string expectedCurrentStatus, string nextBookingStatus, string nextPaymentStatus, CancellationToken ct)
        {
            if (!Store.TryGetValue(bookingId, out var b) || b.Status != expectedCurrentStatus) return Task.FromResult(false);
            b.Status = nextBookingStatus;
            b.PaymentStatus = nextPaymentStatus;
            return Task.FromResult(true);
        }
    }

    private sealed class InMemoryPaymentRepo(InMemoryBookingRepo bookingRepo) : IPaymentRepository
    {
        private readonly List<PaymentTransaction> _list = [];
        public Task<PaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken ct) =>
            Task.FromResult(_list.FirstOrDefault(p => p.IdempotencyKey == idempotencyKey));
        public Task<IReadOnlyList<PaymentTransaction>> GetByBookingIdAsync(string bookingId, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<PaymentTransaction>>(_list.Where(p => p.BookingId == bookingId).ToArray());
        public Task<PaymentTransaction> CreateAsync(PaymentTransaction payment, CancellationToken ct)
        {
            payment.Id = $"pay-{_list.Count + 1}";
            _list.Add(payment);
            if (bookingRepo.Store.TryGetValue(payment.BookingId, out var b))
            {
                b.Payments = _list.Where(p => p.BookingId == payment.BookingId).ToArray();
            }
            return Task.FromResult(payment);
        }
    }
}

using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Live MongoDB Schema V2 verification test for Customer repositories.
/// Runs when DPV_TEST_MONGODB_URI is provided, targeting an isolated database
/// (default: dpv_tour_dulich_test_customer) and dropping it in finally.
/// Never touches dpv_tour_dulich.
/// </summary>
public sealed class CustomerSchemaV2MongoRepositoryTests
{
    [Fact]
    public async Task LiveMongoDb_CustomerSchemaV2_BookingPaymentWishlistAndCounters_WorkAtomically()
    {
        var connectionString = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_URI");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var databaseName = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_DATABASE") ?? "dpv_tour_dulich_test_customer";
        if (string.Equals(databaseName, "dpv_tour_dulich", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Safety guard: isolated Customer test must not target 'dpv_tour_dulich'.");
        }

        var client = new MongoClient(connectionString);
        var context = new MongoDbContext(client, new MongoDbOptions
        {
            ConnectionString = connectionString,
            DatabaseName = databaseName
        });

        var unitOfWork = new MongoTransactionUnitOfWork(context);
        var customerRepo = new CustomerProfileRepository(context);
        var tourRepo = new TourRepository(context);
        var departureRepo = new DepartureRepository(context);
        var publicDepartureReadRepo = new PublicDepartureReadRepository(context);
        var bookingRepo = new BookingRepository(context);
        var paymentRepo = new PaymentRepository(context);
        var wishlistRepo = new CustomerWishlistRepository(context);

        var db = context.Database;
        var utcNow = DateTime.UtcNow;
        var suffix = Guid.NewGuid().ToString("N")[..8];

        var accountOid = ObjectId.GenerateNewId();
        var banOid = ObjectId.GenerateNewId();
        var loaiTourOid = ObjectId.GenerateNewId();
        var tourOid = ObjectId.GenerateNewId();
        var depOid = ObjectId.GenerateNewId();

        try
        {
            await db.GetCollection<BsonDocument>(MongoCollectionNames.LoaiTour).InsertOneAsync(new BsonDocument
            {
                ["_id"] = loaiTourOid,
                ["ma_loai_tour"] = $"LT_{suffix}",
                ["ten_loai_tour"] = "Bien Dao",
                ["trang_thai"] = "HOAT_DONG"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.Tour).InsertOneAsync(new BsonDocument
            {
                ["_id"] = tourOid,
                ["ma_tour"] = $"TOUR_{suffix}",
                ["ten_tour"] = "Phu Quoc 3N2D Live Test",
                ["mo_ta_ngan"] = "Mo ta ngan",
                ["mo_ta"] = "Mo ta day du",
                ["so_ngay"] = 3,
                ["so_dem"] = 2,
                ["gia_nguoi_lon"] = Decimal128.Parse("4500000"),
                ["so_nguoi_toi_thieu"] = 1,
                ["loai_tour_id"] = loaiTourOid,
                ["ban_id"] = banOid,
                ["trang_thai"] = TourStatus.CongKhai,
                ["nguoi_tao_id"] = accountOid,
                ["ngay_tao"] = utcNow,
                ["anh_bia"] = "/uploads/tours/da-nang-cover.svg",
                ["hinh_anh"] = new BsonArray
                {
                    new BsonDocument
                    {
                        ["url"] = "/uploads/tours/hoi-an-lanterns.svg",
                        ["tieu_de"] = "Hội An",
                        ["mo_ta"] = "Đêm đèn lồng",
                        ["vi_tri"] = "GALLERY",
                        ["thu_tu"] = 1
                    }
                }
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh).InsertOneAsync(new BsonDocument
            {
                ["_id"] = depOid,
                ["tour_id"] = tourOid,
                ["ma_dot"] = $"DOT_{suffix}",
                ["ngay_khoi_hanh"] = utcNow.AddDays(15),
                ["ngay_ket_thuc"] = utcNow.AddDays(18),
                ["so_cho_toi_da"] = 2,
                ["so_cho_da_dat"] = 0,
                ["gia_nguoi_lon"] = Decimal128.Parse("4500000"),
                ["trang_thai"] = DepartureStatus.MoDangKy,
                ["ngay_tao"] = utcNow
            });

            // 1. Verify public tour, media & public departure card read
            var publicTour = await tourRepo.GetPublicTourByIdAsync(tourOid.ToString(), CancellationToken.None);
            Assert.NotNull(publicTour);
            Assert.Equal("Bien Dao", publicTour.TourTypeName);
            Assert.Equal("/uploads/tours/da-nang-cover.svg", publicTour.CoverImageUrl);
            Assert.Single(publicTour.Images);

            var depCards = await publicDepartureReadRepo.GetPublicOpenDeparturesAsync(
                new DPV.Application.Common.Interfaces.PublicDepartureFilter(Search: "Phu Quoc"),
                CancellationToken.None);
            Assert.Single(depCards.Items);
            Assert.Equal(depOid.ToString(), depCards.Items[0].DepartureId);
            Assert.Equal("/uploads/tours/da-nang-cover.svg", depCards.Items[0].CoverImageUrl);

            var depDetail = await publicDepartureReadRepo.GetPublicDepartureDetailAsync(depOid.ToString(), CancellationToken.None);
            Assert.NotNull(depDetail);
            Assert.Single(depDetail.Images);

            // 2. Transaction: ensure KHACH_HANG (COUNTERS KH-000001) + reserve 2/2 seats (DA_DAY) + BOOKING + HANH_KHACH
            var createdBooking = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var customer = await customerRepo.EnsureByAccountIdAsync(accountOid.ToString(), "Nguyen Live Test", ct);
                Assert.Matches(@"^KH-\d{6}$", customer.CustomerCode);

                var reserved = await departureRepo.TryReserveSeatsAsync(depOid.ToString(), 2, ct);
                Assert.True(reserved);

                return await bookingRepo.CreateWithPassengersAsync(
                    new Booking
                    {
                        Code = $"BK-LIVE-{suffix}",
                        CustomerId = customer.Id,
                        DepartureId = depOid.ToString(),
                        BookedAtUtc = utcNow,
                        AdultCount = 2,
                        TotalGuests = 2,
                        AdultUnitPrice = 4_500_000m,
                        TotalAmount = 9_000_000m,
                        Status = BookingStatus.ChoThanhToan,
                        PaymentStatus = PaymentStatus.ChoThanhToan
                    },
                    [
                        new BookingPassenger
                        {
                            FullName = "Nguyen Live Test",
                            PassengerType = PassengerType.NguoiLon,
                            IsContactPerson = true,
                            Phone = "0912000999"
                        },
                        new BookingPassenger
                        {
                            FullName = "Tran Companion",
                            PassengerType = PassengerType.NguoiLon,
                            IsContactPerson = false
                        }
                    ],
                    ct);
            }, CancellationToken.None);

            // Departure must now be DA_DAY and reject further reservations
            var depAfter = await departureRepo.GetByIdAsync(depOid.ToString(), CancellationToken.None);
            Assert.NotNull(depAfter);
            Assert.Equal(2, depAfter.BookedSeats);
            Assert.Equal(DepartureStatus.DaDay, depAfter.Status);
            Assert.False(await departureRepo.TryReserveSeatsAsync(depOid.ToString(), 1, CancellationToken.None));

            // 3. Transaction: simulated payment -> THANH_TOAN + BOOKING.DA_THANH_TOAN
            var idemKey = $"IDEM-LIVE-{suffix}";
            await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await paymentRepo.CreateAsync(new PaymentTransaction
                {
                    BookingId = createdBooking.Id,
                    TransactionCode = $"TX-LIVE-{suffix}",
                    Amount = 9_000_000m,
                    PaymentMethod = "CHUYEN_KHOAN_QR_MO_PHONG",
                    PaymentType = "TOAN_BO",
                    Status = PaymentStatus.ThanhCong,
                    PaidAtUtc = utcNow,
                    IdempotencyKey = idemKey
                }, ct);

                var updated = await bookingRepo.TryUpdatePaymentOutcomeAsync(
                    createdBooking.Id,
                    BookingStatus.ChoThanhToan,
                    BookingStatus.DaThanhToan,
                    PaymentStatus.ThanhCong,
                    ct);
                Assert.True(updated);
                return true;
            }, CancellationToken.None);

            var loadedBooking = await bookingRepo.GetByIdAsync(createdBooking.Id, CancellationToken.None);
            Assert.NotNull(loadedBooking);
            Assert.Equal(BookingStatus.DaThanhToan, loadedBooking.Status);
            Assert.Equal(2, loadedBooking.Passengers.Count);
            Assert.Single(loadedBooking.Payments);

            // 4. Wishlist idempotency
            var w1 = await wishlistRepo.AddIdempotentAsync(createdBooking.CustomerId, tourOid.ToString(), utcNow, CancellationToken.None);
            var w2 = await wishlistRepo.AddIdempotentAsync(createdBooking.CustomerId, tourOid.ToString(), utcNow, CancellationToken.None);
            Assert.Equal(w1.Id, w2.Id);
        }
        finally
        {
            await client.DropDatabaseAsync(databaseName);
        }
    }
}

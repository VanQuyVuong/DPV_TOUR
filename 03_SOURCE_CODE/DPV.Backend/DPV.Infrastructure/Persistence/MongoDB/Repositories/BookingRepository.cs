using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly MongoDbContext _context;

    public BookingRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerBookingV2Document> Bookings =>
        _context.Database.GetCollection<CustomerBookingV2Document>(MongoCollectionNames.Booking);

    private IMongoCollection<CustomerHanhKhachV2Document> Passengers =>
        _context.Database.GetCollection<CustomerHanhKhachV2Document>(MongoCollectionNames.HanhKhach);

    private IMongoCollection<CustomerThanhToanV2Document> Payments =>
        _context.Database.GetCollection<CustomerThanhToanV2Document>(MongoCollectionNames.ThanhToan);

    public async Task<Booking> CreateWithPassengersAsync(
        Booking booking,
        IReadOnlyList<BookingPassenger> passengers,
        CancellationToken cancellationToken)
    {
        var bookingOid = ObjectId.GenerateNewId();
        var doc = new CustomerBookingV2Document
        {
            Id = bookingOid,
            MaBooking = booking.Code,
            KhachHangId = ObjectId.Parse(booking.CustomerId),
            DotKhoiHanhId = ObjectId.Parse(booking.DepartureId),
            ThoiGianDat = booking.BookedAtUtc,
            ThoiGianHetHanGiuCho = booking.HoldExpiresAtUtc,
            SoNguoiLon = booking.AdultCount,
            SoTreEm = booking.ChildCount,
            SoEmBe = booking.InfantCount,
            TongSoNguoi = booking.TotalGuests,
            GiaNguoiLon = booking.AdultUnitPrice,
            GiaTreEm = booking.ChildUnitPrice,
            GiaEmBe = booking.InfantUnitPrice,
            TongTien = booking.TotalAmount,
            TrangThai = booking.Status,
            PaymentStatus = booking.PaymentStatus,
            GhiChu = booking.Note,
            Currency = string.IsNullOrWhiteSpace(booking.Currency) ? "VND" : booking.Currency,
            CapacitySeats = booking.CapacitySeats,
            PriceSnapshotAt = booking.PriceSnapshotAtUtc
        };

        var passengerDocs = passengers.Select(p => new CustomerHanhKhachV2Document
        {
            Id = ObjectId.GenerateNewId(),
            BookingId = bookingOid,
            HoTen = p.FullName.Trim(),
            NgaySinh = p.DateOfBirthUtc,
            GioiTinh = string.IsNullOrWhiteSpace(p.Gender) ? null : p.Gender.Trim(),
            LoaiHanhKhach = p.PassengerType,
            SoGiayTo = string.IsNullOrWhiteSpace(p.DocumentNumber) ? null : p.DocumentNumber.Trim(),
            QuocTich = string.IsNullOrWhiteSpace(p.Nationality) ? null : p.Nationality.Trim(),
            SoDienThoai = string.IsNullOrWhiteSpace(p.Phone) ? null : p.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(p.Email) ? null : p.Email.Trim(),
            LaNguoiLienHe = p.IsContactPerson,
            GhiChu = string.IsNullOrWhiteSpace(p.Note) ? null : p.Note.Trim()
        }).ToList();

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await Bookings.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
            if (passengerDocs.Count > 0)
            {
                await Passengers.InsertManyAsync(session, passengerDocs, cancellationToken: cancellationToken);
            }
        }
        else
        {
            await Bookings.InsertOneAsync(doc, cancellationToken: cancellationToken);
            if (passengerDocs.Count > 0)
            {
                await Passengers.InsertManyAsync(passengerDocs, cancellationToken: cancellationToken);
            }
        }

        return Map(doc, passengerDocs, []);
    }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(customerId, out var oid))
        {
            return [];
        }

        var docs = await Bookings
            .Find(b => b.KhachHangId == oid)
            .SortByDescending(b => b.ThoiGianDat)
            .ToListAsync(cancellationToken);

        return docs.Select(d => Map(d, [], [])).ToArray();
    }

    public async Task<Booking?> GetByIdAsync(string bookingId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(bookingId, out var oid))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await Bookings.Find(session, b => b.Id == oid).FirstOrDefaultAsync(cancellationToken)
            : await Bookings.Find(b => b.Id == oid).FirstOrDefaultAsync(cancellationToken);

        if (doc is null)
        {
            return null;
        }

        var passengerDocs = session is not null
            ? await Passengers.Find(session, p => p.BookingId == oid).ToListAsync(cancellationToken)
            : await Passengers.Find(p => p.BookingId == oid).ToListAsync(cancellationToken);

        var paymentDocs = session is not null
            ? await Payments.Find(session, p => p.BookingId == oid).ToListAsync(cancellationToken)
            : await Payments.Find(p => p.BookingId == oid).ToListAsync(cancellationToken);

        return Map(doc, passengerDocs, paymentDocs);
    }

    public async Task<bool> TryUpdatePaymentOutcomeAsync(
        string bookingId,
        string expectedCurrentStatus,
        string nextBookingStatus,
        string nextPaymentStatus,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(bookingId, out var oid))
        {
            return false;
        }

        var filter = Builders<CustomerBookingV2Document>.Filter.And(
            Builders<CustomerBookingV2Document>.Filter.Eq(b => b.Id, oid),
            Builders<CustomerBookingV2Document>.Filter.Eq(b => b.TrangThai, expectedCurrentStatus));

        var update = Builders<CustomerBookingV2Document>.Update
            .Set(b => b.TrangThai, nextBookingStatus)
            .Set(b => b.PaymentStatus, nextPaymentStatus);

        var session = MongoTransactionContext.CurrentSession;
        var result = session is not null
            ? await Bookings.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken)
            : await Bookings.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);

        return result.ModifiedCount == 1;
    }

    private static Booking Map(
        CustomerBookingV2Document d,
        IReadOnlyList<CustomerHanhKhachV2Document> passengerDocs,
        IReadOnlyList<CustomerThanhToanV2Document> paymentDocs) => new()
        {
            Id = d.Id.ToString(),
            Code = d.MaBooking,
            CustomerId = d.KhachHangId.ToString(),
            DepartureId = d.DotKhoiHanhId.ToString(),
            BookedAtUtc = d.ThoiGianDat,
            HoldExpiresAtUtc = d.ThoiGianHetHanGiuCho,
            AdultCount = d.SoNguoiLon,
            ChildCount = d.SoTreEm,
            InfantCount = d.SoEmBe,
            TotalGuests = d.TongSoNguoi,
            AdultUnitPrice = d.GiaNguoiLon,
            ChildUnitPrice = d.GiaTreEm,
            InfantUnitPrice = d.GiaEmBe,
            TotalAmount = d.TongTien,
            Status = d.TrangThai,
            PaymentStatus = d.PaymentStatus,
            Note = d.GhiChu,
            Currency = d.Currency,
            CapacitySeats = d.CapacitySeats,
            PriceSnapshotAtUtc = d.PriceSnapshotAt,
            Passengers = passengerDocs.Select(p => new BookingPassenger
            {
                Id = p.Id.ToString(),
                BookingId = p.BookingId.ToString(),
                FullName = p.HoTen,
                DateOfBirthUtc = p.NgaySinh,
                Gender = p.GioiTinh,
                PassengerType = p.LoaiHanhKhach,
                DocumentNumber = p.SoGiayTo,
                Nationality = p.QuocTich,
                Phone = p.SoDienThoai,
                Email = p.Email,
                IsContactPerson = p.LaNguoiLienHe,
                Note = p.GhiChu
            }).ToArray(),
            Payments = paymentDocs.Select(p => new PaymentTransaction
            {
                Id = p.Id.ToString(),
                BookingId = p.BookingId.ToString(),
                TransactionCode = p.MaGiaoDich,
                Amount = p.SoTien,
                PaymentMethod = p.PhuongThuc,
                PaymentType = p.LoaiThanhToan,
                Status = p.TrangThai,
                PaidAtUtc = p.ThoiGianThanhToan,
                Note = p.GhiChu,
                ProviderReference = p.ProviderReference,
                IdempotencyKey = p.IdempotencyKey
            }).ToArray()
        };
}

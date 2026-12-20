using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class BookingCancellationRepository(MongoDbContext context) : IBookingCancellationRepository
{
    private IMongoCollection<BsonDocument> Bookings =>
        context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Booking);

    private IMongoCollection<BsonDocument> Departures =>
        context.Database.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<BsonDocument> Refunds =>
        context.Database.GetCollection<BsonDocument>(MongoCollectionNames.HoanTien);

    private IMongoCollection<BsonDocument> AuditLogs =>
        context.Database.GetCollection<BsonDocument>(MongoCollectionNames.NhatKyHeThong);

    public async Task<DateTime?> GetDepartureStartDateUtcAsync(string departureId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid)) return null;
        var doc = await Departures
            .Find(Builders<BsonDocument>.Filter.Eq("_id", depOid))
            .Project(Builders<BsonDocument>.Projection.Include("ngay_khoi_hanh"))
            .FirstOrDefaultAsync(cancellationToken);

        if (doc is null || !doc.TryGetValue("ngay_khoi_hanh", out var val) || val.IsBsonNull)
            return null;

        return val.ToUniversalTime();
    }

    public async Task ExecuteCancellationAsync(BookingCancellationExecuteInput input, CancellationToken cancellationToken = default)
    {
        var bookingOid = ObjectId.Parse(input.BookingId);
        var departureOid = ObjectId.Parse(input.DepartureId);
        var actorOid = ObjectId.Parse(input.ActorAccountId);
        var session = MongoTransactionContext.CurrentSession;

        // 1. Update BOOKING status to DA_HUY (preserve Schema V2 payment_status enum!)
        var bookingUpdate = Builders<BsonDocument>.Update
            .Set("trang_thai", "DA_HUY")
            .Set("ly_do_huy", input.Reason)
            .Set("thoi_gian_huy", input.CancelledAtUtc)
            .Set("phi_huy", new BsonDecimal128(input.FeeAmount))
            .Set("so_tien_hoan", new BsonDecimal128(input.RefundAmount))
            .Set("phan_tram_phi_huy", input.FeePercent)
            .Set("phan_tram_hoan_tien", input.RefundPercent);

        var bookingFilter = Builders<BsonDocument>.Filter.Eq("_id", bookingOid);
        if (session is not null)
            await Bookings.UpdateOneAsync(session, bookingFilter, bookingUpdate, cancellationToken: cancellationToken);
        else
            await Bookings.UpdateOneAsync(bookingFilter, bookingUpdate, cancellationToken: cancellationToken);

        // 2. Restore seats on DOT_KHOI_HANH & reopen if DA_DAY
        var depFilter = Builders<BsonDocument>.Filter.Eq("_id", departureOid);
        var depDoc = session is not null
            ? await Departures.Find(session, depFilter).FirstOrDefaultAsync(cancellationToken)
            : await Departures.Find(depFilter).FirstOrDefaultAsync(cancellationToken);

        if (depDoc is not null)
        {
            var currentBooked = depDoc.TryGetValue("so_cho_da_dat", out var bookedVal) && bookedVal.IsNumeric
                ? bookedVal.ToInt32()
                : 0;
            var nextBooked = Math.Max(0, currentBooked - Math.Max(0, input.SeatsToRestore));
            var depStatus = depDoc.TryGetValue("trang_thai", out var stVal) && stVal.IsString ? stVal.AsString : "";

            var depUpdate = Builders<BsonDocument>.Update.Set("so_cho_da_dat", nextBooked);
            if (string.Equals(depStatus, "DA_DAY", StringComparison.OrdinalIgnoreCase))
            {
                depUpdate = depUpdate.Set("trang_thai", "MO_DANG_KY");
            }

            if (session is not null)
                await Departures.UpdateOneAsync(session, depFilter, depUpdate, cancellationToken: cancellationToken);
            else
                await Departures.UpdateOneAsync(depFilter, depUpdate, cancellationToken: cancellationToken);
        }

        // 3. Insert refund record into HOAN_TIEN (exact Schema V2 required fields: booking_id, so_tien, trang_thai, thoi_gian_tao)
        if (input.IsPaid && input.RefundAmount > 0m)
        {
            var refundDoc = new BsonDocument
            {
                ["_id"] = ObjectId.GenerateNewId(),
                ["booking_id"] = bookingOid,
                ["huy_booking_id"] = BsonNull.Value,
                ["so_tien"] = new BsonDecimal128(input.RefundAmount),
                ["ly_do"] = input.Reason,
                ["trang_thai"] = "CHO_XU_LY",
                ["nguoi_xu_ly_id"] = BsonNull.Value,
                ["thoi_gian_tao"] = input.CancelledAtUtc,
                ["thoi_gian_hoan"] = BsonNull.Value,
                ["ma_giao_dich_hoan"] = BsonNull.Value,
                ["ghi_chu"] = $"Phí hủy {input.FeePercent}% ({input.FeeAmount:N0} VND) — Hoàn {input.RefundPercent}%",
                ["thanh_toan_id"] = BsonNull.Value,
                ["idempotency_key"] = $"REFUND-{input.BookingCode}-{input.CancelledAtUtc:yyyyMMddHHmmss}"
            };

            if (session is not null)
                await Refunds.InsertOneAsync(session, refundDoc, cancellationToken: cancellationToken);
            else
                await Refunds.InsertOneAsync(refundDoc, cancellationToken: cancellationToken);
        }

        // 4. Write audit log in NHAT_KY_HE_THONG (exact Schema V2 field names)
        var auditDoc = new BsonDocument
        {
            ["_id"] = ObjectId.GenerateNewId(),
            ["tai_khoan_id"] = actorOid,
            ["hanh_dong"] = "CANCEL_BOOKING",
            ["ten_bang"] = MongoCollectionNames.Booking,
            ["id_ban_ghi"] = bookingOid,
            ["du_lieu_cu"] = BsonNull.Value,
            ["du_lieu_moi"] = new BsonDocument
            {
                ["ma_booking"] = input.BookingCode,
                ["trang_thai"] = "DA_HUY",
                ["phi_huy"] = new BsonDecimal128(input.FeeAmount),
                ["so_tien_hoan"] = new BsonDecimal128(input.RefundAmount),
                ["ly_do_huy"] = input.Reason
            },
            ["dia_chi_ip"] = BsonNull.Value,
            ["ngay_tao"] = input.CancelledAtUtc,
            ["resource_type"] = "BOOKING",
            ["resource_id"] = bookingOid,
            ["ket_qua"] = "THANH_CONG",
            ["correlation_id"] = BsonNull.Value
        };

        if (session is not null)
            await AuditLogs.InsertOneAsync(session, auditDoc, cancellationToken: cancellationToken);
        else
            await AuditLogs.InsertOneAsync(auditDoc, cancellationToken: cancellationToken);
    }
}

using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly MongoDbContext _context;

    public PaymentRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerThanhToanV2Document> Payments =>
        _context.Database.GetCollection<CustomerThanhToanV2Document>(MongoCollectionNames.ThanhToan);

    public async Task<PaymentTransaction?> GetByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await Payments.Find(session, p => p.IdempotencyKey == idempotencyKey).FirstOrDefaultAsync(cancellationToken)
            : await Payments.Find(p => p.IdempotencyKey == idempotencyKey).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : Map(doc);
    }

    public async Task<IReadOnlyList<PaymentTransaction>> GetByBookingIdAsync(
        string bookingId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(bookingId, out var oid))
        {
            return [];
        }

        var docs = await Payments
            .Find(p => p.BookingId == oid)
            .ToListAsync(cancellationToken);

        return docs.Select(Map).ToArray();
    }

    public async Task<PaymentTransaction> CreateAsync(
        PaymentTransaction payment,
        CancellationToken cancellationToken)
    {
        var doc = new CustomerThanhToanV2Document
        {
            Id = ObjectId.GenerateNewId(),
            BookingId = ObjectId.Parse(payment.BookingId),
            MaGiaoDich = payment.TransactionCode,
            SoTien = payment.Amount,
            PhuongThuc = payment.PaymentMethod,
            LoaiThanhToan = payment.PaymentType,
            TrangThai = payment.Status,
            ThoiGianThanhToan = payment.PaidAtUtc,
            GhiChu = payment.Note,
            ProviderReference = payment.ProviderReference,
            IdempotencyKey = payment.IdempotencyKey
        };

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await Payments.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
        }
        else
        {
            await Payments.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }

        return Map(doc);
    }

    private static PaymentTransaction Map(CustomerThanhToanV2Document d) => new()
    {
        Id = d.Id.ToString(),
        BookingId = d.BookingId.ToString(),
        TransactionCode = d.MaGiaoDich,
        Amount = d.SoTien,
        PaymentMethod = d.PhuongThuc,
        PaymentType = d.LoaiThanhToan,
        Status = d.TrangThai,
        PaidAtUtc = d.ThoiGianThanhToan,
        Note = d.GhiChu,
        ProviderReference = d.ProviderReference,
        IdempotencyKey = d.IdempotencyKey
    };
}

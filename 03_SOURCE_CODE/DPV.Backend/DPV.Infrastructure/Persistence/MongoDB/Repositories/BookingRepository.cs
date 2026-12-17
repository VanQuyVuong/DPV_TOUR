using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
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
        _context = context;
    }

    public async Task<Booking> CreateAsync(
        string code,
        string customerId,
        string departureId,
        DateTime createdAtUtc,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(customerId, out var customerObjectId))
        {
            throw new ArgumentException("CustomerId không phải ObjectId hợp lệ.", nameof(customerId));
        }

        if (!ObjectId.TryParse(departureId, out var departureObjectId))
        {
            throw new ArgumentException("DepartureId không phải ObjectId hợp lệ.", nameof(departureId));
        }

        var doc = new BookingDocument
        {
            Id = ObjectId.GenerateNewId(),
            Code = code,
            CustomerId = customerObjectId,
            DepartureId = departureObjectId,
            Status = nameof(BookingStatus.PENDING),
            CreatedAtUtc = DateTime.SpecifyKind(createdAtUtc, DateTimeKind.Utc)
        };

        await _context.Bookings.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return MapToDomain(doc);
    }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(customerId, out var customerObjectId))
        {
            return Array.Empty<Booking>();
        }

        var filter = Builders<BookingDocument>.Filter.Eq(x => x.CustomerId, customerObjectId);
        var docs = await _context.Bookings
            .Find(filter)
            .SortByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return docs.Select(MapToDomain).ToArray();
    }

    public async Task<Booking?> GetByIdAndCustomerIdAsync(
        string id,
        string customerId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out var bookingObjectId) ||
            !ObjectId.TryParse(customerId, out var customerObjectId))
        {
            return null;
        }

        var filter = Builders<BookingDocument>.Filter.And(
            Builders<BookingDocument>.Filter.Eq(x => x.Id, bookingObjectId),
            Builders<BookingDocument>.Filter.Eq(x => x.CustomerId, customerObjectId));

        var doc = await _context.Bookings.Find(filter).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : MapToDomain(doc);
    }

    private static Booking MapToDomain(BookingDocument doc)
    {
        var status = Enum.TryParse<BookingStatus>(doc.Status, ignoreCase: false, out var parsed)
            ? parsed
            : BookingStatus.PENDING;

        return new Booking(
            id: doc.Id.ToString(),
            code: doc.Code,
            customerId: doc.CustomerId.ToString(),
            departureId: doc.DepartureId.ToString(),
            status: status,
            createdAtUtc: DateTime.SpecifyKind(doc.CreatedAtUtc, DateTimeKind.Utc));
    }
}

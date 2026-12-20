using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class DepartureRepository : IDepartureRepository
{
    private readonly MongoDbContext _context;

    public DepartureRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerDotKhoiHanhV2Document> Departures =>
        _context.Database.GetCollection<CustomerDotKhoiHanhV2Document>(MongoCollectionNames.DotKhoiHanh);

    public async Task<IReadOnlyList<Departure>> GetOpenByTourIdAsync(string tourId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(tourId, out var oid))
        {
            return [];
        }

        var docs = await Departures
            .Find(d => d.TourId == oid && d.TrangThai == DepartureStatus.MoDangKy)
            .SortBy(d => d.NgayKhoiHanh)
            .ToListAsync(cancellationToken);

        return docs.Select(Map).ToArray();
    }

    public async Task<Departure?> GetByIdAsync(string departureId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(departureId, out var oid))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await Departures.Find(session, d => d.Id == oid).FirstOrDefaultAsync(cancellationToken)
            : await Departures.Find(d => d.Id == oid).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : Map(doc);
    }

    public async Task<bool> TryReserveSeatsAsync(string departureId, int seats, CancellationToken cancellationToken)
    {
        if (seats <= 0 || !ObjectId.TryParse(departureId, out var oid))
        {
            return false;
        }

        var filter = Builders<CustomerDotKhoiHanhV2Document>.Filter.And(
            Builders<CustomerDotKhoiHanhV2Document>.Filter.Eq(d => d.Id, oid),
            Builders<CustomerDotKhoiHanhV2Document>.Filter.Eq(d => d.TrangThai, DepartureStatus.MoDangKy),
            new BsonDocument("$expr", new BsonDocument("$lte", new BsonArray
            {
                new BsonDocument("$add", new BsonArray { "$so_cho_da_dat", seats }),
                "$so_cho_toi_da"
            })));

        var update = Builders<CustomerDotKhoiHanhV2Document>.Update.Inc(d => d.SoChoDaDat, seats);
        var options = new FindOneAndUpdateOptions<CustomerDotKhoiHanhV2Document>
        {
            ReturnDocument = ReturnDocument.After
        };

        var session = MongoTransactionContext.CurrentSession;
        var updated = session is not null
            ? await Departures.FindOneAndUpdateAsync(session, filter, update, options, cancellationToken)
            : await Departures.FindOneAndUpdateAsync(filter, update, options, cancellationToken);

        if (updated is null)
        {
            return false;
        }

        if (updated.SoChoDaDat >= updated.SoChoToiDa && updated.TrangThai == DepartureStatus.MoDangKy)
        {
            var markFullFilter = Builders<CustomerDotKhoiHanhV2Document>.Filter.Eq(d => d.Id, oid);
            var markFullUpdate = Builders<CustomerDotKhoiHanhV2Document>.Update.Set(d => d.TrangThai, DepartureStatus.DaDay);
            if (session is not null)
            {
                await Departures.UpdateOneAsync(session, markFullFilter, markFullUpdate, cancellationToken: cancellationToken);
            }
            else
            {
                await Departures.UpdateOneAsync(markFullFilter, markFullUpdate, cancellationToken: cancellationToken);
            }
        }

        return true;
    }

    private static Departure Map(CustomerDotKhoiHanhV2Document d) => new()
    {
        Id = d.Id.ToString(),
        TourId = d.TourId.ToString(),
        Code = d.MaDot,
        StartDateUtc = d.NgayKhoiHanh,
        EndDateUtc = d.NgayKetThuc,
        MaxSeats = d.SoChoToiDa,
        BookedSeats = d.SoChoDaDat,
        AdultPrice = d.GiaNguoiLon,
        ChildPrice = d.GiaTreEm,
        InfantPrice = d.GiaEmBe,
        Status = d.TrangThai,
        CreatedAtUtc = d.NgayTao
    };
}

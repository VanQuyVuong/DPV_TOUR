using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class DepartureRepository : IDepartureRepository
{
    private static readonly string[] PublicStatuses =
    [
        nameof(DepartureStatus.OPEN),
        nameof(DepartureStatus.FULL)
    ];

    private readonly MongoDbContext _context;

    public DepartureRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Departure>> GetPublicByTourIdAsync(
        string tourId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(tourId, out var tourObjectId))
        {
            return Array.Empty<Departure>();
        }

        var filter = Builders<DepartureDocument>.Filter.And(
            Builders<DepartureDocument>.Filter.Eq(x => x.TourId, tourObjectId),
            Builders<DepartureDocument>.Filter.In(x => x.Status, PublicStatuses));

        var docs = await _context.Departures
            .Find(filter)
            .SortBy(x => x.StartDateUtc)
            .ToListAsync(cancellationToken);

        return docs.Select(TourCatalogDocumentMapper.ToDomain).ToArray();
    }

    public async Task<Departure?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return null;
        }

        var filter = Builders<DepartureDocument>.Filter.Eq(x => x.Id, objectId);
        var doc = await _context.Departures.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : TourCatalogDocumentMapper.ToDomain(doc);
    }
}

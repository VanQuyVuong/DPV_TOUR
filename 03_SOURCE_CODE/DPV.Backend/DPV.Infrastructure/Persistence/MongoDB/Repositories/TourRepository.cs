using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class TourRepository : ITourRepository
{
    private readonly MongoDbContext _context;

    public TourRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Tour>> GetPublishedAsync(CancellationToken cancellationToken)
    {
        var filter = Builders<TourDocument>.Filter.Eq(x => x.Status, nameof(TourStatus.PUBLISHED));
        var docs = await _context.Tours
            .Find(filter)
            .SortBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return docs.Select(TourCatalogDocumentMapper.ToDomain).ToArray();
    }

    public async Task<Tour?> GetPublishedByIdAsync(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            return null;
        }

        var filter = Builders<TourDocument>.Filter.And(
            Builders<TourDocument>.Filter.Eq(x => x.Id, objectId),
            Builders<TourDocument>.Filter.Eq(x => x.Status, nameof(TourStatus.PUBLISHED)));

        var doc = await _context.Tours
            .Find(filter)
            .FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : TourCatalogDocumentMapper.ToDomain(doc);
    }
}

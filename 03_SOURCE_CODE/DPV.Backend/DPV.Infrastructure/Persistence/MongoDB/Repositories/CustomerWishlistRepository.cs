using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class CustomerWishlistRepository : ICustomerWishlistRepository
{
    private readonly MongoDbContext _context;

    public CustomerWishlistRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerTourYeuThichV2Document> Wishlists =>
        _context.Database.GetCollection<CustomerTourYeuThichV2Document>(MongoCollectionNames.TourYeuThich);

    public async Task<IReadOnlyList<TourWishlistItem>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(customerId, out var oid))
        {
            return [];
        }

        var docs = await Wishlists
            .Find(w => w.KhachHangId == oid)
            .SortByDescending(w => w.NgayTao)
            .ToListAsync(cancellationToken);

        return docs.Select(Map).ToArray();
    }

    public async Task<TourWishlistItem> AddIdempotentAsync(
        string customerId,
        string tourId,
        DateTime createdAtUtc,
        CancellationToken cancellationToken)
    {
        var customerOid = ObjectId.Parse(customerId);
        var tourOid = ObjectId.Parse(tourId);

        var existing = await Wishlists
            .Find(w => w.KhachHangId == customerOid && w.TourId == tourOid)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing is not null)
        {
            return Map(existing);
        }

        var doc = new CustomerTourYeuThichV2Document
        {
            Id = ObjectId.GenerateNewId(),
            KhachHangId = customerOid,
            TourId = tourOid,
            NgayTao = createdAtUtc
        };

        try
        {
            await Wishlists.InsertOneAsync(doc, cancellationToken: cancellationToken);
            return Map(doc);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            var concurrent = await Wishlists
                .Find(w => w.KhachHangId == customerOid && w.TourId == tourOid)
                .FirstAsync(cancellationToken);
            return Map(concurrent);
        }
    }

    public async Task RemoveAsync(string customerId, string tourId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(customerId, out var customerOid) ||
            !ObjectId.TryParse(tourId, out var tourOid))
        {
            return;
        }

        await Wishlists.DeleteOneAsync(
            w => w.KhachHangId == customerOid && w.TourId == tourOid,
            cancellationToken);
    }

    private static TourWishlistItem Map(CustomerTourYeuThichV2Document d) => new()
    {
        Id = d.Id.ToString(),
        CustomerId = d.KhachHangId.ToString(),
        TourId = d.TourId.ToString(),
        CreatedAtUtc = d.NgayTao
    };
}

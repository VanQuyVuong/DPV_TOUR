using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class CustomerProfileRepository : ICustomerProfileRepository
{
    private readonly MongoDbContext _context;

    public CustomerProfileRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId))
        {
            return null;
        }

        var filter = Builders<CustomerProfileDocument>.Filter.Eq(x => x.AccountId, accountObjectId);
        var doc = await _context.CustomerProfiles.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : MapToDomain(doc);
    }

    public async Task<CustomerProfile> UpsertByAccountIdAsync(
        string accountId,
        string fullName,
        string? phone,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId))
        {
            throw new ArgumentException("AccountId không phải ObjectId hợp lệ.", nameof(accountId));
        }

        var filter = Builders<CustomerProfileDocument>.Filter.Eq(x => x.AccountId, accountObjectId);
        var update = Builders<CustomerProfileDocument>.Update
            .Set(x => x.FullName, fullName)
            .Set(x => x.Phone, phone)
            .SetOnInsert(x => x.AccountId, accountObjectId);

        var options = new FindOneAndUpdateOptions<CustomerProfileDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        var doc = await _context.CustomerProfiles.FindOneAndUpdateAsync(
            filter,
            update,
            options,
            cancellationToken);

        return MapToDomain(doc);
    }

    private static CustomerProfile MapToDomain(CustomerProfileDocument doc) =>
        new(doc.Id.ToString(), doc.AccountId.ToString(), doc.FullName, doc.Phone);
}

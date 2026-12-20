using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class CustomerProfileRepository : ICustomerProfileRepository
{
    private const string CustomerCounterId = "KHACH_HANG";
    private readonly MongoDbContext _context;

    public CustomerProfileRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerKhachHangV2Document> Customers =>
        _context.Database.GetCollection<CustomerKhachHangV2Document>(MongoCollectionNames.KhachHang);

    private IMongoCollection<CustomerCounterDocument> Counters =>
        _context.Database.GetCollection<CustomerCounterDocument>(MongoCollectionNames.Counters);

    public async Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(accountId, out var oid))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await Customers.Find(session, c => c.TaiKhoanId == oid).FirstOrDefaultAsync(cancellationToken)
            : await Customers.Find(c => c.TaiKhoanId == oid).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : Map(doc);
    }

    public async Task<CustomerProfile> EnsureByAccountIdAsync(
        string accountId,
        string defaultFullName,
        CancellationToken cancellationToken)
    {
        var existing = await GetByAccountIdAsync(accountId, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var accountOid = ObjectId.Parse(accountId);
        var nextCode = await GenerateNextCustomerCodeAsync(cancellationToken);
        var doc = new CustomerKhachHangV2Document
        {
            Id = ObjectId.GenerateNewId(),
            TaiKhoanId = accountOid,
            MaKhachHang = nextCode,
            HoTen = string.IsNullOrWhiteSpace(defaultFullName) ? "Khách hàng DPV" : defaultFullName.Trim(),
            NgayTao = DateTime.UtcNow
        };

        var session = MongoTransactionContext.CurrentSession;
        try
        {
            if (session is not null)
            {
                await Customers.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
            }
            else
            {
                await Customers.InsertOneAsync(doc, cancellationToken: cancellationToken);
            }
            return Map(doc);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            var concurrent = await GetByAccountIdAsync(accountId, cancellationToken);
            if (concurrent is not null)
            {
                return concurrent;
            }
            throw;
        }
    }

    public async Task<CustomerProfile> UpsertByAccountIdAsync(
        string accountId,
        string fullName,
        DateTime? dateOfBirthUtc,
        string? gender,
        string? phone,
        string? address,
        string? nationality,
        CancellationToken cancellationToken)
    {
        var ensured = await EnsureByAccountIdAsync(accountId, fullName, cancellationToken);
        var oid = ObjectId.Parse(ensured.Id);

        var update = Builders<CustomerKhachHangV2Document>.Update
            .Set(c => c.HoTen, fullName.Trim())
            .Set(c => c.NgaySinh, dateOfBirthUtc)
            .Set(c => c.GioiTinh, string.IsNullOrWhiteSpace(gender) ? null : gender.Trim())
            .Set(c => c.SoDienThoai, string.IsNullOrWhiteSpace(phone) ? null : phone.Trim())
            .Set(c => c.DiaChi, string.IsNullOrWhiteSpace(address) ? null : address.Trim())
            .Set(c => c.QuocTich, string.IsNullOrWhiteSpace(nationality) ? null : nationality.Trim());

        var options = new FindOneAndUpdateOptions<CustomerKhachHangV2Document>
        {
            ReturnDocument = ReturnDocument.After
        };

        var filter = Builders<CustomerKhachHangV2Document>.Filter.Eq(c => c.Id, oid);
        var session = MongoTransactionContext.CurrentSession;
        var updated = session is not null
            ? await Customers.FindOneAndUpdateAsync(session, filter, update, options, cancellationToken)
            : await Customers.FindOneAndUpdateAsync(filter, update, options, cancellationToken);

        return Map(updated);
    }

    private async Task<string> GenerateNextCustomerCodeAsync(CancellationToken cancellationToken)
    {
        var filter = Builders<CustomerCounterDocument>.Filter.Eq(c => c.Id, CustomerCounterId);
        var update = Builders<CustomerCounterDocument>.Update.Inc(c => c.Seq, 1L);
        var options = new FindOneAndUpdateOptions<CustomerCounterDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        // Sequence counter runs outside the transaction so concurrent customer creations don't abort on write conflict.
        var counter = await Counters.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
        return $"KH-{counter.Seq:D6}";
    }

    private static CustomerProfile Map(CustomerKhachHangV2Document d) => new()
    {
        Id = d.Id.ToString(),
        AccountId = d.TaiKhoanId.ToString(),
        CustomerCode = d.MaKhachHang,
        FullName = d.HoTen,
        DateOfBirthUtc = d.NgaySinh,
        Gender = d.GioiTinh,
        Phone = d.SoDienThoai,
        Address = d.DiaChi,
        Nationality = d.QuocTich,
        CreatedAtUtc = d.NgayTao
    };
}

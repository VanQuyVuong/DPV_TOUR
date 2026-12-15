using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private const int DuplicateKeyErrorCode = 11000;
    private readonly MongoDbContext _context;

    public AccountRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string GenerateId() => ObjectId.GenerateNewId().ToString();

    public async Task<Account?> GetByIdAsync(string accountId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var objectId))
        {
            return null;
        }

        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, objectId);
        var doc = await FindFirstOrDefaultAsync(filter, cancellationToken);
        return doc is null ? null : IdentityDocumentMapper.ToDomain(doc);
    }

    public async Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Email, normalizedEmail);
        var doc = await FindFirstOrDefaultAsync(filter, cancellationToken);
        return doc is null ? null : IdentityDocumentMapper.ToDomain(doc);
    }

    public async Task<Account?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.TenDangNhap, username);
        var doc = await FindFirstOrDefaultAsync(filter, cancellationToken);
        return doc is null ? null : IdentityDocumentMapper.ToDomain(doc);
    }

    public async Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Email, normalizedEmail);
        return await ExistsAsync(filter, cancellationToken);
    }

    public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.TenDangNhap, username);
        return await ExistsAsync(filter, cancellationToken);
    }

    public async Task CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        var doc = IdentityDocumentMapper.ToDocument(account);
        var session = MongoTransactionContext.CurrentSession;

        try
        {
            if (session is not null)
            {
                await _context.TaiKhoan.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
            }
            else
            {
                await _context.TaiKhoan.InsertOneAsync(doc, cancellationToken: cancellationToken);
            }
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == DuplicateKeyErrorCode)
        {
            var msg = ex.WriteError.Message ?? string.Empty;
            if (msg.Contains("uq_tai_khoan_ten_dang_nhap", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("ten_dang_nhap", StringComparison.OrdinalIgnoreCase))
            {
                throw new ConflictAppException("USERNAME_ALREADY_EXISTS", "Tên đăng nhập đã tồn tại.");
            }

            throw new ConflictAppException("EMAIL_ALREADY_EXISTS", "Email đã được đăng ký.");
        }
    }

    public async Task UpdateLoginStateAsync(Account account, CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(account.Id, nameof(account.Id));
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<TaiKhoanDocument>.Update
            .Set(x => x.SoLanDangNhapThatBai, account.FailedLoginCount)
            .Set(x => x.KhoaDen, account.LockedUntilUtc)
            .Set(x => x.LanDangNhapCuoi, account.LastLoginAtUtc)
            .Set(x => x.NgayCapNhat, account.UpdatedAtUtc);

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.TaiKhoan.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoan.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        }
    }

    private async Task<TaiKhoanDocument?> FindFirstOrDefaultAsync(
        FilterDefinition<TaiKhoanDocument> filter,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        return session is not null
            ? await _context.TaiKhoan.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await _context.TaiKhoan.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<bool> ExistsAsync(
        FilterDefinition<TaiKhoanDocument> filter,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        var count = session is not null
            ? await _context.TaiKhoan.CountDocumentsAsync(session, filter, new CountOptions { Limit = 1 }, cancellationToken)
            : await _context.TaiKhoan.CountDocumentsAsync(filter, new CountOptions { Limit = 1 }, cancellationToken);

        return count > 0;
    }
}

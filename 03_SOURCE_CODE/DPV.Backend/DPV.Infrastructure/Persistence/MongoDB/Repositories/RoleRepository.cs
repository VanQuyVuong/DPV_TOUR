using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class RoleRepository : IRoleRepository
{
    private readonly MongoDbContext _context;

    public RoleRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string GenerateAssignmentId() => ObjectId.GenerateNewId().ToString();

    public async Task<Role?> GetByCodeAsync(string roleCode, CancellationToken cancellationToken = default)
    {
        var filter = Builders<VaiTroDocument>.Filter.Eq(x => x.MaVaiTro, roleCode);
        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await _context.VaiTro.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await _context.VaiTro.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : IdentityDocumentMapper.ToDomain(doc);
    }

    public async Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken cancellationToken = default)
    {
        var doc = IdentityDocumentMapper.ToDocument(assignment);
        var session = MongoTransactionContext.CurrentSession;

        if (session is not null)
        {
            await _context.TaiKhoanVaiTro.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoanVaiTro.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }
    }

    public async Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId))
        {
            return Array.Empty<string>();
        }

        var assignmentFilter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountObjectId),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

        var session = MongoTransactionContext.CurrentSession;
        var assignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(assignmentFilter).ToListAsync(cancellationToken);

        if (assignments.Count == 0)
        {
            return Array.Empty<string>();
        }

        var roleIds = assignments.Select(a => a.VaiTroId).Distinct().ToList();
        var roleFilter = Builders<VaiTroDocument>.Filter.In(x => x.Id, roleIds);
        var roles = session is not null
            ? await _context.VaiTro.Find(session, roleFilter).ToListAsync(cancellationToken)
            : await _context.VaiTro.Find(roleFilter).ToListAsync(cancellationToken);

        return roles
            .Select(r => r.MaVaiTro)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(c => c, StringComparer.Ordinal)
            .ToList();
    }
}

using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class SystemAuditLogRepository : ISystemAuditLogRepository
{
    private readonly MongoDbContext _context;

    public SystemAuditLogRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string GenerateId() => ObjectId.GenerateNewId().ToString();

    public async Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(auditLog);

        var doc = new NhatKyHeThongDocument
        {
            Id = IdentityDocumentMapper.ParseObjectId(auditLog.Id, nameof(auditLog.Id)),
            TaiKhoanId = TryParseNullableObjectId(auditLog.ActorAccountId),
            HanhDong = auditLog.Action,
            TenBang = auditLog.TableName,
            IdBanGhi = TryParseNullableObjectId(auditLog.RecordId),
            DuLieuCu = ToBsonDocumentOrNull(auditLog.OldData),
            DuLieuMoi = ToBsonDocumentOrNull(auditLog.NewData),
            DiaChiIp = auditLog.IpAddress,
            NgayTao = auditLog.CreatedAtUtc,
            ResourceType = auditLog.ResourceType,
            ResourceId = TryParseNullableObjectId(auditLog.ResourceId),
            KetQua = auditLog.Result,
            CorrelationId = auditLog.CorrelationId
        };

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.NhatKyHeThong.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.NhatKyHeThong.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }
    }

    private static ObjectId? TryParseNullableObjectId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        return ObjectId.TryParse(id, out var parsed) ? parsed : null;
    }

    private static BsonDocument? ToBsonDocumentOrNull(IReadOnlyDictionary<string, string?>? values)
    {
        if (values is null || values.Count == 0)
        {
            return null;
        }

        var bson = new BsonDocument();
        foreach (var kvp in values)
        {
            bson[kvp.Key] = kvp.Value is null ? BsonNull.Value : new BsonString(kvp.Value);
        }

        return bson;
    }
}

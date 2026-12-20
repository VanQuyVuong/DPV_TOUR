using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminAuditLogQueryRepository : IAdminAuditLogQueryRepository
{
    private readonly MongoDbContext _context;

    public AdminAuditLogQueryRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PagedResult<AdminAuditLogSummaryDto>> GetPagedAuditLogsAsync(
        AdminAuditLogQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var session = MongoTransactionContext.CurrentSession;
        var filters = new List<FilterDefinition<NhatKyHeThongDocument>>();

        if (!string.IsNullOrWhiteSpace(criteria.Action))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.HanhDong, criteria.Action));
        }

        if (!string.IsNullOrWhiteSpace(criteria.ResourceType))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceType, criteria.ResourceType));
        }

        if (!string.IsNullOrWhiteSpace(criteria.TableName))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.TenBang, criteria.TableName));
        }

        if (!string.IsNullOrWhiteSpace(criteria.ActorAccountId) &&
            ObjectId.TryParse(criteria.ActorAccountId, out var actorOid))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.TaiKhoanId, actorOid));
        }

        if (!string.IsNullOrWhiteSpace(criteria.ResourceId) &&
            ObjectId.TryParse(criteria.ResourceId, out var resourceOid))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Or(
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceId, resourceOid),
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.IdBanGhi, resourceOid)));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Result))
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.KetQua, criteria.Result));
        }

        if (criteria.FromUtc.HasValue)
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Gte(x => x.NgayTao, criteria.FromUtc.Value));
        }

        if (criteria.ToUtc.HasValue)
        {
            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Lte(x => x.NgayTao, criteria.ToUtc.Value));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            var searchOr = new List<FilterDefinition<NhatKyHeThongDocument>>
            {
                Builders<NhatKyHeThongDocument>.Filter.Regex(x => x.HanhDong, regex),
                Builders<NhatKyHeThongDocument>.Filter.Regex(x => x.TenBang, regex),
                Builders<NhatKyHeThongDocument>.Filter.Regex(x => x.ResourceType, regex),
                Builders<NhatKyHeThongDocument>.Filter.Regex(x => x.CorrelationId, regex),
                Builders<NhatKyHeThongDocument>.Filter.Regex(x => x.DiaChiIp, regex)
            };

            // Also match actor accounts by username or email so admins can search by actor name.
            var matchingActorFilter = Builders<TaiKhoanDocument>.Filter.Or(
                Builders<TaiKhoanDocument>.Filter.Regex(x => x.TenDangNhap, regex),
                Builders<TaiKhoanDocument>.Filter.Regex(x => x.Email, regex));

            var actorFind = session is not null
                ? _context.TaiKhoan.Find(session, matchingActorFilter)
                : _context.TaiKhoan.Find(matchingActorFilter);

            var matchingActorIds = await actorFind
                .Project(x => x.Id)
                .Limit(200)
                .ToListAsync(cancellationToken);

            if (matchingActorIds.Count > 0)
            {
                var nullableActorIds = matchingActorIds.Select(id => (ObjectId?)id).ToList();
                searchOr.Add(Builders<NhatKyHeThongDocument>.Filter.In(x => x.TaiKhoanId, nullableActorIds));
            }

            filters.Add(Builders<NhatKyHeThongDocument>.Filter.Or(searchOr));
        }

        var combinedFilter = filters.Count == 0
            ? Builders<NhatKyHeThongDocument>.Filter.Empty
            : Builders<NhatKyHeThongDocument>.Filter.And(filters);

        var totalCount = session is not null
            ? await _context.NhatKyHeThong.CountDocumentsAsync(session, combinedFilter, cancellationToken: cancellationToken)
            : await _context.NhatKyHeThong.CountDocumentsAsync(combinedFilter, cancellationToken: cancellationToken);

        if (totalCount == 0)
        {
            return new PagedResult<AdminAuditLogSummaryDto>(
                Items: Array.Empty<AdminAuditLogSummaryDto>(),
                TotalCount: 0,
                Page: criteria.Page,
                PageSize: criteria.PageSize);
        }

        var skip = (criteria.Page - 1) * criteria.PageSize;
        var sort = Builders<NhatKyHeThongDocument>.Sort
            .Descending(x => x.NgayTao)
            .Descending(x => x.Id);

        var find = session is not null
            ? _context.NhatKyHeThong.Find(session, combinedFilter)
            : _context.NhatKyHeThong.Find(combinedFilter);

        var docs = await find
            .Sort(sort)
            .Skip(skip)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var actorIds = docs
            .Where(d => d.TaiKhoanId.HasValue)
            .Select(d => d.TaiKhoanId!.Value)
            .Distinct()
            .ToList();

        var actorMap = await LoadActorSummaryMapAsync(actorIds, session, cancellationToken);

        var items = docs
            .Select(doc =>
            {
                (string Username, string Email)? actor = doc.TaiKhoanId.HasValue && actorMap.TryGetValue(doc.TaiKhoanId.Value, out var info)
                    ? info
                    : null;

                return new AdminAuditLogSummaryDto(
                    AuditLogId: doc.Id.ToString(),
                    ActorAccountId: doc.TaiKhoanId?.ToString(),
                    ActorUsername: actor?.Username,
                    ActorEmail: actor?.Email,
                    Action: doc.HanhDong,
                    TableName: doc.TenBang,
                    RecordId: doc.IdBanGhi?.ToString(),
                    ResourceType: doc.ResourceType,
                    ResourceId: doc.ResourceId?.ToString(),
                    Result: doc.KetQua,
                    IpAddress: doc.DiaChiIp,
                    CorrelationId: doc.CorrelationId,
                    CreatedAtUtc: doc.NgayTao,
                    HasChanges: (doc.DuLieuCu is not null && doc.DuLieuCu.ElementCount > 0) ||
                                (doc.DuLieuMoi is not null && doc.DuLieuMoi.ElementCount > 0));
            })
            .ToList();

        return new PagedResult<AdminAuditLogSummaryDto>(
            Items: items,
            TotalCount: totalCount,
            Page: criteria.Page,
            PageSize: criteria.PageSize);
    }

    public async Task<AdminAuditLogDetailDto?> GetAuditLogDetailByIdAsync(
        string auditLogId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(auditLogId, out var objectId))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var filter = Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.Id, objectId);
        var doc = session is not null
            ? await _context.NhatKyHeThong.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await _context.NhatKyHeThong.Find(filter).FirstOrDefaultAsync(cancellationToken);

        if (doc is null)
        {
            return null;
        }

        (string Username, string Email)? actor = null;
        if (doc.TaiKhoanId.HasValue)
        {
            var actorMap = await LoadActorSummaryMapAsync([doc.TaiKhoanId.Value], session, cancellationToken);
            if (actorMap.TryGetValue(doc.TaiKhoanId.Value, out var info))
            {
                actor = info;
            }
        }

        return new AdminAuditLogDetailDto(
            AuditLogId: doc.Id.ToString(),
            ActorAccountId: doc.TaiKhoanId?.ToString(),
            ActorUsername: actor?.Username,
            ActorEmail: actor?.Email,
            Action: doc.HanhDong,
            TableName: doc.TenBang,
            RecordId: doc.IdBanGhi?.ToString(),
            ResourceType: doc.ResourceType,
            ResourceId: doc.ResourceId?.ToString(),
            Result: doc.KetQua,
            IpAddress: doc.DiaChiIp,
            CorrelationId: doc.CorrelationId,
            CreatedAtUtc: doc.NgayTao,
            OldData: ConvertAndSanitizeBson(doc.DuLieuCu),
            NewData: ConvertAndSanitizeBson(doc.DuLieuMoi));
    }

    private async Task<Dictionary<ObjectId, (string Username, string Email)>> LoadActorSummaryMapAsync(
        IReadOnlyList<ObjectId> accountIds,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        if (accountIds.Count == 0)
        {
            return new Dictionary<ObjectId, (string, string)>();
        }

        var filter = Builders<TaiKhoanDocument>.Filter.In(x => x.Id, accountIds);
        var find = session is not null
            ? _context.TaiKhoan.Find(session, filter)
            : _context.TaiKhoan.Find(filter);

        var rows = await find
            .Project(x => new { x.Id, x.TenDangNhap, x.Email })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.Id, r => (r.TenDangNhap, r.Email));
    }

    private static IReadOnlyDictionary<string, string?>? ConvertAndSanitizeBson(BsonDocument? bson)
    {
        if (bson is null || bson.ElementCount == 0)
        {
            return null;
        }

        var dict = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var element in bson.Elements)
        {
            if (AdminAuditLogValidators.IsSensitiveKey(element.Name))
            {
                continue;
            }

            dict[element.Name] = FormatBsonValue(element.Value);
        }

        return dict.Count == 0 ? null : dict;
    }

    private static string? FormatBsonValue(BsonValue value)
    {
        if (value is null || value.IsBsonNull)
        {
            return null;
        }

        if (value.IsString)
        {
            return value.AsString;
        }

        if (value.IsValidDateTime)
        {
            return value.ToUniversalTime().ToString("O");
        }

        return value.ToString();
    }
}

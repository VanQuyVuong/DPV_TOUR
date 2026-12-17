using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>
/// Read-only MongoDB aggregation & catalog reader for ADM-05.
/// Uses BsonDocument projections for shared collections (BAN, LOAI_TOUR, TOUR, DOT_KHOI_HANH,
/// BOOKING, QUOC_GIA, TINH_THANH, DIA_DIEM, NGON_NGU) to avoid creating duplicate Document classes
/// with TRUONG_BAN and HDV branches. Never reads revenue/payment collections.
/// </summary>
public sealed class AdminDashboardRepository : IAdminDashboardRepository
{
    private const string ActiveReferenceStatus = "HOAT_DONG";

    private readonly MongoDbContext _context;

    public AdminDashboardRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync(
        DateTime utcNow,
        int recentAuditLimit,
        CancellationToken cancellationToken = default)
    {
        var session = MongoTransactionContext.CurrentSession;

        // 1. Accounts summary & role breakdown
        var totalAccounts = await CountTypedAsync(_context.TaiKhoan, Builders<TaiKhoanDocument>.Filter.Empty, session, cancellationToken);
        var activeAccounts = await CountTypedAsync(_context.TaiKhoan, Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.ActiveStatus), session, cancellationToken);
        var lockedAccounts = await CountTypedAsync(_context.TaiKhoan, Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.LockedStatus), session, cancellationToken);
        var tempLockedAccounts = await CountTypedAsync(_context.TaiKhoan, Builders<TaiKhoanDocument>.Filter.Gt(x => x.KhoaDen, utcNow), session, cancellationToken);

        var roles = session is not null
            ? await _context.VaiTro.Find(session, Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken)
            : await _context.VaiTro.Find(Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken);

        var activeAssignmentFilter = Builders<TaiKhoanVaiTroDocument>.Filter.Or(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
            Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow));

        var effectiveAssignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, activeAssignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(activeAssignmentFilter).ToListAsync(cancellationToken);

        var assignedAccountIds = effectiveAssignments.Select(a => a.TaiKhoanId).Distinct().ToList();
        var activeAccountIdSet = new HashSet<ObjectId>();
        if (assignedAccountIds.Count > 0)
        {
            var activeIdFilter = Builders<TaiKhoanDocument>.Filter.And(
                Builders<TaiKhoanDocument>.Filter.In(x => x.Id, assignedAccountIds),
                Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.ActiveStatus));

            var activeIds = session is not null
                ? await _context.TaiKhoan.Find(session, activeIdFilter).Project(x => x.Id).ToListAsync(cancellationToken)
                : await _context.TaiKhoan.Find(activeIdFilter).Project(x => x.Id).ToListAsync(cancellationToken);

            activeAccountIdSet = activeIds.ToHashSet();
        }

        var totalByRoleId = effectiveAssignments
            .GroupBy(a => a.VaiTroId)
            .ToDictionary(g => g.Key, g => (long)g.Select(a => a.TaiKhoanId).Distinct().Count());

        var activeByRoleId = effectiveAssignments
            .Where(a => activeAccountIdSet.Contains(a.TaiKhoanId))
            .GroupBy(a => a.VaiTroId)
            .ToDictionary(g => g.Key, g => (long)g.Select(a => a.TaiKhoanId).Distinct().Count());

        var roleBreakdown = roles
            .OrderBy(r => GetOfficialRoleSortOrder(r.MaVaiTro))
            .ThenBy(r => r.MaVaiTro, StringComparer.Ordinal)
            .Select(r => new AdminDashboardRoleBreakdownDto(
                RoleCode: r.MaVaiTro,
                RoleName: r.TenVaiTro,
                ActiveAccountCount: activeByRoleId.TryGetValue(r.Id, out var aCnt) ? aCnt : 0,
                TotalAssignedCount: totalByRoleId.TryGetValue(r.Id, out var tCnt) ? tCnt : 0))
            .ToList();

        // 2. Organization & Catalog counts (BsonDocument read-only)
        var departmentsTotal = await CountRawAsync(MongoCollectionNames.Ban, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);
        var departmentsActive = await CountRawAsync(MongoCollectionNames.Ban, Builders<BsonDocument>.Filter.Eq("trang_thai", ActiveReferenceStatus), session, cancellationToken);
        var tourTypesTotal = await CountRawAsync(MongoCollectionNames.LoaiTour, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);
        var tourTypesActive = await CountRawAsync(MongoCollectionNames.LoaiTour, Builders<BsonDocument>.Filter.Eq("trang_thai", ActiveReferenceStatus), session, cancellationToken);
        var countriesTotal = await CountRawAsync(MongoCollectionNames.QuocGia, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);
        var provincesTotal = await CountRawAsync(MongoCollectionNames.TinhThanh, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);
        var placesTotal = await CountRawAsync(MongoCollectionNames.DiaDiem, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);
        var languagesTotal = await CountRawAsync(MongoCollectionNames.NgonNgu, FilterDefinition<BsonDocument>.Empty, session, cancellationToken);

        // 3. Operations counts by status (BsonDocument read-only; strictly NO revenue/payment fields)
        var (toursTotal, toursByStatus) = await AggregateStatusCountsAsync(MongoCollectionNames.Tour, session, cancellationToken);
        var (departuresTotal, departuresByStatus) = await AggregateStatusCountsAsync(MongoCollectionNames.DotKhoiHanh, session, cancellationToken);
        var (bookingsTotal, bookingsByStatus) = await AggregateStatusCountsAsync(MongoCollectionNames.Booking, session, cancellationToken);

        // 4. Recent system audit logs
        var totalAuditLogs = await CountTypedAsync(_context.NhatKyHeThong, Builders<NhatKyHeThongDocument>.Filter.Empty, session, cancellationToken);
        var auditSort = Builders<NhatKyHeThongDocument>.Sort
            .Descending(x => x.NgayTao)
            .Descending(x => x.Id);

        var auditFind = session is not null
            ? _context.NhatKyHeThong.Find(session, Builders<NhatKyHeThongDocument>.Filter.Empty)
            : _context.NhatKyHeThong.Find(Builders<NhatKyHeThongDocument>.Filter.Empty);

        var recentDocs = await auditFind
            .Sort(auditSort)
            .Limit(recentAuditLimit)
            .ToListAsync(cancellationToken);

        var actorIds = recentDocs
            .Where(d => d.TaiKhoanId.HasValue)
            .Select(d => d.TaiKhoanId!.Value)
            .Distinct()
            .ToList();

        var actorMap = new Dictionary<ObjectId, (string Username, string Email)>();
        if (actorIds.Count > 0)
        {
            var actorFilter = Builders<TaiKhoanDocument>.Filter.In(x => x.Id, actorIds);
            var actorFind = session is not null
                ? _context.TaiKhoan.Find(session, actorFilter)
                : _context.TaiKhoan.Find(actorFilter);

            var actorRows = await actorFind
                .Project(x => new { x.Id, x.TenDangNhap, x.Email })
                .ToListAsync(cancellationToken);

            actorMap = actorRows.ToDictionary(r => r.Id, r => (r.TenDangNhap, r.Email));
        }

        var recentAuditLogs = recentDocs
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

        return new AdminDashboardSummaryDto(
            GeneratedAtUtc: utcNow,
            Accounts: new AdminDashboardAccountMetricsDto(
                Total: totalAccounts,
                Active: activeAccounts,
                Locked: lockedAccounts,
                TemporarilyLocked: tempLockedAccounts,
                ByRole: roleBreakdown),
            OrganizationAndCatalogs: new AdminDashboardCatalogMetricsDto(
                DepartmentsTotal: departmentsTotal,
                DepartmentsActive: departmentsActive,
                TourTypesTotal: tourTypesTotal,
                TourTypesActive: tourTypesActive,
                CountriesTotal: countriesTotal,
                ProvincesTotal: provincesTotal,
                PlacesTotal: placesTotal,
                LanguagesTotal: languagesTotal),
            Operations: new AdminDashboardOperationMetricsDto(
                ToursTotal: toursTotal,
                ToursByStatus: toursByStatus,
                DeparturesTotal: departuresTotal,
                DeparturesByStatus: departuresByStatus,
                BookingsTotal: bookingsTotal,
                BookingsByStatus: bookingsByStatus),
            TotalAuditLogs: totalAuditLogs,
            RecentAuditLogs: recentAuditLogs);
    }

    public async Task<PagedResult<AdminCatalogItemDto>> GetCatalogAsync(
        AdminCatalogQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var session = MongoTransactionContext.CurrentSession;
        var descriptor = GetCatalogDescriptor(criteria.CatalogType);
        var collection = _context.Database.GetCollection<BsonDocument>(descriptor.CollectionName);

        var filters = new List<FilterDefinition<BsonDocument>>();

        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            filters.Add(Builders<BsonDocument>.Filter.Eq("trang_thai", criteria.Status));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            var searchOr = new List<FilterDefinition<BsonDocument>>
            {
                Builders<BsonDocument>.Filter.Regex(descriptor.NameField, regex)
            };

            if (!string.IsNullOrWhiteSpace(descriptor.CodeField))
            {
                searchOr.Add(Builders<BsonDocument>.Filter.Regex(descriptor.CodeField, regex));
            }

            if (!string.IsNullOrWhiteSpace(descriptor.DescriptionField))
            {
                searchOr.Add(Builders<BsonDocument>.Filter.Regex(descriptor.DescriptionField, regex));
            }

            if (!string.IsNullOrWhiteSpace(descriptor.AddressField))
            {
                searchOr.Add(Builders<BsonDocument>.Filter.Regex(descriptor.AddressField, regex));
            }

            filters.Add(Builders<BsonDocument>.Filter.Or(searchOr));
        }

        var combinedFilter = filters.Count == 0
            ? Builders<BsonDocument>.Filter.Empty
            : Builders<BsonDocument>.Filter.And(filters);

        var totalCount = session is not null
            ? await collection.CountDocumentsAsync(session, combinedFilter, cancellationToken: cancellationToken)
            : await collection.CountDocumentsAsync(combinedFilter, cancellationToken: cancellationToken);

        if (totalCount == 0)
        {
            return new PagedResult<AdminCatalogItemDto>(
                Items: Array.Empty<AdminCatalogItemDto>(),
                TotalCount: 0,
                Page: criteria.Page,
                PageSize: criteria.PageSize);
        }

        var skip = (criteria.Page - 1) * criteria.PageSize;
        var sort = Builders<BsonDocument>.Sort
            .Ascending(descriptor.NameField)
            .Ascending("_id");

        var find = session is not null
            ? collection.Find(session, combinedFilter)
            : collection.Find(combinedFilter);

        var docs = await find
            .Sort(sort)
            .Skip(skip)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        // Optional parent name lookup for TINH_THANH -> QUOC_GIA and DIA_DIEM -> TINH_THANH
        var parentNameMap = new Dictionary<ObjectId, string>();
        if (!string.IsNullOrWhiteSpace(descriptor.ParentIdField) &&
            !string.IsNullOrWhiteSpace(descriptor.ParentCollectionName) &&
            !string.IsNullOrWhiteSpace(descriptor.ParentNameField))
        {
            var parentIds = docs
                .Select(d => GetNullableObjectId(d, descriptor.ParentIdField))
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            if (parentIds.Count > 0)
            {
                var parentCol = _context.Database.GetCollection<BsonDocument>(descriptor.ParentCollectionName);
                var parentFilter = Builders<BsonDocument>.Filter.In("_id", parentIds);
                var parentProjection = Builders<BsonDocument>.Projection
                    .Include("_id")
                    .Include(descriptor.ParentNameField);

                var parentFind = session is not null
                    ? parentCol.Find(session, parentFilter)
                    : parentCol.Find(parentFilter);

                var parentDocs = await parentFind
                    .Project(parentProjection)
                    .ToListAsync(cancellationToken);

                foreach (var p in parentDocs)
                {
                    if (p.TryGetValue("_id", out var pid) && pid.IsObjectId)
                    {
                        var pname = GetNullableString(p, descriptor.ParentNameField);
                        if (!string.IsNullOrWhiteSpace(pname))
                        {
                            parentNameMap[pid.AsObjectId] = pname;
                        }
                    }
                }
            }
        }

        var items = docs
            .Select(doc =>
            {
                var parentOid = !string.IsNullOrWhiteSpace(descriptor.ParentIdField)
                    ? GetNullableObjectId(doc, descriptor.ParentIdField)
                    : null;

                var parentName = parentOid.HasValue && parentNameMap.TryGetValue(parentOid.Value, out var pn)
                    ? pn
                    : null;

                return new AdminCatalogItemDto(
                    Id: doc.TryGetValue("_id", out var idVal) ? idVal.ToString() ?? string.Empty : string.Empty,
                    Code: !string.IsNullOrWhiteSpace(descriptor.CodeField) ? GetNullableString(doc, descriptor.CodeField) : null,
                    Name: GetNullableString(doc, descriptor.NameField) ?? string.Empty,
                    Status: GetNullableString(doc, "trang_thai") ?? string.Empty,
                    Description: !string.IsNullOrWhiteSpace(descriptor.DescriptionField) ? GetNullableString(doc, descriptor.DescriptionField) : null,
                    Category: !string.IsNullOrWhiteSpace(descriptor.CategoryField) ? GetNullableString(doc, descriptor.CategoryField) : null,
                    ParentId: parentOid?.ToString(),
                    ParentName: parentName,
                    Address: !string.IsNullOrWhiteSpace(descriptor.AddressField) ? GetNullableString(doc, descriptor.AddressField) : null,
                    CreatedAtUtc: GetNullableDateTime(doc, "ngay_tao"),
                    UpdatedAtUtc: GetNullableDateTime(doc, "ngay_cap_nhat"));
            })
            .ToList();

        return new PagedResult<AdminCatalogItemDto>(
            Items: items,
            TotalCount: totalCount,
            Page: criteria.Page,
            PageSize: criteria.PageSize);
    }

    private async Task<long> CountTypedAsync<TDoc>(
        IMongoCollection<TDoc> collection,
        FilterDefinition<TDoc> filter,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        return session is not null
            ? await collection.CountDocumentsAsync(session, filter, cancellationToken: cancellationToken)
            : await collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }

    private async Task<long> CountRawAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        var collection = _context.Database.GetCollection<BsonDocument>(collectionName);
        return session is not null
            ? await collection.CountDocumentsAsync(session, filter, cancellationToken: cancellationToken)
            : await collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }

    private async Task<(long Total, IReadOnlyDictionary<string, long> ByStatus)> AggregateStatusCountsAsync(
        string collectionName,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        var collection = _context.Database.GetCollection<BsonDocument>(collectionName);
        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$trang_thai" },
                { "count", new BsonDocument("$sum", 1) }
            })
        };

        var cursor = session is not null
            ? await collection.AggregateAsync<BsonDocument>(session, pipeline, cancellationToken: cancellationToken)
            : await collection.AggregateAsync<BsonDocument>(pipeline, cancellationToken: cancellationToken);

        var rows = await cursor.ToListAsync(cancellationToken);
        var map = new Dictionary<string, long>(StringComparer.Ordinal);
        long total = 0;

        foreach (var row in rows)
        {
            var status = row.TryGetValue("_id", out var statusVal) && statusVal.IsString && !string.IsNullOrWhiteSpace(statusVal.AsString)
                ? statusVal.AsString
                : "UNKNOWN";
            var count = row.TryGetValue("count", out var countVal) ? countVal.ToInt64() : 0;
            map[status] = count;
            total += count;
        }

        return (total, map);
    }

    private static CatalogDescriptor GetCatalogDescriptor(string catalogType) => catalogType switch
    {
        AdminCatalogValidators.CatalogTourTypes => new(
            CollectionName: MongoCollectionNames.LoaiTour,
            CodeField: "ma_loai_tour",
            NameField: "ten_loai_tour",
            DescriptionField: "mo_ta"),
        AdminCatalogValidators.CatalogDepartments => new(
            CollectionName: MongoCollectionNames.Ban,
            CodeField: "ma_ban",
            NameField: "ten_ban",
            DescriptionField: "mo_ta",
            CategoryField: "linh_vuc_phu_trach"),
        AdminCatalogValidators.CatalogCountries => new(
            CollectionName: MongoCollectionNames.QuocGia,
            CodeField: "ma_quoc_gia",
            NameField: "ten_quoc_gia"),
        AdminCatalogValidators.CatalogProvinces => new(
            CollectionName: MongoCollectionNames.TinhThanh,
            CodeField: "ma_tinh_thanh",
            NameField: "ten_tinh_thanh",
            ParentIdField: "quoc_gia_id",
            ParentCollectionName: MongoCollectionNames.QuocGia,
            ParentNameField: "ten_quoc_gia"),
        AdminCatalogValidators.CatalogPlaces => new(
            CollectionName: MongoCollectionNames.DiaDiem,
            CodeField: "ma_dia_diem",
            NameField: "ten_dia_diem",
            DescriptionField: "mo_ta",
            CategoryField: "loai_dia_diem",
            AddressField: "dia_chi",
            ParentIdField: "tinh_thanh_id",
            ParentCollectionName: MongoCollectionNames.TinhThanh,
            ParentNameField: "ten_tinh_thanh"),
        AdminCatalogValidators.CatalogLanguages => new(
            CollectionName: MongoCollectionNames.NgonNgu,
            CodeField: "ma_ngon_ngu",
            NameField: "ten_ngon_ngu"),
        _ => throw new ArgumentOutOfRangeException(nameof(catalogType), catalogType, "Loại danh mục không được hỗ trợ.")
    };

    private static string? GetNullableString(BsonDocument doc, string field) =>
        doc.TryGetValue(field, out var val) && val.IsString ? val.AsString : null;

    private static ObjectId? GetNullableObjectId(BsonDocument doc, string field) =>
        doc.TryGetValue(field, out var val) && val.IsObjectId ? val.AsObjectId : null;

    private static DateTime? GetNullableDateTime(BsonDocument doc, string field) =>
        doc.TryGetValue(field, out var val) && val.IsValidDateTime ? val.ToUniversalTime() : null;

    private static int GetOfficialRoleSortOrder(string roleCode)
    {
        for (var i = 0; i < Role.OfficialRoleCodes.Count; i++)
        {
            if (string.Equals(Role.OfficialRoleCodes[i], roleCode, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return Role.OfficialRoleCodes.Count;
    }

    private sealed record CatalogDescriptor(
        string CollectionName,
        string? CodeField,
        string NameField,
        string? DescriptionField = null,
        string? CategoryField = null,
        string? AddressField = null,
        string? ParentIdField = null,
        string? ParentCollectionName = null,
        string? ParentNameField = null);
}

using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class ManagerTourRepository : IManagerTourRepository
{
    private readonly MongoDbContext _context;

    public ManagerTourRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<ManagerTourDocument> Tours =>
        _context.Database.GetCollection<ManagerTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<ManagerBanDocument> Bans =>
        _context.Database.GetCollection<ManagerBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<ManagerLoaiTourDocument> TourTypes =>
        _context.Database.GetCollection<ManagerLoaiTourDocument>(MongoCollectionNames.LoaiTour);

    private IMongoCollection<ManagerTourDiaDiemDocument> TourPlaces =>
        _context.Database.GetCollection<ManagerTourDiaDiemDocument>(MongoCollectionNames.TourDiaDiem);

    private IMongoCollection<ManagerDiaDiemDocument> Places =>
        _context.Database.GetCollection<ManagerDiaDiemDocument>(MongoCollectionNames.DiaDiem);

    private IMongoCollection<ManagerTinhThanhDocument> Provinces =>
        _context.Database.GetCollection<ManagerTinhThanhDocument>(MongoCollectionNames.TinhThanh);

    private IMongoCollection<ManagerDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<ManagerDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    public async Task<PagedResult<ManagerTourSummaryDto>> GetPagedAsync(
        ManagerTourQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var filters = new List<FilterDefinition<ManagerTourDocument>>();

        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            filters.Add(Builders<ManagerTourDocument>.Filter.Eq(x => x.TrangThai, criteria.Status));
        }

        if (!string.IsNullOrWhiteSpace(criteria.DepartmentId))
        {
            if (!ObjectId.TryParse(criteria.DepartmentId, out var banOid))
            {
                return EmptyPage(criteria.Page, criteria.PageSize);
            }
            filters.Add(Builders<ManagerTourDocument>.Filter.Eq(x => x.BanId, banOid));
        }

        if (!string.IsNullOrWhiteSpace(criteria.TourTypeId))
        {
            if (!ObjectId.TryParse(criteria.TourTypeId, out var typeOid))
            {
                return EmptyPage(criteria.Page, criteria.PageSize);
            }
            filters.Add(Builders<ManagerTourDocument>.Filter.Eq(x => x.LoaiTourId, typeOid));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            filters.Add(Builders<ManagerTourDocument>.Filter.Or(
                Builders<ManagerTourDocument>.Filter.Regex(x => x.MaTour, regex),
                Builders<ManagerTourDocument>.Filter.Regex(x => x.TenTour, regex),
                Builders<ManagerTourDocument>.Filter.Regex(x => x.MoTaNgan, regex),
                Builders<ManagerTourDocument>.Filter.Regex(x => x.MoTa, regex)));
        }

        var combined = filters.Count > 0
            ? Builders<ManagerTourDocument>.Filter.And(filters)
            : FilterDefinition<ManagerTourDocument>.Empty;

        var totalCount = await Tours.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            return EmptyPage(criteria.Page, criteria.PageSize);
        }

        var docs = await Tours.Find(combined)
            .SortByDescending(x => x.NgayTao)
            .ThenByDescending(x => x.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var items = await HydrateSummariesAsync(docs, cancellationToken);
        return new PagedResult<ManagerTourSummaryDto>(items, totalCount, criteria.Page, criteria.PageSize);
    }

    public async Task<ManagerTourDetailDto?> GetDetailAsync(
        string tourId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return null;
        }

        var tour = await Tours.Find(x => x.Id == tourOid).FirstOrDefaultAsync(cancellationToken);
        if (tour is null)
        {
            return null;
        }

        var ban = await Bans.Find(x => x.Id == tour.BanId).FirstOrDefaultAsync(cancellationToken);
        var tourType = await TourTypes.Find(x => x.Id == tour.LoaiTourId).FirstOrDefaultAsync(cancellationToken);

        var staffIds = new List<ObjectId> { tour.NguoiTaoId };
        if (tour.NguoiDuyetId.HasValue)
        {
            staffIds.Add(tour.NguoiDuyetId.Value);
        }

        var staffDocs = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, staffIds))
            .ToListAsync(cancellationToken);
        var staffMap = staffDocs.ToDictionary(s => s.Id, s => s.HoTen);

        var places = await LoadPlacesAsync(tour.Id, cancellationToken);

        var depDocs = await Departures
            .Find(Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.TourId, tour.Id))
            .SortBy(x => x.NgayKhoiHanh)
            .ToListAsync(cancellationToken);

        var departures = depDocs.Select(d => new ManagerTourDepartureBriefDto(
            DepartureId: d.Id.ToString(),
            Code: d.MaDot,
            StartDateUtc: d.NgayKhoiHanh,
            EndDateUtc: d.NgayKetThuc,
            MaxCapacity: d.SoChoToiDa,
            BookedSeats: d.SoChoDaDat,
            AdultPrice: d.GiaNguoiLon,
            Status: d.TrangThai)).ToList();

        var history = await LoadHistoryAsync(tour.Id, cancellationToken);

        return new ManagerTourDetailDto(
            TourId: tour.Id.ToString(),
            Code: tour.MaTour,
            Name: tour.TenTour,
            ShortDescription: tour.MoTaNgan,
            Description: tour.MoTa,
            Days: tour.SoNgay,
            Nights: tour.SoDem,
            AdultPrice: tour.GiaNguoiLon,
            ChildPrice: tour.GiaTreEm,
            InfantPrice: tour.GiaEmBe,
            MinGuests: tour.SoNguoiToiThieu,
            MaxGuests: tour.SoNguoiToiDa,
            DepartmentId: tour.BanId.ToString(),
            DepartmentName: ban?.TenBan ?? string.Empty,
            TourTypeId: tour.LoaiTourId.ToString(),
            TourTypeName: tourType?.TenLoaiTour ?? string.Empty,
            Status: tour.TrangThai,
            CreatedByStaffId: tour.NguoiTaoId.ToString(),
            CreatedByName: staffMap.GetValueOrDefault(tour.NguoiTaoId) ?? string.Empty,
            CreatedAtUtc: tour.NgayTao,
            ReviewerName: tour.NguoiDuyetId.HasValue ? staffMap.GetValueOrDefault(tour.NguoiDuyetId.Value) : null,
            ReviewedAtUtc: tour.NgayDuyet,
            RejectionReason: tour.LyDoTuChoi,
            Places: places,
            Departures: departures,
            History: history,
            AllowedActions: ManagerRules.GetAllowedTourActions(tour.TrangThai),
            CoverImageUrl: tour.AnhBia,
            Images: (tour.HinhAnh ?? [])
                .OrderBy(i => i.ThuTu)
                .Select(i => new ManagerTourImageDto(
                    i.Url, i.TieuDe, i.MoTa, string.IsNullOrWhiteSpace(i.ViTri) ? "GALLERY" : i.ViTri, i.ThuTu))
                .ToList());
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        await Tours.CountDocumentsAsync(
            Builders<ManagerTourDocument>.Filter.Eq(x => x.MaTour, code),
            cancellationToken: cancellationToken) > 0;

    public async Task<bool> TourTypeExistsAsync(string tourTypeId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourTypeId, out var typeOid))
        {
            return false;
        }
        return await TourTypes.CountDocumentsAsync(
            Builders<ManagerLoaiTourDocument>.Filter.Eq(x => x.Id, typeOid),
            cancellationToken: cancellationToken) > 0;
    }

    public async Task<bool> AllPlacesExistAsync(
        IReadOnlyList<string> placeIds,
        CancellationToken cancellationToken = default)
    {
        var oids = new List<ObjectId>(placeIds.Count);
        foreach (var id in placeIds)
        {
            if (!ObjectId.TryParse(id, out var oid))
            {
                return false;
            }
            oids.Add(oid);
        }

        var count = await Places.CountDocumentsAsync(
            Builders<ManagerDiaDiemDocument>.Filter.In(x => x.Id, oids),
            cancellationToken: cancellationToken);
        return count == oids.Count;
    }

    public async Task<ManagerTourSnapshotDto?> GetSnapshotAsync(
        string tourId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return null;
        }

        var tour = await Tours.Find(x => x.Id == tourOid).FirstOrDefaultAsync(cancellationToken);
        return tour is null
            ? null
            : new ManagerTourSnapshotDto(
                tour.Id.ToString(), tour.MaTour, tour.TenTour, tour.BanId.ToString(), tour.TrangThai);
    }

    public async Task<string> CreateAsync(
        CreateManagerTourRecord record,
        CancellationToken cancellationToken = default)
    {
        var resolvedCode = string.IsNullOrWhiteSpace(record.Code)
            ? await GenerateNextTourCodeAsync(cancellationToken)
            : record.Code.Trim().ToUpperInvariant();

        var tourDoc = new ManagerTourDocument
        {
            Id = ObjectId.GenerateNewId(),
            MaTour = resolvedCode,
            TenTour = record.Name,
            MoTaNgan = record.ShortDescription,
            MoTa = record.Description,
            SoNgay = record.Days,
            SoDem = record.Nights,
            GiaNguoiLon = record.AdultPrice,
            GiaTreEm = record.ChildPrice,
            GiaEmBe = record.InfantPrice,
            SoNguoiToiThieu = record.MinGuests,
            SoNguoiToiDa = record.MaxGuests,
            LoaiTourId = ObjectId.Parse(record.TourTypeId),
            BanId = ObjectId.Parse(record.DepartmentId),
            TrangThai = ManagerRules.TourStatusDraft,
            NguoiTaoId = ObjectId.Parse(record.CreatedByStaffProfileId),
            NguoiDuyetId = null,
            NgayTao = record.CreatedAtUtc,
            NgayDuyet = null,
            LyDoTuChoi = null,
            AnhBia = record.CoverImageUrl,
            HinhAnh = record.Images.Select(MapImage).ToList()
        };

        await Tours.InsertOneAsync(tourDoc, cancellationToken: cancellationToken);
        await ReplacePlacesAsync(tourDoc.Id, record.Places, cancellationToken);
        return tourDoc.Id.ToString();
    }

    private async Task<string> GenerateNextTourCodeAsync(CancellationToken cancellationToken)
    {
        var counters = _context.Database.GetCollection<BsonDocument>("COUNTERS");
        var filter = Builders<BsonDocument>.Filter.Eq("_id", "TOUR_CODE");
        var update = Builders<BsonDocument>.Update.Inc("seq", 1L);
        var options = new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After };

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var counter = await counters.FindOneAndUpdateAsync(filter, update, options, cancellationToken);
            var seq = counter.GetValue("seq", 1L).ToInt64();
            var candidate = $"DPV-TOUR-{seq:D5}";
            var exists = await Tours.Find(x => x.MaTour == candidate).AnyAsync(cancellationToken);
            if (!exists) return candidate;
        }

        return $"DPV-TOUR-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }

    public async Task<bool> UpdateAsync(
        string tourId,
        UpdateManagerTourRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return false;
        }

        var update = Builders<ManagerTourDocument>.Update
            .Set(x => x.TenTour, record.Name)
            .Set(x => x.MoTaNgan, record.ShortDescription)
            .Set(x => x.MoTa, record.Description)
            .Set(x => x.SoNgay, record.Days)
            .Set(x => x.SoDem, record.Nights)
            .Set(x => x.GiaNguoiLon, record.AdultPrice)
            .Set(x => x.GiaTreEm, record.ChildPrice)
            .Set(x => x.GiaEmBe, record.InfantPrice)
            .Set(x => x.SoNguoiToiThieu, record.MinGuests)
            .Set(x => x.SoNguoiToiDa, record.MaxGuests)
            .Set(x => x.LoaiTourId, ObjectId.Parse(record.TourTypeId))
            .Set(x => x.BanId, ObjectId.Parse(record.DepartmentId))
            .Set(x => x.AnhBia, record.CoverImageUrl)
            .Set(x => x.HinhAnh, record.Images.Select(MapImage).ToList());

        var result = await Tours.UpdateOneAsync(
            Builders<ManagerTourDocument>.Filter.Eq(x => x.Id, tourOid),
            update,
            cancellationToken: cancellationToken);

        if (result.MatchedCount == 0)
        {
            return false;
        }

        await ReplacePlacesAsync(tourOid, record.Places, cancellationToken);
        return true;
    }

    public async Task<bool> TryTransitionStatusAsync(
        string tourId,
        string expectedStatus,
        string targetStatus,
        bool clearRejectionReason,
        CancellationToken cancellationToken = default,
        string? rejectionReason = null,
        DateTime? reviewedAtUtc = null)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return false;
        }

        var filter = Builders<ManagerTourDocument>.Filter.And(
            Builders<ManagerTourDocument>.Filter.Eq(x => x.Id, tourOid),
            Builders<ManagerTourDocument>.Filter.Eq(x => x.TrangThai, expectedStatus));

        var update = Builders<ManagerTourDocument>.Update.Set(x => x.TrangThai, targetStatus);
        if (clearRejectionReason)
        {
            update = update.Set(x => x.LyDoTuChoi, null);
        }
        else if (!string.IsNullOrWhiteSpace(rejectionReason))
        {
            update = update.Set(x => x.LyDoTuChoi, rejectionReason.Trim());
        }

        if (reviewedAtUtc.HasValue)
        {
            update = update.Set(x => x.NgayDuyet, reviewedAtUtc.Value);
        }

        var result = await Tours.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    private async Task ReplacePlacesAsync(
        ObjectId tourId,
        IReadOnlyList<ManagerTourPlaceInput> places,
        CancellationToken cancellationToken)
    {
        await TourPlaces.DeleteManyAsync(
            Builders<ManagerTourDiaDiemDocument>.Filter.Eq(x => x.TourId, tourId),
            cancellationToken);

        if (places.Count == 0)
        {
            return;
        }

        var docs = places
            .OrderBy(p => p.Order)
            .Select(p => new ManagerTourDiaDiemDocument
            {
                Id = ObjectId.GenerateNewId(),
                TourId = tourId,
                DiaDiemId = ObjectId.Parse(p.PlaceId),
                ThuTu = p.Order,
                GhiChu = p.Note
            })
            .ToList();

        await TourPlaces.InsertManyAsync(docs, cancellationToken: cancellationToken);
    }

    private async Task<IReadOnlyList<ManagerTourSummaryDto>> HydrateSummariesAsync(
        IReadOnlyList<ManagerTourDocument> docs,
        CancellationToken cancellationToken)
    {
        var banIds = docs.Select(d => d.BanId).Distinct().ToList();
        var typeIds = docs.Select(d => d.LoaiTourId).Distinct().ToList();
        var creatorIds = docs.Select(d => d.NguoiTaoId).Distinct().ToList();
        var tourIds = docs.Select(d => d.Id).ToList();

        var bans = await Bans.Find(Builders<ManagerBanDocument>.Filter.In(x => x.Id, banIds))
            .ToListAsync(cancellationToken);
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        var types = await TourTypes.Find(Builders<ManagerLoaiTourDocument>.Filter.In(x => x.Id, typeIds))
            .ToListAsync(cancellationToken);
        var typeMap = types.ToDictionary(t => t.Id, t => t.TenLoaiTour);

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, creatorIds))
            .ToListAsync(cancellationToken);
        var staffMap = staff.ToDictionary(s => s.Id, s => s.HoTen);

        var depCounts = await Departures.Aggregate()
            .Match(Builders<ManagerDotKhoiHanhDocument>.Filter.In(x => x.TourId, tourIds))
            .Group(x => x.TourId, g => new { TourId = g.Key, Count = (long)g.Count() })
            .ToListAsync(cancellationToken);
        var depCountMap = depCounts.ToDictionary(x => x.TourId, x => x.Count);

        return docs.Select(d => new ManagerTourSummaryDto(
            TourId: d.Id.ToString(),
            Code: d.MaTour,
            Name: d.TenTour,
            DepartmentId: d.BanId.ToString(),
            DepartmentName: banMap.GetValueOrDefault(d.BanId) ?? string.Empty,
            TourTypeId: d.LoaiTourId.ToString(),
            TourTypeName: typeMap.GetValueOrDefault(d.LoaiTourId) ?? string.Empty,
            Days: d.SoNgay,
            Nights: d.SoDem,
            AdultPrice: d.GiaNguoiLon,
            Status: d.TrangThai,
            CreatedByName: staffMap.GetValueOrDefault(d.NguoiTaoId) ?? string.Empty,
            CreatedAtUtc: d.NgayTao,
            DepartureCount: depCountMap.GetValueOrDefault(d.Id),
            CoverImageUrl: d.AnhBia)).ToList();
    }

    private async Task<IReadOnlyList<ManagerTourPlaceDto>> LoadPlacesAsync(
        ObjectId tourId,
        CancellationToken cancellationToken)
    {
        var links = await TourPlaces
            .Find(Builders<ManagerTourDiaDiemDocument>.Filter.Eq(x => x.TourId, tourId))
            .SortBy(x => x.ThuTu)
            .ToListAsync(cancellationToken);

        if (links.Count == 0)
        {
            return Array.Empty<ManagerTourPlaceDto>();
        }

        var placeIds = links.Select(l => l.DiaDiemId).Distinct().ToList();
        var places = await Places.Find(Builders<ManagerDiaDiemDocument>.Filter.In(x => x.Id, placeIds))
            .ToListAsync(cancellationToken);
        var placeMap = places.ToDictionary(p => p.Id);

        var provinceIds = places.Select(p => p.TinhThanhId).Distinct().ToList();
        var provinces = provinceIds.Count > 0
            ? await Provinces.Find(Builders<ManagerTinhThanhDocument>.Filter.In(x => x.Id, provinceIds))
                .ToListAsync(cancellationToken)
            : [];
        var provinceMap = provinces.ToDictionary(p => p.Id, p => p.TenTinhThanh);

        return links.Select(link =>
        {
            placeMap.TryGetValue(link.DiaDiemId, out var place);
            return new ManagerTourPlaceDto(
                PlaceId: link.DiaDiemId.ToString(),
                PlaceName: place?.TenDiaDiem ?? string.Empty,
                ProvinceName: place is not null ? provinceMap.GetValueOrDefault(place.TinhThanhId) : null,
                Order: link.ThuTu,
                Note: link.GhiChu);
        }).ToList();
    }

    private async Task<IReadOnlyList<ManagerTourHistoryItemDto>> LoadHistoryAsync(
        ObjectId tourId,
        CancellationToken cancellationToken)
    {
        var logs = await _context.NhatKyHeThong
            .Find(Builders<NhatKyHeThongDocument>.Filter.Or(
                Builders<NhatKyHeThongDocument>.Filter.And(
                    Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceType, ManagerRules.TourResourceType),
                    Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceId, tourId)),
                Builders<NhatKyHeThongDocument>.Filter.And(
                    Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.TenBang, ManagerRules.TourResourceType),
                    Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.IdBanGhi, tourId))))
            .SortByDescending(x => x.NgayTao)
            .ToListAsync(cancellationToken);

        if (logs.Count == 0)
        {
            return Array.Empty<ManagerTourHistoryItemDto>();
        }

        var actorIds = logs
            .Where(l => l.TaiKhoanId.HasValue)
            .Select(l => l.TaiKhoanId!.Value)
            .Distinct()
            .ToList();

        var staffDocs = actorIds.Count > 0
            ? await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.TaiKhoanId, actorIds))
                .ToListAsync(cancellationToken)
            : [];
        var actorNameMap = staffDocs.ToDictionary(s => s.TaiKhoanId, s => s.HoTen);

        return logs.Select(log => new ManagerTourHistoryItemDto(
            AuditLogId: log.Id.ToString(),
            Action: log.HanhDong,
            ActorName: log.TaiKhoanId.HasValue ? actorNameMap.GetValueOrDefault(log.TaiKhoanId.Value) : null,
            PreviousStatus: ReadBsonString(log.DuLieuCu, "trang_thai"),
            NewStatus: ReadBsonString(log.DuLieuMoi, "trang_thai"),
            Reason: ReadBsonString(log.DuLieuMoi, "ly_do_tu_choi"),
            OccurredAtUtc: log.NgayTao)).ToList();
    }

    private static TourImageEmbeddedDocument MapImage(ManagerTourImageInput img) =>
        new()
        {
            Url = img.Url,
            TieuDe = img.Title,
            MoTa = img.Caption,
            ViTri = img.Placement,
            ThuTu = img.Order
        };

    private static string? ReadBsonString(BsonDocument? doc, string key)
    {
        if (doc is null || !doc.TryGetValue(key, out var val) || val.IsBsonNull)
        {
            return null;
        }
        return val.IsString ? val.AsString : val.ToString();
    }

    private static PagedResult<ManagerTourSummaryDto> EmptyPage(int page, int pageSize) =>
        new(Array.Empty<ManagerTourSummaryDto>(), 0, page, pageSize);
}

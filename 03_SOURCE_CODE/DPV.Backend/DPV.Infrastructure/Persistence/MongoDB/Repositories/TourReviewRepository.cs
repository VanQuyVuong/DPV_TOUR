using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class TourReviewRepository : ITourReviewRepository
{
    private readonly MongoDbContext _context;

    public TourReviewRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<DepartmentHeadTourDocument> Tours =>
        _context.Database.GetCollection<DepartmentHeadTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<DepartmentHeadBanDocument> Bans =>
        _context.Database.GetCollection<DepartmentHeadBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<DepartmentHeadLoaiTourDocument> TourTypes =>
        _context.Database.GetCollection<DepartmentHeadLoaiTourDocument>(MongoCollectionNames.LoaiTour);

    private IMongoCollection<DepartmentHeadDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<DepartmentHeadDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<DepartmentHeadBookingAggregateDocument> Bookings =>
        _context.Database.GetCollection<DepartmentHeadBookingAggregateDocument>(MongoCollectionNames.Booking);

    public async Task<DepartmentHeadDashboardDataDto> GetDashboardDataAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return EmptyDashboard();
        }

        var tourScopeFilter = Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids);
        var scopedTours = await Tours.Find(tourScopeFilter).ToListAsync(cancellationToken);

        var counts = TourReviewRules.AllTourStatuses.ToDictionary(s => s, _ => 0L, StringComparer.Ordinal);
        foreach (var tour in scopedTours)
        {
            if (counts.ContainsKey(tour.TrangThai))
            {
                counts[tour.TrangThai]++;
            }
        }

        var pendingDocs = scopedTours
            .Where(t => string.Equals(t.TrangThai, TourReviewRules.TourPendingReviewStatus, StringComparison.Ordinal))
            .OrderBy(t => t.NgayTao)
            .ThenBy(t => t.Id)
            .Take(5)
            .ToList();

        var pendingSummaries = await HydrateTourSummariesAsync(pendingDocs, cancellationToken);

        var tourMap = scopedTours.ToDictionary(t => t.Id);
        var scopedTourIds = scopedTours.Select(t => t.Id).ToList();

        if (scopedTourIds.Count == 0)
        {
            return new DepartmentHeadDashboardDataDto(
                TourCountsByStatus: counts,
                PendingReviewCount: counts[TourReviewRules.TourPendingReviewStatus],
                PendingReviews: pendingSummaries,
                UpcomingDepartures: Array.Empty<DepartmentDepartureSummaryDto>(),
                SeatsBooked: 0,
                SeatsCapacity: 0);
        }

        var upcomingFilter = Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.And(
            Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.In(x => x.TourId, scopedTourIds),
            Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Gte(x => x.NgayKhoiHanh, utcNow),
            Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Ne(x => x.TrangThai, "DA_HUY"));

        var upcomingDocsAll = await Departures.Find(upcomingFilter)
            .SortBy(x => x.NgayKhoiHanh)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        long seatsBooked = upcomingDocsAll.Sum(d => (long)d.SoChoDaDat);
        long seatsCapacity = upcomingDocsAll.Sum(d => (long)d.SoChoToiDa);

        var topUpcoming = upcomingDocsAll.Take(5).ToList();
        var bookingStats = await AggregateBookingStatsAsync(topUpcoming.Select(d => d.Id).ToList(), cancellationToken);

        var upcomingSummaries = topUpcoming.Select(d =>
        {
            tourMap.TryGetValue(d.TourId, out var tour);
            bookingStats.TryGetValue(d.Id, out var stats);
            return new DepartmentDepartureSummaryDto(
                DepartureId: d.Id.ToString(),
                Code: d.MaDot,
                TourId: d.TourId.ToString(),
                TourCode: tour?.MaTour ?? string.Empty,
                TourName: tour?.TenTour ?? string.Empty,
                StartDateUtc: d.NgayKhoiHanh,
                EndDateUtc: d.NgayKetThuc,
                Capacity: d.SoChoToiDa,
                BookedSeats: d.SoChoDaDat,
                AvailableSeats: Math.Max(0, d.SoChoToiDa - d.SoChoDaDat),
                Status: d.TrangThai,
                BookingCount: stats.BookingCount,
                GuestCount: stats.GuestCount);
        }).ToList();

        return new DepartmentHeadDashboardDataDto(
            TourCountsByStatus: counts,
            PendingReviewCount: counts[TourReviewRules.TourPendingReviewStatus],
            PendingReviews: pendingSummaries,
            UpcomingDepartures: upcomingSummaries,
            SeatsBooked: seatsBooked,
            SeatsCapacity: seatsCapacity);
    }

    public async Task<PagedResult<TourReviewSummaryDto>> GetPagedToursAsync(
        DepartmentTourQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var banOids = ParseObjectIds(criteria.DepartmentIds);
        if (banOids.Count == 0 || criteria.AllowedStatuses.Count == 0)
        {
            return new PagedResult<TourReviewSummaryDto>(
                Array.Empty<TourReviewSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var filters = new List<FilterDefinition<DepartmentHeadTourDocument>>
        {
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids),
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.TrangThai, criteria.AllowedStatuses)
        };

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            filters.Add(Builders<DepartmentHeadTourDocument>.Filter.Or(
                Builders<DepartmentHeadTourDocument>.Filter.Regex(x => x.MaTour, regex),
                Builders<DepartmentHeadTourDocument>.Filter.Regex(x => x.TenTour, regex)));
        }

        var combined = Builders<DepartmentHeadTourDocument>.Filter.And(filters);
        var totalCount = await Tours.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            return new PagedResult<TourReviewSummaryDto>(
                Array.Empty<TourReviewSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var sort = criteria.SortOldestFirst
            ? Builders<DepartmentHeadTourDocument>.Sort.Ascending(x => x.NgayTao).Ascending(x => x.Id)
            : Builders<DepartmentHeadTourDocument>.Sort.Descending(x => x.NgayTao).Descending(x => x.Id);

        var docs = await Tours.Find(combined)
            .Sort(sort)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var items = await HydrateTourSummariesAsync(docs, cancellationToken);
        return new PagedResult<TourReviewSummaryDto>(items, totalCount, criteria.Page, criteria.PageSize);
    }

    public async Task<TourReviewDetailDto?> GetTourDetailInScopeAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return null;
        }

        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return null;
        }

        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourOid),
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids));

        var tour = await Tours.Find(filter).FirstOrDefaultAsync(cancellationToken);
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
        var staffById = staffDocs.ToDictionary(s => s.Id, s => s.HoTen);

        var places = await LoadTourPlacesAsync(tour.Id, cancellationToken);

        var departureDocs = await Departures
            .Find(Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Eq(x => x.TourId, tour.Id))
            .SortBy(x => x.NgayKhoiHanh)
            .ToListAsync(cancellationToken);

        IReadOnlyList<GuidePhanCongHdvDocument> guideAssignments = departureDocs.Count == 0
            ? Array.Empty<GuidePhanCongHdvDocument>()
            : await _context.Database.GetCollection<GuidePhanCongHdvDocument>(MongoCollectionNames.PhanCongHdv)
                .Find(Builders<GuidePhanCongHdvDocument>.Filter.And(
                    Builders<GuidePhanCongHdvDocument>.Filter.In(x => x.DotKhoiHanhId, departureDocs.Select(d => d.Id)),
                    Builders<GuidePhanCongHdvDocument>.Filter.In(x => x.TrangThai, ["DA_PHAN_CONG", "DA_XAC_NHAN", "DANG_THAM_GIA"])))
                .ToListAsync(cancellationToken);
        var guideIds = guideAssignments.Select(x => x.NhanSuId).Distinct().ToArray();
        var guideNames = guideIds.Length == 0
            ? new Dictionary<ObjectId, string>()
            : (await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, guideIds))
                .ToListAsync(cancellationToken))
                .ToDictionary(x => x.Id, x => x.HoTen);
        var guidesByDeparture = guideAssignments
            .GroupBy(x => x.DotKhoiHanhId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)group
                    .Select(x => guideNames.GetValueOrDefault(x.NhanSuId, ""))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct(StringComparer.Ordinal)
                    .ToArray());

        var itineraryCollection = _context.Database.GetCollection<CustomerLichTrinhV2Document>(MongoCollectionNames.LichTrinh);
        var itineraryDocs = departureDocs.Count == 0
            ? new List<CustomerLichTrinhV2Document>()
            : await itineraryCollection.Find(Builders<CustomerLichTrinhV2Document>.Filter.In(x => x.DotKhoiHanhId, departureDocs.Select(x => x.Id)))
                .SortBy(x => x.DotKhoiHanhId).ThenBy(x => x.ThuTu).ThenBy(x => x.NgayThu)
                .ToListAsync(cancellationToken);
        var itineraryPlaceIds = itineraryDocs.Where(x => x.DiaDiemId.HasValue).Select(x => x.DiaDiemId!.Value).Distinct().ToArray();
        var itineraryPlaceNames = itineraryPlaceIds.Length == 0
            ? new Dictionary<ObjectId, string>()
            : (await _context.Database.GetCollection<DepartmentHeadDiaDiemDocument>(MongoCollectionNames.DiaDiem)
                .Find(Builders<DepartmentHeadDiaDiemDocument>.Filter.In(x => x.Id, itineraryPlaceIds))
                .ToListAsync(cancellationToken))
                .ToDictionary(x => x.Id, x => x.TenDiaDiem);
        var itineraryByDeparture = itineraryDocs.GroupBy(x => x.DotKhoiHanhId).ToDictionary(
            group => group.Key,
            group => (IReadOnlyList<TourItineraryItemDto>)group.Select(item => new TourItineraryItemDto(
                item.NgayThu,
                item.TieuDe,
                item.NoiDung,
                item.DiaDiemId.HasValue ? itineraryPlaceNames.GetValueOrDefault(item.DiaDiemId.Value) : null,
                item.GioBatDau,
                item.GioKetThuc)).ToArray());

        var now = DateTime.UtcNow;
        var departmentHeadAssignment = await _context.Database
            .GetCollection<DepartmentHeadPhanCongBanDocument>(MongoCollectionNames.PhanCongBan)
            .Find(Builders<DepartmentHeadPhanCongBanDocument>.Filter.And(
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.BanId, tour.BanId),
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.ViTriTrongBan, "TRUONG_BAN"),
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, "DANG_THAM_GIA"),
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Lte(x => x.NgayBatDau, now),
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Or(
                    Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<DepartmentHeadPhanCongBanDocument>.Filter.Gte(x => x.NgayKetThuc, now))))
            .FirstOrDefaultAsync(cancellationToken);
        string? departmentHeadName = null;
        if (departmentHeadAssignment is not null)
        {
            var departmentHead = await _context.HoSoNhanSu
                .Find(x => x.Id == departmentHeadAssignment.NhanSuId)
                .FirstOrDefaultAsync(cancellationToken);
            departmentHeadName = departmentHead?.HoTen;
        }

        var departuresSummary = departureDocs.Select(d => new TourDepartureBriefDto(
            DepartureId: d.Id.ToString(),
            Code: d.MaDot,
            StartDateUtc: d.NgayKhoiHanh,
            EndDateUtc: d.NgayKetThuc,
            MaxCapacity: d.SoChoToiDa,
            BookedSeats: d.SoChoDaDat,
            AdultPrice: d.GiaNguoiLon,
            Status: d.TrangThai,
            GuideNames: guidesByDeparture.GetValueOrDefault(d.Id, Array.Empty<string>()),
            Itinerary: itineraryByDeparture.GetValueOrDefault(d.Id, Array.Empty<TourItineraryItemDto>()))).ToList();

        var reviewHistory = await LoadReviewHistoryAsync(tour.Id, cancellationToken);
        var latestReviewActorName = reviewHistory
            .FirstOrDefault(x => x.Action is TourReviewRules.ActionApproveTour or TourReviewRules.ActionRequestTourChanges)
            ?.ActorName;

        return new TourReviewDetailDto(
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
            CreatedByName: staffById.GetValueOrDefault(tour.NguoiTaoId) ?? string.Empty,
            CreatedAtUtc: tour.NgayTao,
            LastReview: new TourLastReviewDto(
                ReviewerName: tour.NguoiDuyetId.HasValue
                    ? staffById.GetValueOrDefault(tour.NguoiDuyetId.Value) ?? latestReviewActorName
                    : latestReviewActorName,
                ReviewedAtUtc: tour.NgayDuyet,
                RejectionReason: tour.LyDoTuChoi),
            Places: places,
            DeparturesSummary: departuresSummary,
            ReviewHistory: reviewHistory,
            AllowedActions: TourReviewRules.GetAllowedReviewActions(tour.TrangThai),
            CoverImageUrl: tour.AnhBia,
            Images: (tour.HinhAnh ?? [])
                .OrderBy(i => i.ThuTu)
                .Select(i => new TourImageDto(
                    i.Url,
                    i.TieuDe,
                    i.MoTa,
                    string.IsNullOrWhiteSpace(i.ViTri) ? "GALLERY" : i.ViTri,
                    i.ThuTu))
                .ToArray(),
            DepartmentHeadName: departmentHeadName);
    }

    public async Task<TourReviewDetailDto?> GetAdminTourDetailAsync(
        string tourId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourObjectId))
        {
            return null;
        }

        var tour = await Tours.Find(x => x.Id == tourObjectId).FirstOrDefaultAsync(cancellationToken);
        return tour is null
            ? null
            : await GetTourDetailInScopeAsync(tourId, [tour.BanId.ToString()], cancellationToken);
    }

    public async Task<bool> TryUpdateAdminTourReviewStatusAsync(
        string tourId,
        string expectedCurrentStatus,
        string targetStatus,
        string? reviewerStaffProfileId,
        DateTime reviewedAtUtc,
        string? rejectionReason,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourObjectId))
        {
            return false;
        }

        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourObjectId),
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.TrangThai, expectedCurrentStatus));
        var update = Builders<DepartmentHeadTourDocument>.Update
            .Set(x => x.TrangThai, targetStatus)
            .Set(x => x.NgayDuyet, reviewedAtUtc)
            .Set(x => x.LyDoTuChoi, rejectionReason);

        if (!string.IsNullOrWhiteSpace(reviewerStaffProfileId) && ObjectId.TryParse(reviewerStaffProfileId, out var reviewerId))
        {
            update = update.Set(x => x.NguoiDuyetId, reviewerId);
        }
        else
        {
            update = update.Unset(x => x.NguoiDuyetId);
        }

        var session = MongoTransactionContext.CurrentSession;
        var result = session is not null
            ? await Tours.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken)
            : await Tours.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    public async Task<TourReviewActionTargetDto?> GetTourForReviewActionAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return null;
        }

        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return null;
        }

        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourOid),
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids));

        var session = MongoTransactionContext.CurrentSession;
        var tour = session is not null
            ? await Tours.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await Tours.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return tour is null
            ? null
            : new TourReviewActionTargetDto(
                TourId: tour.Id.ToString(),
                Code: tour.MaTour,
                Name: tour.TenTour,
                DepartmentId: tour.BanId.ToString(),
                Status: tour.TrangThai,
                CreatedByStaffId: tour.NguoiTaoId.ToString());
    }

    public async Task<bool> TryUpdateTourReviewStatusAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        string expectedCurrentStatus,
        string targetStatus,
        string reviewerStaffProfileId,
        DateTime reviewedAtUtc,
        string? rejectionReason,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid) ||
            !ObjectId.TryParse(reviewerStaffProfileId, out var reviewerOid))
        {
            return false;
        }

        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return false;
        }

        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourOid),
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids),
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.TrangThai, expectedCurrentStatus));

        var update = Builders<DepartmentHeadTourDocument>.Update
            .Set(x => x.TrangThai, targetStatus)
            .Set(x => x.NguoiDuyetId, reviewerOid)
            .Set(x => x.NgayDuyet, reviewedAtUtc)
            .Set(x => x.LyDoTuChoi, rejectionReason);

        var session = MongoTransactionContext.CurrentSession;
        var result = session is not null
            ? await Tours.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken)
            : await Tours.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);

        return result.ModifiedCount == 1;
    }

    private async Task<IReadOnlyList<TourReviewSummaryDto>> HydrateTourSummariesAsync(
        IReadOnlyList<DepartmentHeadTourDocument> docs,
        CancellationToken cancellationToken)
    {
        if (docs.Count == 0)
        {
            return Array.Empty<TourReviewSummaryDto>();
        }

        var banIds = docs.Select(d => d.BanId).Distinct().ToList();
        var typeIds = docs.Select(d => d.LoaiTourId).Distinct().ToList();
        var creatorIds = docs.Select(d => d.NguoiTaoId).Distinct().ToList();
        var tourIds = docs.Select(d => d.Id).ToList();

        var bans = await Bans.Find(Builders<DepartmentHeadBanDocument>.Filter.In(x => x.Id, banIds))
            .ToListAsync(cancellationToken);
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        var types = await TourTypes.Find(Builders<DepartmentHeadLoaiTourDocument>.Filter.In(x => x.Id, typeIds))
            .ToListAsync(cancellationToken);
        var typeMap = types.ToDictionary(t => t.Id, t => t.TenLoaiTour);

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, creatorIds))
            .ToListAsync(cancellationToken);
        var staffMap = staff.ToDictionary(s => s.Id, s => s.HoTen);

        var departureCounts = await Departures.Aggregate()
            .Match(Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.And(
                Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.In(x => x.TourId, tourIds),
                Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Ne(x => x.TrangThai, "DA_HUY")))
            .Group(x => x.TourId, g => new { TourId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var depCountMap = departureCounts.ToDictionary(x => x.TourId, x => x.Count);

        return docs.Select(d => new TourReviewSummaryDto(
            TourId: d.Id.ToString(),
            Code: d.MaTour,
            Name: d.TenTour,
            DepartmentId: d.BanId.ToString(),
            DepartmentName: banMap.GetValueOrDefault(d.BanId) ?? string.Empty,
            TourTypeName: typeMap.GetValueOrDefault(d.LoaiTourId) ?? string.Empty,
            Days: d.SoNgay,
            Nights: d.SoDem,
            AdultPrice: d.GiaNguoiLon,
            CreatedByName: staffMap.GetValueOrDefault(d.NguoiTaoId) ?? string.Empty,
            CreatedAtUtc: d.NgayTao,
            Status: d.TrangThai,
            ActiveDepartureCount: depCountMap.GetValueOrDefault(d.Id))).ToList();
    }

    private async Task<IReadOnlyList<TourPlaceDetailDto>> LoadTourPlacesAsync(
        ObjectId tourId,
        CancellationToken cancellationToken)
    {
        var linksCol = _context.Database.GetCollection<DepartmentHeadTourDiaDiemDocument>(MongoCollectionNames.TourDiaDiem);
        var placesCol = _context.Database.GetCollection<DepartmentHeadDiaDiemDocument>(MongoCollectionNames.DiaDiem);
        var provincesCol = _context.Database.GetCollection<DepartmentHeadTinhThanhDocument>(MongoCollectionNames.TinhThanh);

        var links = await linksCol
            .Find(Builders<DepartmentHeadTourDiaDiemDocument>.Filter.Eq(x => x.TourId, tourId))
            .SortBy(x => x.ThuTu)
            .ToListAsync(cancellationToken);

        if (links.Count == 0)
        {
            return Array.Empty<TourPlaceDetailDto>();
        }

        var placeIds = links.Select(l => l.DiaDiemId).Distinct().ToList();
        var placeDocs = await placesCol
            .Find(Builders<DepartmentHeadDiaDiemDocument>.Filter.In(x => x.Id, placeIds))
            .ToListAsync(cancellationToken);
        var placeMap = placeDocs.ToDictionary(p => p.Id);

        var provinceIds = placeDocs.Select(p => p.TinhThanhId).Distinct().ToList();
        var provinceDocs = await provincesCol
            .Find(Builders<DepartmentHeadTinhThanhDocument>.Filter.In(x => x.Id, provinceIds))
            .ToListAsync(cancellationToken);
        var provinceMap = provinceDocs.ToDictionary(p => p.Id, p => p.TenTinhThanh);

        return links.Select(link =>
        {
            placeMap.TryGetValue(link.DiaDiemId, out var place);
            string? provinceName = place is not null
                ? provinceMap.GetValueOrDefault(place.TinhThanhId)
                : null;

            return new TourPlaceDetailDto(
                PlaceId: link.DiaDiemId.ToString(),
                PlaceName: place?.TenDiaDiem ?? string.Empty,
                ProvinceName: provinceName,
                Order: link.ThuTu,
                Note: link.GhiChu);
        }).ToList();
    }

    private async Task<IReadOnlyList<TourReviewHistoryItemDto>> LoadReviewHistoryAsync(
        ObjectId tourId,
        CancellationToken cancellationToken)
    {
        var filter = Builders<NhatKyHeThongDocument>.Filter.And(
            Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceType, TourReviewRules.TourResourceType),
            Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceId, tourId));

        var logs = await _context.NhatKyHeThong
            .Find(filter)
            .SortByDescending(x => x.NgayTao)
            .ToListAsync(cancellationToken);

        if (logs.Count == 0)
        {
            return Array.Empty<TourReviewHistoryItemDto>();
        }

        var actorAccountIds = logs
            .Where(l => l.TaiKhoanId.HasValue)
            .Select(l => l.TaiKhoanId!.Value)
            .Distinct()
            .ToList();

        var staffDocs = actorAccountIds.Count > 0
            ? await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.TaiKhoanId, actorAccountIds))
                .ToListAsync(cancellationToken)
            : [];
        var actorNameByAccountId = staffDocs.ToDictionary(s => s.TaiKhoanId, s => s.HoTen);
        var unresolvedAccountIds = actorAccountIds.Where(id => !actorNameByAccountId.ContainsKey(id)).ToArray();
        if (unresolvedAccountIds.Length > 0)
        {
            var accounts = await _context.TaiKhoan
                .Find(Builders<TaiKhoanDocument>.Filter.In(x => x.Id, unresolvedAccountIds))
                .ToListAsync(cancellationToken);
            foreach (var account in accounts)
            {
                actorNameByAccountId[account.Id] = account.TenDangNhap;
            }
        }

        return logs.Select(log =>
        {
            string? prev = GetStringField(log.DuLieuCu, "trang_thai");
            string? next = GetStringField(log.DuLieuMoi, "trang_thai");
            string? reason = GetStringField(log.DuLieuMoi, "ly_do_tu_choi");
            string? actorName = log.TaiKhoanId.HasValue
                ? actorNameByAccountId.GetValueOrDefault(log.TaiKhoanId.Value)
                : null;

            return new TourReviewHistoryItemDto(
                AuditLogId: log.Id.ToString(),
                Action: log.HanhDong,
                ActorName: actorName,
                PreviousStatus: prev,
                NewStatus: next,
                Reason: reason,
                OccurredAtUtc: log.NgayTao);
        }).ToList();
    }

    private async Task<Dictionary<ObjectId, (long BookingCount, long GuestCount)>> AggregateBookingStatsAsync(
        IReadOnlyList<ObjectId> departureIds,
        CancellationToken cancellationToken)
    {
        if (departureIds.Count == 0)
        {
            return new Dictionary<ObjectId, (long, long)>();
        }

        var matchFilter = Builders<DepartmentHeadBookingAggregateDocument>.Filter.And(
            Builders<DepartmentHeadBookingAggregateDocument>.Filter.In(x => x.DotKhoiHanhId, departureIds),
            Builders<DepartmentHeadBookingAggregateDocument>.Filter.Nin(x => x.TrangThai, TourReviewRules.ExcludedBookingStatusesFromTotals));

        var grouped = await Bookings.Aggregate()
            .Match(matchFilter)
            .Group(
                x => x.DotKhoiHanhId,
                g => new
                {
                    DepartureId = g.Key,
                    BookingCount = (long)g.Count(),
                    GuestCount = (long)g.Sum(b => b.TongSoNguoi)
                })
            .ToListAsync(cancellationToken);

        return grouped.ToDictionary(x => x.DepartureId, x => (x.BookingCount, x.GuestCount));
    }

    private static string? GetStringField(BsonDocument? doc, string key)
    {
        if (doc is null || !doc.TryGetValue(key, out var value) || value.IsBsonNull)
        {
            return null;
        }

        return value.IsString ? value.AsString : value.ToString();
    }

    private static List<ObjectId> ParseObjectIds(IReadOnlyList<string> ids)
    {
        var result = new List<ObjectId>(ids.Count);
        foreach (var id in ids)
        {
            if (ObjectId.TryParse(id, out var oid))
            {
                result.Add(oid);
            }
        }

        return result;
    }

    private static DepartmentHeadDashboardDataDto EmptyDashboard() =>
        new(
            TourCountsByStatus: TourReviewRules.AllTourStatuses.ToDictionary(s => s, _ => 0L, StringComparer.Ordinal),
            PendingReviewCount: 0,
            PendingReviews: Array.Empty<TourReviewSummaryDto>(),
            UpcomingDepartures: Array.Empty<DepartmentDepartureSummaryDto>(),
            SeatsBooked: 0,
            SeatsCapacity: 0);
}

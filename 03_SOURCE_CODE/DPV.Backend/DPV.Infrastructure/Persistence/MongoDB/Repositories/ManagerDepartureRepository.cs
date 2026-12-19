using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class ManagerDepartureRepository : IManagerDepartureRepository
{
    private readonly MongoDbContext _context;

    public ManagerDepartureRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<ManagerDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<ManagerDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<ManagerTourDocument> Tours =>
        _context.Database.GetCollection<ManagerTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<ManagerBanDocument> Bans =>
        _context.Database.GetCollection<ManagerBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<ManagerLichTrinhDocument> Itineraries =>
        _context.Database.GetCollection<ManagerLichTrinhDocument>(MongoCollectionNames.LichTrinh);

    private IMongoCollection<ManagerDiaDiemDocument> Places =>
        _context.Database.GetCollection<ManagerDiaDiemDocument>(MongoCollectionNames.DiaDiem);

    private IMongoCollection<ManagerPhanCongHdvDocument> GuideAssignments =>
        _context.Database.GetCollection<ManagerPhanCongHdvDocument>(MongoCollectionNames.PhanCongHdv);

    public async Task<PagedResult<ManagerDepartureSummaryDto>> GetPagedAsync(
        ManagerDepartureQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var filters = new List<FilterDefinition<ManagerDotKhoiHanhDocument>>();

        if (!string.IsNullOrWhiteSpace(criteria.TourId))
        {
            if (!ObjectId.TryParse(criteria.TourId, out var tourOid))
            {
                return EmptyPage(criteria.Page, criteria.PageSize);
            }
            filters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.TourId, tourOid));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            filters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.TrangThai, criteria.Status));
        }

        if (criteria.FromDateUtc.HasValue)
        {
            filters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.Gte(x => x.NgayKhoiHanh, criteria.FromDateUtc.Value));
        }

        if (criteria.ToDateUtc.HasValue)
        {
            filters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.Lte(x => x.NgayKhoiHanh, criteria.ToDateUtc.Value));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            var matchingTours = await Tours
                .Find(Builders<ManagerTourDocument>.Filter.Or(
                    Builders<ManagerTourDocument>.Filter.Regex(x => x.MaTour, regex),
                    Builders<ManagerTourDocument>.Filter.Regex(x => x.TenTour, regex)))
                .Project(x => x.Id)
                .ToListAsync(cancellationToken);

            var searchFilters = new List<FilterDefinition<ManagerDotKhoiHanhDocument>>
            {
                Builders<ManagerDotKhoiHanhDocument>.Filter.Regex(x => x.MaDot, regex)
            };

            if (matchingTours.Count > 0)
            {
                searchFilters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.In(x => x.TourId, matchingTours));
            }

            filters.Add(Builders<ManagerDotKhoiHanhDocument>.Filter.Or(searchFilters));
        }

        var combined = filters.Count > 0
            ? Builders<ManagerDotKhoiHanhDocument>.Filter.And(filters)
            : FilterDefinition<ManagerDotKhoiHanhDocument>.Empty;

        var totalCount = await Departures.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            return EmptyPage(criteria.Page, criteria.PageSize);
        }

        var docs = await Departures.Find(combined)
            .SortByDescending(x => x.NgayKhoiHanh)
            .ThenByDescending(x => x.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var items = await HydrateSummariesAsync(docs, cancellationToken);
        return new PagedResult<ManagerDepartureSummaryDto>(items, totalCount, criteria.Page, criteria.PageSize);
    }

    public async Task<ManagerDepartureDetailDto?> GetDetailAsync(
        string departureId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return null;
        }

        var dep = await Departures.Find(x => x.Id == depOid).FirstOrDefaultAsync(cancellationToken);
        if (dep is null)
        {
            return null;
        }

        var tour = await Tours.Find(x => x.Id == dep.TourId).FirstOrDefaultAsync(cancellationToken);
        var ban = tour is not null
            ? await Bans.Find(x => x.Id == tour.BanId).FirstOrDefaultAsync(cancellationToken)
            : null;

        var itineraryDocs = await Itineraries
            .Find(Builders<ManagerLichTrinhDocument>.Filter.Eq(x => x.DotKhoiHanhId, dep.Id))
            .SortBy(x => x.NgayThu)
            .ThenBy(x => x.ThuTu)
            .ToListAsync(cancellationToken);

        var placeIds = itineraryDocs
            .Where(i => i.DiaDiemId.HasValue)
            .Select(i => i.DiaDiemId!.Value)
            .Distinct()
            .ToList();
        var placeDocs = placeIds.Count > 0
            ? await Places.Find(Builders<ManagerDiaDiemDocument>.Filter.In(x => x.Id, placeIds))
                .ToListAsync(cancellationToken)
            : [];
        var placeMap = placeDocs.ToDictionary(p => p.Id, p => p.TenDiaDiem);

        var itinerary = itineraryDocs.Select(i => new ManagerDepartureItineraryItemDto(
            ItineraryId: i.Id.ToString(),
            DayNumber: i.NgayThu,
            Title: i.TieuDe,
            Content: i.NoiDung,
            PlaceId: i.DiaDiemId?.ToString(),
            PlaceName: i.DiaDiemId.HasValue ? placeMap.GetValueOrDefault(i.DiaDiemId.Value) : null,
            StartTime: i.GioBatDau,
            EndTime: i.GioKetThuc,
            Order: i.ThuTu)).ToList();

        var assignmentDocs = await GuideAssignments
            .Find(Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, dep.Id))
            .SortByDescending(x => x.NgayPhanCong)
            .ToListAsync(cancellationToken);

        var guideIds = assignmentDocs.Select(a => a.NhanSuId).Distinct().ToList();
        var staffDocs = guideIds.Count > 0
            ? await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, guideIds))
                .ToListAsync(cancellationToken)
            : [];
        var staffMap = staffDocs.ToDictionary(s => s.Id);

        var guideAssignments = assignmentDocs.Select(a =>
        {
            staffMap.TryGetValue(a.NhanSuId, out var staff);
            return new ManagerDepartureGuideAssignmentDto(
                AssignmentId: a.Id.ToString(),
                StaffProfileId: a.NhanSuId.ToString(),
                StaffCode: staff?.MaNhanSu ?? string.Empty,
                StaffName: staff?.HoTen ?? string.Empty,
                Role: a.VaiTro,
                AssignedAtUtc: a.NgayPhanCong,
                Status: a.TrangThai,
                Note: a.GhiChu);
        }).ToList();

        return new ManagerDepartureDetailDto(
            DepartureId: dep.Id.ToString(),
            Code: dep.MaDot,
            TourId: dep.TourId.ToString(),
            TourCode: tour?.MaTour ?? string.Empty,
            TourName: tour?.TenTour ?? string.Empty,
            DepartmentId: tour?.BanId.ToString() ?? string.Empty,
            DepartmentName: ban?.TenBan ?? string.Empty,
            StartDateUtc: dep.NgayKhoiHanh,
            EndDateUtc: dep.NgayKetThuc,
            MaxCapacity: dep.SoChoToiDa,
            BookedSeats: dep.SoChoDaDat,
            AvailableSeats: Math.Max(0, dep.SoChoToiDa - dep.SoChoDaDat),
            AdultPrice: dep.GiaNguoiLon,
            ChildPrice: dep.GiaTreEm,
            InfantPrice: dep.GiaEmBe,
            Status: dep.TrangThai,
            CreatedAtUtc: dep.NgayTao,
            Itinerary: itinerary,
            GuideAssignments: guideAssignments,
            AllowedTransitions: ManagerRules.GetAllowedDepartureTransitions(dep.TrangThai),
            CanEdit: ManagerRules.CanEditDeparture(dep.TrangThai));
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        await Departures.CountDocumentsAsync(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.MaDot, code),
            cancellationToken: cancellationToken) > 0;

    public async Task<ManagerDepartureSnapshotDto?> GetSnapshotAsync(
        string departureId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return null;
        }

        var dep = await Departures.Find(x => x.Id == depOid).FirstOrDefaultAsync(cancellationToken);
        return dep is null
            ? null
            : new ManagerDepartureSnapshotDto(
                dep.Id.ToString(), dep.MaDot, dep.TourId.ToString(), dep.TrangThai, dep.SoChoToiDa, dep.SoChoDaDat);
    }

    public async Task<string> CreateAsync(
        CreateManagerDepartureRecord record,
        CancellationToken cancellationToken = default)
    {
        var doc = new ManagerDotKhoiHanhDocument
        {
            Id = ObjectId.GenerateNewId(),
            TourId = ObjectId.Parse(record.TourId),
            MaDot = record.Code,
            NgayKhoiHanh = record.StartDateUtc,
            NgayKetThuc = record.EndDateUtc,
            SoChoToiDa = record.MaxCapacity,
            SoChoDaDat = 0, // Always initialized server-side; updated atomically by booking flow.
            GiaNguoiLon = record.AdultPrice,
            GiaTreEm = record.ChildPrice,
            GiaEmBe = record.InfantPrice,
            TrangThai = record.Status,
            NgayTao = record.CreatedAtUtc
        };

        await Departures.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return doc.Id.ToString();
    }

    public async Task<bool> UpdateAsync(
        string departureId,
        UpdateManagerDepartureRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return false;
        }

        // Atomic capacity guard: prevent reducing max capacity below current booked seats under concurrency.
        var filter = Builders<ManagerDotKhoiHanhDocument>.Filter.And(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.Id, depOid),
            Builders<ManagerDotKhoiHanhDocument>.Filter.Lte(x => x.SoChoDaDat, record.MaxCapacity));

        var update = Builders<ManagerDotKhoiHanhDocument>.Update
            .Set(x => x.NgayKhoiHanh, record.StartDateUtc)
            .Set(x => x.NgayKetThuc, record.EndDateUtc)
            .Set(x => x.SoChoToiDa, record.MaxCapacity)
            .Set(x => x.GiaNguoiLon, record.AdultPrice)
            .Set(x => x.GiaTreEm, record.ChildPrice)
            .Set(x => x.GiaEmBe, record.InfantPrice);

        var result = await Departures.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.MatchedCount == 1;
    }

    public async Task<bool> TryTransitionStatusAsync(
        string departureId,
        string expectedStatus,
        string targetStatus,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return false;
        }

        var filter = Builders<ManagerDotKhoiHanhDocument>.Filter.And(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.Id, depOid),
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.TrangThai, expectedStatus));

        var update = Builders<ManagerDotKhoiHanhDocument>.Update.Set(x => x.TrangThai, targetStatus);
        var result = await Departures.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    public async Task<bool> ReplaceItineraryAsync(
        string departureId,
        IReadOnlyList<ManagerItineraryItemInput> items,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return false;
        }

        await Itineraries.DeleteManyAsync(
            Builders<ManagerLichTrinhDocument>.Filter.Eq(x => x.DotKhoiHanhId, depOid),
            cancellationToken);

        if (items.Count == 0)
        {
            return true;
        }

        var docs = items.Select(i => new ManagerLichTrinhDocument
        {
            Id = ObjectId.GenerateNewId(),
            DotKhoiHanhId = depOid,
            NgayThu = i.DayNumber,
            TieuDe = i.Title,
            NoiDung = i.Content,
            DiaDiemId = ObjectId.TryParse(i.PlaceId, out var placeOid) ? placeOid : null,
            GioBatDau = i.StartTime,
            GioKetThuc = i.EndTime,
            ThuTu = i.Order
        }).ToList();

        await Itineraries.InsertManyAsync(docs, cancellationToken: cancellationToken);
        return true;
    }

    public async Task<ManagerGuideAssignmentResult> AssignGuideAsync(
        AssignDepartureGuideRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(record.DepartureId, out var depOid))
        {
            return new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.DepartureNotFound);
        }

        if (!ObjectId.TryParse(record.StaffProfileId, out var staffOid))
        {
            return new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.StaffNotFound);
        }

        var depExists = await Departures.CountDocumentsAsync(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.Id, depOid),
            cancellationToken: cancellationToken) > 0;
        if (!depExists)
        {
            return new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.DepartureNotFound);
        }

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.And(
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, staffOid),
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.StaffStatusActive)))
            .FirstOrDefaultAsync(cancellationToken);
        if (staff is null)
        {
            return new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.StaffNotFound);
        }

        var duplicateExists = await GuideAssignments.CountDocumentsAsync(
            Builders<ManagerPhanCongHdvDocument>.Filter.And(
                Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, depOid),
                Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.NhanSuId, staffOid),
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses)),
            cancellationToken: cancellationToken) > 0;
        if (duplicateExists)
        {
            return new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.GuideAlreadyAssigned);
        }

        var doc = new ManagerPhanCongHdvDocument
        {
            Id = ObjectId.GenerateNewId(),
            DotKhoiHanhId = depOid,
            NhanSuId = staffOid,
            VaiTro = record.Role,
            NgayPhanCong = record.AssignedAtUtc,
            TrangThai = ManagerRules.GuideAssignmentAssigned, // Matches GuideScheduleRules.ActiveAssignmentStatuses.
            GhiChu = record.Note
        };

        await GuideAssignments.InsertOneAsync(doc, cancellationToken: cancellationToken);

        return new ManagerGuideAssignmentResult(
            ManagerGuideAssignmentOutcome.Success,
            new ManagerDepartureGuideAssignmentDto(
                AssignmentId: doc.Id.ToString(),
                StaffProfileId: staff.Id.ToString(),
                StaffCode: staff.MaNhanSu,
                StaffName: staff.HoTen,
                Role: doc.VaiTro,
                AssignedAtUtc: doc.NgayPhanCong,
                Status: doc.TrangThai,
                Note: doc.GhiChu));
    }

    public async Task<ManagerDepartureGuideAssignmentDto?> CancelGuideAssignmentAsync(
        string departureId,
        string assignmentId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid) ||
            !ObjectId.TryParse(assignmentId, out var assignOid))
        {
            return null;
        }

        var filter = Builders<ManagerPhanCongHdvDocument>.Filter.And(
            Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.Id, assignOid),
            Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, depOid),
            Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses));

        var updated = await GuideAssignments.FindOneAndUpdateAsync(
            filter,
            Builders<ManagerPhanCongHdvDocument>.Update.Set(x => x.TrangThai, ManagerRules.GuideAssignmentCancelled),
            new FindOneAndUpdateOptions<ManagerPhanCongHdvDocument> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        if (updated is null)
        {
            return null;
        }

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, updated.NhanSuId))
            .FirstOrDefaultAsync(cancellationToken);

        return new ManagerDepartureGuideAssignmentDto(
            AssignmentId: updated.Id.ToString(),
            StaffProfileId: updated.NhanSuId.ToString(),
            StaffCode: staff?.MaNhanSu ?? string.Empty,
            StaffName: staff?.HoTen ?? string.Empty,
            Role: updated.VaiTro,
            AssignedAtUtc: updated.NgayPhanCong,
            Status: updated.TrangThai,
            Note: updated.GhiChu);
    }

    private async Task<IReadOnlyList<ManagerDepartureSummaryDto>> HydrateSummariesAsync(
        IReadOnlyList<ManagerDotKhoiHanhDocument> docs,
        CancellationToken cancellationToken)
    {
        var tourIds = docs.Select(d => d.TourId).Distinct().ToList();
        var depIds = docs.Select(d => d.Id).ToList();

        var tours = await Tours.Find(Builders<ManagerTourDocument>.Filter.In(x => x.Id, tourIds))
            .ToListAsync(cancellationToken);
        var tourMap = tours.ToDictionary(t => t.Id);

        var banIds = tours.Select(t => t.BanId).Distinct().ToList();
        var bans = banIds.Count > 0
            ? await Bans.Find(Builders<ManagerBanDocument>.Filter.In(x => x.Id, banIds))
                .ToListAsync(cancellationToken)
            : [];
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        var guideCounts = await GuideAssignments.Aggregate()
            .Match(Builders<ManagerPhanCongHdvDocument>.Filter.And(
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.DotKhoiHanhId, depIds),
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses)))
            .Group(x => x.DotKhoiHanhId, g => new { DepartureId = g.Key, Count = (long)g.Count() })
            .ToListAsync(cancellationToken);
        var guideCountMap = guideCounts.ToDictionary(x => x.DepartureId, x => x.Count);

        return docs.Select(d =>
        {
            tourMap.TryGetValue(d.TourId, out var tour);
            return new ManagerDepartureSummaryDto(
                DepartureId: d.Id.ToString(),
                Code: d.MaDot,
                TourId: d.TourId.ToString(),
                TourCode: tour?.MaTour ?? string.Empty,
                TourName: tour?.TenTour ?? string.Empty,
                DepartmentId: tour?.BanId.ToString() ?? string.Empty,
                DepartmentName: tour is not null ? banMap.GetValueOrDefault(tour.BanId) ?? string.Empty : string.Empty,
                StartDateUtc: d.NgayKhoiHanh,
                EndDateUtc: d.NgayKetThuc,
                MaxCapacity: d.SoChoToiDa,
                BookedSeats: d.SoChoDaDat,
                AvailableSeats: Math.Max(0, d.SoChoToiDa - d.SoChoDaDat),
                AdultPrice: d.GiaNguoiLon,
                ChildPrice: d.GiaTreEm,
                InfantPrice: d.GiaEmBe,
                Status: d.TrangThai,
                CreatedAtUtc: d.NgayTao,
                ActiveGuideCount: guideCountMap.GetValueOrDefault(d.Id));
        }).ToList();
    }

    private static PagedResult<ManagerDepartureSummaryDto> EmptyPage(int page, int pageSize) =>
        new(Array.Empty<ManagerDepartureSummaryDto>(), 0, page, pageSize);
}

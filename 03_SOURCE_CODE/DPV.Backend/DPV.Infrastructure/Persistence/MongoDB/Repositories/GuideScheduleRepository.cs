using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class GuideScheduleRepository : IGuideScheduleRepository
{
    private readonly MongoDbContext _context;

    public GuideScheduleRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<GuidePhanCongHdvDocument> PhanCongHdv =>
        _context.Database.GetCollection<GuidePhanCongHdvDocument>(MongoCollectionNames.PhanCongHdv);

    private IMongoCollection<GuideDotKhoiHanhDocument> DotKhoiHanh =>
        _context.Database.GetCollection<GuideDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<GuideTourDocument> Tour =>
        _context.Database.GetCollection<GuideTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<GuideLoaiTourDocument> LoaiTour =>
        _context.Database.GetCollection<GuideLoaiTourDocument>(MongoCollectionNames.LoaiTour);

    private IMongoCollection<GuideTourDiaDiemDocument> TourDiaDiem =>
        _context.Database.GetCollection<GuideTourDiaDiemDocument>(MongoCollectionNames.TourDiaDiem);

    private IMongoCollection<GuideLichTrinhDocument> LichTrinh =>
        _context.Database.GetCollection<GuideLichTrinhDocument>(MongoCollectionNames.LichTrinh);

    private IMongoCollection<GuideDiaDiemDocument> DiaDiem =>
        _context.Database.GetCollection<GuideDiaDiemDocument>(MongoCollectionNames.DiaDiem);

    private IMongoCollection<GuideTinhThanhDocument> TinhThanh =>
        _context.Database.GetCollection<GuideTinhThanhDocument>(MongoCollectionNames.TinhThanh);

    private IMongoCollection<GuideBanDocument> Ban =>
        _context.Database.GetCollection<GuideBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<GuidePhanCongBanDocument> PhanCongBan =>
        _context.Database.GetCollection<GuidePhanCongBanDocument>(MongoCollectionNames.PhanCongBan);

    private IMongoCollection<GuideBookingDocument> Booking =>
        _context.Database.GetCollection<GuideBookingDocument>(MongoCollectionNames.Booking);

    private IMongoCollection<GuideHanhKhachDocument> HanhKhach =>
        _context.Database.GetCollection<GuideHanhKhachDocument>(MongoCollectionNames.HanhKhach);

    private IMongoCollection<GuideTienTrinhTourDocument> TienTrinhTour =>
        _context.Database.GetCollection<GuideTienTrinhTourDocument>(MongoCollectionNames.TienTrinhTour);

    public async Task<GuideStaffProfileSummaryDto?> GetGuideProfileByAccountIdAsync(
        string accountId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return null;
        }

        var filter = Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid);
        var staffDoc = await FindFirstOrDefaultAsync(_context.HoSoNhanSu, filter, cancellationToken);

        return staffDoc is null
            ? null
            : new GuideStaffProfileSummaryDto(
                StaffProfileId: staffDoc.Id.ToString(),
                StaffCode: staffDoc.MaNhanSu,
                FullName: staffDoc.HoTen,
                Status: staffDoc.TrangThai);
    }

    public async Task<PagedResult<GuideAssignedDepartureItemDto>> GetAssignedDeparturesAsync(
        GuideScheduleQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        if (!ObjectId.TryParse(criteria.StaffProfileId, out var staffOid) ||
            criteria.AllowedDepartureStatuses.Count == 0)
        {
            return EmptyPaged<GuideAssignedDepartureItemDto>(criteria.Page, criteria.PageSize);
        }

        var assignmentFilters = new List<FilterDefinition<GuidePhanCongHdvDocument>>
        {
            Builders<GuidePhanCongHdvDocument>.Filter.Eq(x => x.NhanSuId, staffOid),
            Builders<GuidePhanCongHdvDocument>.Filter.In(x => x.TrangThai, GuideScheduleRules.ActiveAssignmentStatuses)
        };

        if (!string.IsNullOrWhiteSpace(criteria.GuideRole))
        {
            assignmentFilters.Add(Builders<GuidePhanCongHdvDocument>.Filter.Eq(x => x.VaiTro, criteria.GuideRole));
        }

        var rawAssignments = await FindListAsync(
            PhanCongHdv,
            Builders<GuidePhanCongHdvDocument>.Filter.And(assignmentFilters),
            cancellationToken);

        if (rawAssignments.Count == 0)
        {
            return EmptyPaged<GuideAssignedDepartureItemDto>(criteria.Page, criteria.PageSize);
        }

        var assignmentByDepartureId = rawAssignments
            .GroupBy(a => a.DotKhoiHanhId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(x => x.NgayPhanCong).ThenByDescending(x => x.Id).First());

        var departureIds = assignmentByDepartureId.Keys.ToList();
        var depFilters = new List<FilterDefinition<GuideDotKhoiHanhDocument>>
        {
            Builders<GuideDotKhoiHanhDocument>.Filter.In(x => x.Id, departureIds),
            Builders<GuideDotKhoiHanhDocument>.Filter.In(x => x.TrangThai, criteria.AllowedDepartureStatuses)
        };

        if (criteria.FromDateUtc.HasValue)
        {
            depFilters.Add(Builders<GuideDotKhoiHanhDocument>.Filter.Gte(x => x.NgayKetThuc, criteria.FromDateUtc.Value));
        }

        if (criteria.ToDateUtc.HasValue)
        {
            depFilters.Add(Builders<GuideDotKhoiHanhDocument>.Filter.Lte(x => x.NgayKhoiHanh, criteria.ToDateUtc.Value));
        }

        var departureDocs = await FindProjectedListAsync(
            DotKhoiHanh,
            Builders<GuideDotKhoiHanhDocument>.Filter.And(depFilters),
            d => new GuideDotKhoiHanhDocument
            {
                Id = d.Id,
                TourId = d.TourId,
                MaDot = d.MaDot,
                NgayKhoiHanh = d.NgayKhoiHanh,
                NgayKetThuc = d.NgayKetThuc,
                SoChoToiDa = d.SoChoToiDa,
                SoChoDaDat = d.SoChoDaDat,
                TrangThai = d.TrangThai
            },
            cancellationToken);

        if (departureDocs.Count == 0)
        {
            return EmptyPaged<GuideAssignedDepartureItemDto>(criteria.Page, criteria.PageSize);
        }

        var tourIds = departureDocs.Select(d => d.TourId).Distinct().ToList();
        var tourDocs = await FindProjectedListAsync(
            Tour,
            Builders<GuideTourDocument>.Filter.In(x => x.Id, tourIds),
            t => new GuideTourDocument
            {
                Id = t.Id,
                MaTour = t.MaTour,
                TenTour = t.TenTour,
                MoTaNgan = t.MoTaNgan,
                MoTa = t.MoTa,
                SoNgay = t.SoNgay,
                SoDem = t.SoDem,
                LoaiTourId = t.LoaiTourId,
                BanId = t.BanId,
                TrangThai = t.TrangThai
            },
            cancellationToken);

        var tourMap = tourDocs.ToDictionary(t => t.Id);

        var tourTypeIds = tourDocs.Select(t => t.LoaiTourId).Distinct().ToList();
        var tourTypes = tourTypeIds.Count == 0
            ? []
            : await FindListAsync(LoaiTour, Builders<GuideLoaiTourDocument>.Filter.In(x => x.Id, tourTypeIds), cancellationToken);
        var tourTypeMap = tourTypes.ToDictionary(lt => lt.Id, lt => lt.TenLoaiTour);

        var banIds = tourDocs.Select(t => t.BanId).Distinct().ToList();
        var bans = banIds.Count == 0
            ? []
            : await FindListAsync(Ban, Builders<GuideBanDocument>.Filter.In(x => x.Id, banIds), cancellationToken);
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        IEnumerable<GuideAssignedDepartureItemDto> itemsQuery = departureDocs
            .Where(d => tourMap.ContainsKey(d.TourId))
            .Select(d =>
            {
                var tour = tourMap[d.TourId];
                var assignment = assignmentByDepartureId[d.Id];
                tourTypeMap.TryGetValue(tour.LoaiTourId, out var tourTypeName);
                banMap.TryGetValue(tour.BanId, out var banName);

                return new GuideAssignedDepartureItemDto(
                    DepartureId: d.Id.ToString(),
                    DepartureCode: d.MaDot,
                    TourId: tour.Id.ToString(),
                    TourCode: tour.MaTour,
                    TourName: tour.TenTour,
                    TourTypeName: tourTypeName,
                    DepartmentName: banName,
                    DurationDays: tour.SoNgay,
                    DurationNights: tour.SoDem,
                    StartDateUtc: d.NgayKhoiHanh,
                    EndDateUtc: d.NgayKetThuc,
                    DepartureStatus: d.TrangThai,
                    MaxCapacity: d.SoChoToiDa,
                    BookedCount: d.SoChoDaDat,
                    AssignmentId: assignment.Id.ToString(),
                    GuideRole: assignment.VaiTro,
                    AssignmentStatus: assignment.TrangThai,
                    AssignedAtUtc: assignment.NgayPhanCong,
                    AssignmentNote: assignment.GhiChu);
            });

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var term = criteria.Search.Trim();
            itemsQuery = itemsQuery.Where(item =>
                item.DepartureCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.TourCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.TourName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var completedOnly = criteria.AllowedDepartureStatuses.Count == 1 &&
                            string.Equals(
                                criteria.AllowedDepartureStatuses[0],
                                GuideScheduleRules.DepartureStatusCompleted,
                                StringComparison.Ordinal);

        var ordered = completedOnly
            ? itemsQuery.OrderByDescending(i => i.StartDateUtc).ThenBy(i => i.DepartureCode, StringComparer.Ordinal).ToList()
            : itemsQuery.OrderBy(i => i.StartDateUtc).ThenBy(i => i.DepartureCode, StringComparer.Ordinal).ToList();

        var totalCount = ordered.Count;
        var pagedItems = ordered
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToList();

        return new PagedResult<GuideAssignedDepartureItemDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: criteria.Page,
            PageSize: criteria.PageSize);
    }

    public async Task<GuideDepartureDetailLookupResult> GetAssignedDepartureDetailAsync(
        string departureId,
        string staffProfileId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var departureOid) ||
            !ObjectId.TryParse(staffProfileId, out var staffOid))
        {
            return new GuideDepartureDetailLookupResult(false, false, null);
        }

        var departureDoc = await FindFirstOrDefaultProjectedAsync(
            DotKhoiHanh,
            Builders<GuideDotKhoiHanhDocument>.Filter.Eq(x => x.Id, departureOid),
            d => new GuideDotKhoiHanhDocument
            {
                Id = d.Id,
                TourId = d.TourId,
                MaDot = d.MaDot,
                NgayKhoiHanh = d.NgayKhoiHanh,
                NgayKetThuc = d.NgayKetThuc,
                SoChoToiDa = d.SoChoToiDa,
                SoChoDaDat = d.SoChoDaDat,
                TrangThai = d.TrangThai
            },
            cancellationToken);

        if (departureDoc is null)
        {
            return new GuideDepartureDetailLookupResult(false, false, null);
        }

        if (!GuideScheduleRules.IsVisibleDepartureStatus(departureDoc.TrangThai))
        {
            return new GuideDepartureDetailLookupResult(true, false, null);
        }

        var activeAssignments = await FindListAsync(
            PhanCongHdv,
            Builders<GuidePhanCongHdvDocument>.Filter.And(
                Builders<GuidePhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, departureOid),
                Builders<GuidePhanCongHdvDocument>.Filter.In(x => x.TrangThai, GuideScheduleRules.ActiveAssignmentStatuses)),
            cancellationToken);

        var myAssignmentDoc = activeAssignments
            .Where(a => a.NhanSuId == staffOid)
            .OrderByDescending(a => a.NgayPhanCong)
            .ThenByDescending(a => a.Id)
            .FirstOrDefault();

        if (myAssignmentDoc is null)
        {
            return new GuideDepartureDetailLookupResult(true, false, null);
        }

        var tourDoc = await FindFirstOrDefaultProjectedAsync(
            Tour,
            Builders<GuideTourDocument>.Filter.Eq(x => x.Id, departureDoc.TourId),
            t => new GuideTourDocument
            {
                Id = t.Id,
                MaTour = t.MaTour,
                TenTour = t.TenTour,
                MoTaNgan = t.MoTaNgan,
                MoTa = t.MoTa,
                SoNgay = t.SoNgay,
                SoDem = t.SoDem,
                LoaiTourId = t.LoaiTourId,
                BanId = t.BanId,
                TrangThai = t.TrangThai
            },
            cancellationToken);

        if (tourDoc is null)
        {
            return new GuideDepartureDetailLookupResult(false, false, null);
        }

        var tourTypeDoc = await FindFirstOrDefaultAsync(
            LoaiTour,
            Builders<GuideLoaiTourDocument>.Filter.Eq(x => x.Id, tourDoc.LoaiTourId),
            cancellationToken);

        var banDoc = await FindFirstOrDefaultAsync(
            Ban,
            Builders<GuideBanDocument>.Filter.Eq(x => x.Id, tourDoc.BanId),
            cancellationToken);

        var nowUtc = DateTime.UtcNow;
        var deptLeaderAssignments = await FindListAsync(
            PhanCongBan,
            Builders<GuidePhanCongBanDocument>.Filter.And(
                Builders<GuidePhanCongBanDocument>.Filter.Eq(x => x.BanId, tourDoc.BanId),
                Builders<GuidePhanCongBanDocument>.Filter.Eq(x => x.ViTriTrongBan, GuideScheduleRules.DepartmentLeaderPosition),
                Builders<GuidePhanCongBanDocument>.Filter.Eq(x => x.TrangThai, GuideScheduleRules.ActiveDepartmentMemberStatus),
                Builders<GuidePhanCongBanDocument>.Filter.Or(
                    Builders<GuidePhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<GuidePhanCongBanDocument>.Filter.Gt(x => x.NgayKetThuc, nowUtc))),
            cancellationToken);

        var itineraryDocs = await FindListAsync(
            LichTrinh,
            Builders<GuideLichTrinhDocument>.Filter.Eq(x => x.DotKhoiHanhId, departureOid),
            cancellationToken);

        var tourPlaceDocs = await FindListAsync(
            TourDiaDiem,
            Builders<GuideTourDiaDiemDocument>.Filter.Eq(x => x.TourId, tourDoc.Id),
            cancellationToken);

        var progressNoteDocs = await FindListAsync(
            TienTrinhTour,
            Builders<GuideTienTrinhTourDocument>.Filter.Eq(x => x.DotKhoiHanhId, departureOid),
            cancellationToken);

        var staffIdsToLoad = activeAssignments.Select(a => a.NhanSuId)
            .Concat(deptLeaderAssignments.Select(d => d.NhanSuId))
            .Concat(progressNoteDocs.Select(p => p.NhanSuId))
            .Distinct()
            .ToList();

        var staffDocs = staffIdsToLoad.Count == 0
            ? []
            : await FindListAsync(
                _context.HoSoNhanSu,
                Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, staffIdsToLoad),
                cancellationToken);
        var staffMap = staffDocs.ToDictionary(s => s.Id);

        var placeIdsToLoad = itineraryDocs
            .Where(i => i.DiaDiemId.HasValue)
            .Select(i => i.DiaDiemId!.Value)
            .Concat(tourPlaceDocs.Select(tp => tp.DiaDiemId))
            .Distinct()
            .ToList();

        var placeDocs = placeIdsToLoad.Count == 0
            ? []
            : await FindListAsync(
                DiaDiem,
                Builders<GuideDiaDiemDocument>.Filter.In(x => x.Id, placeIdsToLoad),
                cancellationToken);
        var placeMap = placeDocs.ToDictionary(p => p.Id);

        var provinceIds = placeDocs.Select(p => p.TinhThanhId).Distinct().ToList();
        var provinceDocs = provinceIds.Count == 0
            ? []
            : await FindListAsync(
                TinhThanh,
                Builders<GuideTinhThanhDocument>.Filter.In(x => x.Id, provinceIds),
                cancellationToken);
        var provinceMap = provinceDocs.ToDictionary(pr => pr.Id, pr => pr.TenTinhThanh);

        var coGuides = activeAssignments
            .Where(a => a.NhanSuId != staffOid)
            .GroupBy(a => a.NhanSuId)
            .Select(g => g.OrderByDescending(x => x.NgayPhanCong).First())
            .Select(a =>
            {
                staffMap.TryGetValue(a.NhanSuId, out var staff);
                return staff is null
                    ? null
                    : new GuideCoGuideDto(
                        StaffCode: staff.MaNhanSu,
                        FullName: staff.HoTen,
                        GuideRole: a.VaiTro,
                        PhoneNumber: staff.SoDienThoai);
            })
            .Where(x => x is not null)
            .Select(x => x!)
            .OrderBy(x => x.GuideRole, StringComparer.Ordinal)
            .ThenBy(x => x.FullName, StringComparer.Ordinal)
            .ToList();

        var departmentContacts = deptLeaderAssignments
            .Select(d =>
            {
                staffMap.TryGetValue(d.NhanSuId, out var staff);
                return staff is null
                    ? null
                    : new GuideDepartmentContactDto(
                        RoleLabel: banDoc is not null ? $"Trưởng ban ({banDoc.TenBan})" : "Trưởng ban phụ trách",
                        FullName: staff.HoTen,
                        PhoneNumber: staff.SoDienThoai);
            })
            .Where(x => x is not null)
            .Select(x => x!)
            .ToList();

        var itinerary = itineraryDocs
            .OrderBy(i => i.NgayThu)
            .ThenBy(i => i.ThuTu)
            .Select(i =>
            {
                GuideDiaDiemDocument? place = null;
                string? provinceName = null;
                if (i.DiaDiemId.HasValue && placeMap.TryGetValue(i.DiaDiemId.Value, out place))
                {
                    provinceMap.TryGetValue(place.TinhThanhId, out provinceName);
                }

                return new GuideItineraryItemDto(
                    ItineraryId: i.Id.ToString(),
                    DayNumber: i.NgayThu,
                    Order: i.ThuTu,
                    Title: i.TieuDe,
                    Content: i.NoiDung,
                    StartTime: i.GioBatDau,
                    EndTime: i.GioKetThuc,
                    PlaceName: place?.TenDiaDiem,
                    PlaceAddress: place?.DiaChi,
                    ProvinceName: provinceName);
            })
            .ToList();

        var tourPlaces = tourPlaceDocs
            .OrderBy(tp => tp.ThuTu)
            .Select(tp =>
            {
                placeMap.TryGetValue(tp.DiaDiemId, out var place);
                string? provinceName = null;
                if (place is not null)
                {
                    provinceMap.TryGetValue(place.TinhThanhId, out provinceName);
                }

                return new GuideTourPlaceDto(
                    Order: tp.ThuTu,
                    PlaceName: place?.TenDiaDiem ?? "Điểm tham quan",
                    ProvinceName: provinceName,
                    Note: tp.GhiChu);
            })
            .ToList();

        var operationalNotes = progressNoteDocs
            .OrderByDescending(n => n.ThoiGianCapNhat)
            .Select(n =>
            {
                staffMap.TryGetValue(n.NhanSuId, out var author);
                return new GuideOperationalNoteDto(
                    NoteId: n.Id.ToString(),
                    AuthorName: author?.HoTen ?? "Nhân sự điều hành",
                    ItineraryId: n.LichTrinhId?.ToString(),
                    Content: n.NoiDung,
                    UpdatedAtUtc: n.ThoiGianCapNhat);
            })
            .ToList();

        var detail = new GuideDepartureDetailDto(
            DepartureId: departureDoc.Id.ToString(),
            DepartureCode: departureDoc.MaDot,
            DepartureStatus: departureDoc.TrangThai,
            StartDateUtc: departureDoc.NgayKhoiHanh,
            EndDateUtc: departureDoc.NgayKetThuc,
            MaxCapacity: departureDoc.SoChoToiDa,
            BookedCount: departureDoc.SoChoDaDat,
            TourId: tourDoc.Id.ToString(),
            TourCode: tourDoc.MaTour,
            TourName: tourDoc.TenTour,
            TourTypeName: tourTypeDoc?.TenLoaiTour,
            ShortDescription: tourDoc.MoTaNgan,
            Description: tourDoc.MoTa,
            DurationDays: tourDoc.SoNgay,
            DurationNights: tourDoc.SoDem,
            DepartmentName: banDoc?.TenBan,
            MyAssignment: new GuideMyAssignmentDto(
                AssignmentId: myAssignmentDoc.Id.ToString(),
                GuideRole: myAssignmentDoc.VaiTro,
                AssignmentStatus: myAssignmentDoc.TrangThai,
                AssignedAtUtc: myAssignmentDoc.NgayPhanCong,
                Note: myAssignmentDoc.GhiChu),
            CoGuides: coGuides,
            DepartmentContacts: departmentContacts,
            Itinerary: itinerary,
            TourPlaces: tourPlaces,
            OperationalNotes: operationalNotes);

        return new GuideDepartureDetailLookupResult(true, true, detail);
    }

    public async Task<GuideDeparturePassengersLookupResult> GetAssignedDeparturePassengersAsync(
        GuidePassengerQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        if (!ObjectId.TryParse(criteria.DepartureId, out var departureOid) ||
            !ObjectId.TryParse(criteria.StaffProfileId, out var staffOid))
        {
            return new GuideDeparturePassengersLookupResult(false, false, null);
        }

        var departureDoc = await FindFirstOrDefaultProjectedAsync(
            DotKhoiHanh,
            Builders<GuideDotKhoiHanhDocument>.Filter.Eq(x => x.Id, departureOid),
            d => new GuideDotKhoiHanhDocument
            {
                Id = d.Id,
                TourId = d.TourId,
                MaDot = d.MaDot,
                NgayKhoiHanh = d.NgayKhoiHanh,
                NgayKetThuc = d.NgayKetThuc,
                SoChoToiDa = d.SoChoToiDa,
                SoChoDaDat = d.SoChoDaDat,
                TrangThai = d.TrangThai
            },
            cancellationToken);

        if (departureDoc is null)
        {
            return new GuideDeparturePassengersLookupResult(false, false, null);
        }

        if (!GuideScheduleRules.IsVisibleDepartureStatus(departureDoc.TrangThai))
        {
            return new GuideDeparturePassengersLookupResult(true, false, null);
        }

        var myAssignment = await FindFirstOrDefaultAsync(
            PhanCongHdv,
            Builders<GuidePhanCongHdvDocument>.Filter.And(
                Builders<GuidePhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, departureOid),
                Builders<GuidePhanCongHdvDocument>.Filter.Eq(x => x.NhanSuId, staffOid),
                Builders<GuidePhanCongHdvDocument>.Filter.In(x => x.TrangThai, GuideScheduleRules.ActiveAssignmentStatuses)),
            cancellationToken);

        if (myAssignment is null)
        {
            return new GuideDeparturePassengersLookupResult(true, false, null);
        }

        var tourDoc = await FindFirstOrDefaultProjectedAsync(
            Tour,
            Builders<GuideTourDocument>.Filter.Eq(x => x.Id, departureDoc.TourId),
            t => new GuideTourDocument
            {
                Id = t.Id,
                TenTour = t.TenTour
            },
            cancellationToken);

        // Strictly project only non-financial BOOKING metadata for confirmed bookings.
        var bookingDocs = await FindProjectedListAsync(
            Booking,
            Builders<GuideBookingDocument>.Filter.And(
                Builders<GuideBookingDocument>.Filter.Eq(x => x.DotKhoiHanhId, departureOid),
                Builders<GuideBookingDocument>.Filter.In(x => x.TrangThai, GuideScheduleRules.EligibleManifestBookingStatuses)),
            b => new GuideBookingDocument
            {
                Id = b.Id,
                MaBooking = b.MaBooking,
                DotKhoiHanhId = b.DotKhoiHanhId,
                TrangThai = b.TrangThai
            },
            cancellationToken);

        var bookingMap = bookingDocs.ToDictionary(b => b.Id, b => b.MaBooking);
        var bookingIds = bookingDocs.Select(b => b.Id).ToList();

        // Strictly project only minimal passenger manifest fields (never ngay_sinh or personal email).
        var passengerDocs = bookingIds.Count == 0
            ? []
            : await FindProjectedListAsync(
                HanhKhach,
                Builders<GuideHanhKhachDocument>.Filter.In(x => x.BookingId, bookingIds),
                p => new GuideHanhKhachDocument
                {
                    Id = p.Id,
                    BookingId = p.BookingId,
                    HoTen = p.HoTen,
                    GioiTinh = p.GioiTinh,
                    LoaiHanhKhach = p.LoaiHanhKhach,
                    SoGiayTo = p.SoGiayTo,
                    QuocTich = p.QuocTich,
                    SoDienThoai = p.SoDienThoai,
                    LaNguoiLienHe = p.LaNguoiLienHe,
                    GhiChu = p.GhiChu
                },
                cancellationToken);

        var mapped = passengerDocs
            .Select(p =>
            {
                bookingMap.TryGetValue(p.BookingId, out var bookingCode);
                return new GuidePassengerItemDto(
                    PassengerId: p.Id.ToString(),
                    BookingCode: bookingCode ?? string.Empty,
                    FullName: p.HoTen,
                    PassengerType: p.LoaiHanhKhach,
                    Gender: p.GioiTinh,
                    Nationality: p.QuocTich,
                    IsContactPerson: p.LaNguoiLienHe,
                    ContactPhone: p.LaNguoiLienHe ? p.SoDienThoai : null,
                    MaskedDocumentNumber: GuideScheduleRules.MaskDocumentNumber(p.SoGiayTo),
                    SpecialNote: p.GhiChu);
            })
            .OrderBy(p => p.BookingCode, StringComparer.Ordinal)
            .ThenByDescending(p => p.IsContactPerson)
            .ThenBy(p => p.FullName, StringComparer.Ordinal)
            .ToList();

        var totalEligiblePassengers = mapped.Count;

        IEnumerable<GuidePassengerItemDto> filtered = mapped;

        if (!string.IsNullOrWhiteSpace(criteria.PassengerType))
        {
            filtered = filtered.Where(p =>
                string.Equals(p.PassengerType.Trim(), criteria.PassengerType, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var term = criteria.Search.Trim();
            filtered = filtered.Where(p =>
                p.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.BookingCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(p.SpecialNote) &&
                 p.SpecialNote.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        var filteredList = filtered.ToList();
        var pagedItems = filteredList
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToList();

        var header = new GuideDeparturePassengersHeaderDto(
            DepartureId: departureDoc.Id.ToString(),
            DepartureCode: departureDoc.MaDot,
            TourName: tourDoc?.TenTour ?? departureDoc.MaDot,
            StartDateUtc: departureDoc.NgayKhoiHanh,
            EndDateUtc: departureDoc.NgayKetThuc,
            TotalConfirmedBookings: bookingDocs.Count,
            TotalPassengers: totalEligiblePassengers);

        return new GuideDeparturePassengersLookupResult(
            DepartureExists: true,
            IsAssigned: true,
            Result: new GuideDeparturePassengersDto(
                Departure: header,
                Passengers: new PagedResult<GuidePassengerItemDto>(
                    Items: pagedItems,
                    TotalCount: filteredList.Count,
                    Page: criteria.Page,
                    PageSize: criteria.PageSize)));
    }

    private static PagedResult<T> EmptyPaged<T>(int page, int pageSize) =>
        new(Array.Empty<T>(), 0, page, pageSize);

    private static async Task<T?> FindFirstOrDefaultAsync<T>(
        IMongoCollection<T> collection,
        FilterDefinition<T> filter,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        var find = session is not null
            ? collection.Find(session, filter)
            : collection.Find(filter);
        return await find.FirstOrDefaultAsync(cancellationToken);
    }

    private static async Task<List<T>> FindListAsync<T>(
        IMongoCollection<T> collection,
        FilterDefinition<T> filter,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        var find = session is not null
            ? collection.Find(session, filter)
            : collection.Find(filter);
        return await find.ToListAsync(cancellationToken);
    }

    private static async Task<TProjection?> FindFirstOrDefaultProjectedAsync<TDocument, TProjection>(
        IMongoCollection<TDocument> collection,
        FilterDefinition<TDocument> filter,
        System.Linq.Expressions.Expression<Func<TDocument, TProjection>> projection,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        var find = session is not null
            ? collection.Find(session, filter)
            : collection.Find(filter);
        return await find.Project(projection).FirstOrDefaultAsync(cancellationToken);
    }

    private static async Task<List<TProjection>> FindProjectedListAsync<TDocument, TProjection>(
        IMongoCollection<TDocument> collection,
        FilterDefinition<TDocument> filter,
        System.Linq.Expressions.Expression<Func<TDocument, TProjection>> projection,
        CancellationToken cancellationToken)
    {
        var session = MongoTransactionContext.CurrentSession;
        var find = session is not null
            ? collection.Find(session, filter)
            : collection.Find(filter);
        return await find.Project(projection).ToListAsync(cancellationToken);
    }
}

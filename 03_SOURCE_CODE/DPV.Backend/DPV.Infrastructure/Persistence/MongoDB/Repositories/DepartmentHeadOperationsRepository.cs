using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class DepartmentHeadOperationsRepository : IDepartmentHeadOperationsRepository
{
    private static readonly string[] ExcludedBookingStatuses = ["DA_HUY", "HET_HAN"];

    private readonly MongoDbContext _context;

    public DepartmentHeadOperationsRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<ManagerTourDocument> Tours =>
        _context.Database.GetCollection<ManagerTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<ManagerDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<ManagerDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<CustomerBookingV2Document> Bookings =>
        _context.Database.GetCollection<CustomerBookingV2Document>(MongoCollectionNames.Booking);

    private IMongoCollection<CustomerHanhKhachV2Document> Passengers =>
        _context.Database.GetCollection<CustomerHanhKhachV2Document>(MongoCollectionNames.HanhKhach);

    private IMongoCollection<ManagerBanDocument> Bans =>
        _context.Database.GetCollection<ManagerBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<ManagerPhanCongBanDocument> DepartmentAssignments =>
        _context.Database.GetCollection<ManagerPhanCongBanDocument>(MongoCollectionNames.PhanCongBan);

    private IMongoCollection<ManagerPhanCongHdvDocument> GuideAssignments =>
        _context.Database.GetCollection<ManagerPhanCongHdvDocument>(MongoCollectionNames.PhanCongHdv);

    private IMongoCollection<ManagerLoaiTourDocument> TourTypes =>
        _context.Database.GetCollection<ManagerLoaiTourDocument>(MongoCollectionNames.LoaiTour);

    public async Task<DepartmentHeadAnalyticsDto> GetAnalyticsAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return EmptyAnalytics(utcNow);
        }

        var scopedTours = await Tours
            .Find(Builders<ManagerTourDocument>.Filter.In(x => x.BanId, banOids))
            .ToListAsync(cancellationToken);

        if (scopedTours.Count == 0)
        {
            return EmptyAnalytics(utcNow);
        }

        var tourMap = scopedTours.ToDictionary(t => t.Id);
        var scopedTourIds = scopedTours.Select(t => t.Id).ToList();

        var scopedDepartures = await Departures
            .Find(Builders<ManagerDotKhoiHanhDocument>.Filter.In(x => x.TourId, scopedTourIds))
            .ToListAsync(cancellationToken);

        if (scopedDepartures.Count == 0)
        {
            return EmptyAnalytics(utcNow);
        }

        var departureToTourMap = scopedDepartures.ToDictionary(d => d.Id, d => d.TourId);
        var departureIds = scopedDepartures.Select(d => d.Id).ToList();

        var bookingFilter = Builders<CustomerBookingV2Document>.Filter.And(
            Builders<CustomerBookingV2Document>.Filter.In(x => x.DotKhoiHanhId, departureIds),
            Builders<CustomerBookingV2Document>.Filter.Nin(x => x.TrangThai, ExcludedBookingStatuses));

        var validBookings = await Bookings.Find(bookingFilter).ToListAsync(cancellationToken);

        // Build last 6 months timeline (oldest -> newest)
        var currentMonthStart = new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var months = Enumerable.Range(0, 6)
            .Select(offset => currentMonthStart.AddMonths(offset - 5))
            .ToList();

        var monthlyBuckets = months.ToDictionary(
            m => (m.Year, m.Month),
            m => new { m.Year, m.Month, Label = $"T{m.Month}/{m.Year}", BookingCount = 0L, GuestCount = 0L, Revenue = 0m });

        var monthlyBookingCounts = new Dictionary<(int, int), long>();
        var monthlyGuestCounts = new Dictionary<(int, int), long>();
        var monthlyRevenues = new Dictionary<(int, int), decimal>();

        var tourBookingCounts = new Dictionary<ObjectId, long>();
        var tourGuestCounts = new Dictionary<ObjectId, long>();
        var tourRevenues = new Dictionary<ObjectId, decimal>();

        decimal totalRevenue = 0m;
        long totalBookings = validBookings.Count;
        long totalGuests = 0L;

        foreach (var booking in validBookings)
        {
            totalRevenue += booking.TongTien;
            totalGuests += booking.TongSoNguoi;

            var key = (booking.ThoiGianDat.Year, booking.ThoiGianDat.Month);
            if (monthlyBuckets.ContainsKey(key))
            {
                monthlyBookingCounts[key] = monthlyBookingCounts.GetValueOrDefault(key) + 1;
                monthlyGuestCounts[key] = monthlyGuestCounts.GetValueOrDefault(key) + booking.TongSoNguoi;
                monthlyRevenues[key] = monthlyRevenues.GetValueOrDefault(key) + booking.TongTien;
            }

            if (departureToTourMap.TryGetValue(booking.DotKhoiHanhId, out var tourId))
            {
                tourBookingCounts[tourId] = tourBookingCounts.GetValueOrDefault(tourId) + 1;
                tourGuestCounts[tourId] = tourGuestCounts.GetValueOrDefault(tourId) + booking.TongSoNguoi;
                tourRevenues[tourId] = tourRevenues.GetValueOrDefault(tourId) + booking.TongTien;
            }
        }

        var monthlyStats = months
            .Select(m =>
            {
                var k = (m.Year, m.Month);
                return new DepartmentMonthlyStatDto(
                    Year: m.Year,
                    Month: m.Month,
                    Label: $"T{m.Month}/{m.Year}",
                    BookingCount: monthlyBookingCounts.GetValueOrDefault(k),
                    GuestCount: monthlyGuestCounts.GetValueOrDefault(k),
                    Revenue: monthlyRevenues.GetValueOrDefault(k));
            })
            .ToList();

        var topTours = scopedTours
            .Select(t => new DepartmentTopTourStatDto(
                TourId: t.Id.ToString(),
                TourCode: t.MaTour,
                TourName: t.TenTour,
                BookingCount: tourBookingCounts.GetValueOrDefault(t.Id),
                GuestCount: tourGuestCounts.GetValueOrDefault(t.Id),
                Revenue: tourRevenues.GetValueOrDefault(t.Id)))
            .OrderByDescending(x => x.GuestCount)
            .ThenByDescending(x => x.BookingCount)
            .ThenByDescending(x => x.Revenue)
            .ThenBy(x => x.TourName, StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();

        return new DepartmentHeadAnalyticsDto(
            TotalRevenue: totalRevenue,
            TotalBookings: totalBookings,
            TotalGuests: totalGuests,
            MonthlyStats: monthlyStats,
            TopTours: topTours);
    }

    public async Task<DepartmentDeparturePassengersDetailDto?> GetDeparturePassengersInScopeAsync(
        string departureId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return null;
        }

        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return null;
        }

        var departure = await Departures
            .Find(Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.Id, depOid))
            .FirstOrDefaultAsync(cancellationToken);

        if (departure is null)
        {
            return null;
        }

        var tour = await Tours
            .Find(Builders<ManagerTourDocument>.Filter.And(
                Builders<ManagerTourDocument>.Filter.Eq(x => x.Id, departure.TourId),
                Builders<ManagerTourDocument>.Filter.In(x => x.BanId, banOids)))
            .FirstOrDefaultAsync(cancellationToken);

        if (tour is null)
        {
            return null;
        }

        var guideAssignments = await GuideAssignments
            .Find(Builders<ManagerPhanCongHdvDocument>.Filter.And(
                Builders<ManagerPhanCongHdvDocument>.Filter.Eq(x => x.DotKhoiHanhId, depOid),
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses)))
            .ToListAsync(cancellationToken);

        var guideStaffIds = guideAssignments.Select(g => g.NhanSuId).Distinct().ToList();
        var guideNames = guideStaffIds.Count == 0
            ? Array.Empty<string>()
            : (await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, guideStaffIds))
                .ToListAsync(cancellationToken))
                .Select(s => s.HoTen)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

        var bookings = await Bookings
            .Find(Builders<CustomerBookingV2Document>.Filter.And(
                Builders<CustomerBookingV2Document>.Filter.Eq(x => x.DotKhoiHanhId, depOid),
                Builders<CustomerBookingV2Document>.Filter.Nin(x => x.TrangThai, ExcludedBookingStatuses)))
            .SortByDescending(x => x.ThoiGianDat)
            .ToListAsync(cancellationToken);

        var bookingIds = bookings.Select(b => b.Id).ToList();
        var passengers = bookingIds.Count == 0
            ? new List<CustomerHanhKhachV2Document>()
            : await Passengers
                .Find(Builders<CustomerHanhKhachV2Document>.Filter.In(x => x.BookingId, bookingIds))
                .ToListAsync(cancellationToken);

        var passengersByBooking = passengers
            .GroupBy(p => p.BookingId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var bookingItems = new List<DepartmentDepartureBookingItemDto>(bookings.Count);
        int totalAdults = 0;
        int totalChildren = 0;
        int totalInfants = 0;
        decimal totalRevenue = 0m;

        foreach (var b in bookings)
        {
            totalAdults += b.SoNguoiLon;
            totalChildren += b.SoTreEm;
            totalInfants += b.SoEmBe;
            totalRevenue += b.TongTien;

            var bookingPassengers = passengersByBooking.GetValueOrDefault(b.Id) ?? [];
            var passengerItems = bookingPassengers.Select(p =>
            {
                var ticketPrice = p.LoaiHanhKhach switch
                {
                    "TRE_EM" => b.GiaTreEm ?? departure.GiaTreEm ?? 0m,
                    "EM_BE" => b.GiaEmBe ?? departure.GiaEmBe ?? 0m,
                    _ => b.GiaNguoiLon > 0 ? b.GiaNguoiLon : departure.GiaNguoiLon
                };

                return new DepartmentDeparturePassengerItemDto(
                    PassengerId: p.Id.ToString(),
                    FullName: p.HoTen,
                    PassengerType: p.LoaiHanhKhach,
                    Gender: p.GioiTinh,
                    BirthDateUtc: p.NgaySinh,
                    DocumentNumber: p.SoGiayTo,
                    Phone: p.SoDienThoai,
                    Email: p.Email,
                    IsContact: p.LaNguoiLienHe,
                    Note: p.GhiChu,
                    TicketPrice: ticketPrice);
            }).ToList();

            bookingItems.Add(new DepartmentDepartureBookingItemDto(
                BookingId: b.Id.ToString(),
                BookingCode: b.MaBooking,
                BookedAtUtc: b.ThoiGianDat,
                Status: b.TrangThai,
                PaymentStatus: b.PaymentStatus,
                AdultCount: b.SoNguoiLon,
                ChildCount: b.SoTreEm,
                InfantCount: b.SoEmBe,
                TotalGuests: b.TongSoNguoi,
                AdultPrice: b.GiaNguoiLon,
                ChildPrice: b.GiaTreEm,
                InfantPrice: b.GiaEmBe,
                TotalAmount: b.TongTien,
                Note: b.GhiChu,
                Passengers: passengerItems));
        }

        return new DepartmentDeparturePassengersDetailDto(
            DepartureId: departure.Id.ToString(),
            Code: departure.MaDot,
            TourId: tour.Id.ToString(),
            TourCode: tour.MaTour,
            TourName: tour.TenTour,
            StartDateUtc: departure.NgayKhoiHanh,
            EndDateUtc: departure.NgayKetThuc,
            Capacity: departure.SoChoToiDa,
            BookedSeats: departure.SoChoDaDat,
            AvailableSeats: Math.Max(0, departure.SoChoToiDa - departure.SoChoDaDat),
            AdultPrice: departure.GiaNguoiLon,
            ChildPrice: departure.GiaTreEm,
            InfantPrice: departure.GiaEmBe,
            Status: departure.TrangThai,
            GuideNames: guideNames,
            TotalAdults: totalAdults,
            TotalChildren: totalChildren,
            TotalInfants: totalInfants,
            TotalGuests: totalAdults + totalChildren + totalInfants,
            TotalBookings: bookings.Count,
            TotalRevenue: totalRevenue,
            Bookings: bookingItems);
    }

    public async Task<IReadOnlyList<DepartmentTeamMemberDto>> GetDepartmentTeamAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return Array.Empty<DepartmentTeamMemberDto>();
        }

        var bans = await Bans
            .Find(Builders<ManagerBanDocument>.Filter.In(x => x.Id, banOids))
            .ToListAsync(cancellationToken);
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        var deptAssignments = await DepartmentAssignments
            .Find(Builders<ManagerPhanCongBanDocument>.Filter.And(
                Builders<ManagerPhanCongBanDocument>.Filter.In(x => x.BanId, banOids),
                Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentAssignmentActive)))
            .ToListAsync(cancellationToken);

        if (deptAssignments.Count == 0)
        {
            return Array.Empty<DepartmentTeamMemberDto>();
        }

        var staffIds = deptAssignments.Select(a => a.NhanSuId).Distinct().ToList();
        var staffDocs = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, staffIds))
            .ToListAsync(cancellationToken);
        var staffMap = staffDocs.ToDictionary(s => s.Id);

        var accountIds = staffDocs.Select(s => s.TaiKhoanId).Distinct().ToList();
        var accountDocs = accountIds.Count == 0
            ? new List<TaiKhoanDocument>()
            : await _context.TaiKhoan
                .Find(Builders<TaiKhoanDocument>.Filter.In(x => x.Id, accountIds))
                .ToListAsync(cancellationToken);
        var accountMap = accountDocs.ToDictionary(a => a.Id);

        var guideAssignments = await GuideAssignments
            .Find(Builders<ManagerPhanCongHdvDocument>.Filter.And(
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.NhanSuId, staffIds),
                Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses)))
            .ToListAsync(cancellationToken);

        var depIds = guideAssignments.Select(g => g.DotKhoiHanhId).Distinct().ToList();
        var depDocs = depIds.Count == 0
            ? new List<ManagerDotKhoiHanhDocument>()
            : await Departures
                .Find(Builders<ManagerDotKhoiHanhDocument>.Filter.In(x => x.Id, depIds))
                .ToListAsync(cancellationToken);
        var depMap = depDocs.ToDictionary(d => d.Id);

        var tourIds = depDocs.Select(d => d.TourId).Distinct().ToList();
        var tourDocs = tourIds.Count == 0
            ? new List<ManagerTourDocument>()
            : await Tours
                .Find(Builders<ManagerTourDocument>.Filter.In(x => x.Id, tourIds))
                .ToListAsync(cancellationToken);
        var tourMap = tourDocs.ToDictionary(t => t.Id);

        var assignmentsByStaff = guideAssignments
            .GroupBy(g => g.NhanSuId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<DepartmentTeamMemberDto>(deptAssignments.Count);
        foreach (var da in deptAssignments)
        {
            if (!staffMap.TryGetValue(da.NhanSuId, out var staff))
            {
                continue;
            }

            accountMap.TryGetValue(staff.TaiKhoanId, out var acc);

            var staffGuideItems = (assignmentsByStaff.GetValueOrDefault(staff.Id) ?? [])
                .Select(ga =>
                {
                    if (!depMap.TryGetValue(ga.DotKhoiHanhId, out var dep))
                    {
                        return null;
                    }
                    tourMap.TryGetValue(dep.TourId, out var tour);
                    return new DepartmentTeamAssignmentItemDto(
                        DepartureId: dep.Id.ToString(),
                        DepartureCode: dep.MaDot,
                        TourId: dep.TourId.ToString(),
                        TourCode: tour?.MaTour ?? string.Empty,
                        TourName: tour?.TenTour ?? string.Empty,
                        StartDateUtc: dep.NgayKhoiHanh,
                        EndDateUtc: dep.NgayKetThuc,
                        DepartureStatus: dep.TrangThai,
                        GuideRole: ga.VaiTro,
                        AssignmentStatus: ga.TrangThai,
                        BookedSeats: dep.SoChoDaDat,
                        Capacity: dep.SoChoToiDa);
                })
                .Where(x => x is not null)
                .Select(x => x!)
                .OrderBy(x => x.StartDateUtc)
                .ToList();

            var isOnTourNow = staffGuideItems.Any(d =>
                d.DepartureStatus is ManagerRules.DepartureStatusDeparted or ManagerRules.DepartureStatusInProgress ||
                (d.DepartureStatus != ManagerRules.DepartureStatusCancelled &&
                 d.DepartureStatus != ManagerRules.DepartureStatusCompleted &&
                 d.StartDateUtc <= utcNow && d.EndDateUtc >= utcNow));

            var hasUpcoming = staffGuideItems.Any(d =>
                d.DepartureStatus != ManagerRules.DepartureStatusCancelled &&
                d.DepartureStatus != ManagerRules.DepartureStatusCompleted &&
                d.StartDateUtc > utcNow);

            var availability = isOnTourNow
                ? "DANG_DAN_TOUR"
                : hasUpcoming
                    ? "CO_LICH_SAP_TOI"
                    : "SAN_SANG";

            result.Add(new DepartmentTeamMemberDto(
                StaffProfileId: staff.Id.ToString(),
                StaffCode: staff.MaNhanSu,
                FullName: staff.HoTen,
                DepartmentId: da.BanId.ToString(),
                DepartmentName: banMap.GetValueOrDefault(da.BanId) ?? string.Empty,
                PositionInDepartment: da.ViTriTrongBan,
                Phone: acc?.SoDienThoai,
                Email: acc?.Email,
                AvailabilityStatus: availability,
                ScheduledDepartures: staffGuideItems));
        }

        return result
            .OrderByDescending(m => string.Equals(m.PositionInDepartment, ManagerRules.DepartmentPositionLeader, StringComparison.Ordinal))
            .ThenBy(m => m.FullName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<DepartmentHeadLookupsDto> GetLookupsAsync(
        IReadOnlyList<AssignedDepartmentDto> departments,
        CancellationToken cancellationToken = default)
    {
        var tourTypes = await TourTypes
            .Find(Builders<ManagerLoaiTourDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentStatusActive))
            .SortBy(x => x.TenLoaiTour)
            .ToListAsync(cancellationToken);

        var roles = await _context.VaiTro.Find(FilterDefinition<VaiTroDocument>.Empty).ToListAsync(cancellationToken);
        var hdvRoleId = roles.FirstOrDefault(r => string.Equals(r.MaVaiTro, Role.GuideRoleCode, StringComparison.Ordinal))?.Id;

        var guides = new List<DepartmentGuideCandidateDto>();
        if (hdvRoleId.HasValue)
        {
            var utcNow = DateTime.UtcNow;
            var hdvAccountIds = (await _context.TaiKhoanVaiTro
                .Find(Builders<TaiKhoanVaiTroDocument>.Filter.And(
                    Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.VaiTroId, hdvRoleId.Value),
                    Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                        Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                        Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow))))
                .ToListAsync(cancellationToken))
                .Select(x => x.TaiKhoanId)
                .Distinct()
                .ToList();

            if (hdvAccountIds.Count > 0)
            {
                var hdvStaff = await _context.HoSoNhanSu
                    .Find(Builders<HoSoNhanSuDocument>.Filter.And(
                        Builders<HoSoNhanSuDocument>.Filter.In(x => x.TaiKhoanId, hdvAccountIds),
                        Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.StaffStatusActive)))
                    .SortBy(x => x.HoTen)
                    .ToListAsync(cancellationToken);

                guides = hdvStaff
                    .Select(s => new DepartmentGuideCandidateDto(s.Id.ToString(), s.MaNhanSu, s.HoTen, null))
                    .ToList();
            }
        }

        return new DepartmentHeadLookupsDto(
            Departments: departments,
            TourTypes: tourTypes.Select(t => new DepartmentLookupOptionDto(t.Id.ToString(), t.MaLoaiTour, t.TenLoaiTour)).ToList(),
            Guides: guides);
    }

    public async Task<DepartmentProposalPersistenceResult> CreateProposalAsync(
        CreateDepartmentProposalRecord record,
        CancellationToken cancellationToken = default)
    {
        var session = MongoTransactionContext.CurrentSession;
        var banOid = ObjectId.Parse(record.DepartmentId);
        var creatorStaffOid = ObjectId.Parse(record.CreatedByStaffProfileId);

        // Mode 1: Propose a NEW TOUR only (CHO_DUYET). Do NOT create any departure before the tour is approved!
        if (string.IsNullOrWhiteSpace(record.ExistingTourId))
        {
            if (string.IsNullOrWhiteSpace(record.TourTypeId) || !ObjectId.TryParse(record.TourTypeId, out var tourTypeOid))
            {
                throw new BadRequestAppException("TOUR_TYPE_INVALID", "Loại tour không hợp lệ.");
            }

            var tourCode = string.IsNullOrWhiteSpace(record.TourCode)
                ? await GenerateNextTourCodeAsync(session, cancellationToken)
                : record.TourCode;

            var codeExists = await Tours.CountDocumentsAsync(
                Builders<ManagerTourDocument>.Filter.Eq(x => x.MaTour, tourCode),
                cancellationToken: cancellationToken) > 0;
            if (codeExists)
            {
                throw new ConflictAppException("TOUR_CODE_EXISTS", $"Mã tour '{tourCode}' đã tồn tại.");
            }

            var tourOid = ObjectId.GenerateNewId();
            var tourName = record.TourName!;
            var tourStatus = ManagerRules.TourStatusPendingReview;

            var newTour = new ManagerTourDocument
            {
                Id = tourOid,
                MaTour = tourCode,
                TenTour = tourName,
                MoTaNgan = record.ShortDescription,
                MoTa = record.Description,
                SoNgay = record.Days,
                SoDem = record.Nights,
                GiaNguoiLon = record.AdultPrice,
                GiaTreEm = record.ChildPrice,
                GiaEmBe = record.InfantPrice,
                SoNguoiToiThieu = 1,
                SoNguoiToiDa = record.MaxCapacity,
                LoaiTourId = tourTypeOid,
                BanId = banOid,
                TrangThai = tourStatus,
                NguoiTaoId = creatorStaffOid,
                NgayTao = record.CreatedAtUtc
            };

            if (session is not null)
            {
                await Tours.InsertOneAsync(session, newTour, cancellationToken: cancellationToken);
            }
            else
            {
                await Tours.InsertOneAsync(newTour, cancellationToken: cancellationToken);
            }

            return new DepartmentProposalPersistenceResult(
                ProposalType: "PROPOSE_TOUR",
                TourId: tourOid.ToString(),
                TourCode: tourCode,
                TourName: tourName,
                TourStatus: tourStatus,
                DepartureId: null,
                DepartureCode: null,
                DepartureStatus: null,
                ProposedGuideName: null);
        }

        // Mode 2: Create & open a departure directly for an ALREADY APPROVED tour (DA_DUYET or CONG_KHAI)
        var existingTourOid = ObjectId.Parse(record.ExistingTourId);
        var existingTour = await Tours
            .Find(Builders<ManagerTourDocument>.Filter.And(
                Builders<ManagerTourDocument>.Filter.Eq(x => x.Id, existingTourOid),
                Builders<ManagerTourDocument>.Filter.Eq(x => x.BanId, banOid)))
            .FirstOrDefaultAsync(cancellationToken);

        if (existingTour is null)
        {
            throw new NotFoundAppException(
                "TOUR_NOT_FOUND",
                "Không tìm thấy tour trong phạm vi phòng ban được phân công.");
        }

        var isApprovedOrPublished =
            string.Equals(existingTour.TrangThai, ManagerRules.TourStatusApproved, StringComparison.Ordinal) ||
            string.Equals(existingTour.TrangThai, ManagerRules.TourStatusPublished, StringComparison.Ordinal);

        if (!isApprovedOrPublished)
        {
            throw new ConflictAppException(
                "TOUR_NOT_APPROVED",
                "Tour chưa được duyệt hoặc đã ngừng bán, không thể tạo đợt khởi hành. Vui lòng chờ Quản lý tổng / Admin duyệt tour trước.");
        }

        var startDateUtc = record.StartDateUtc
            ?? throw new BadRequestAppException("START_DATE_REQUIRED", "Vui lòng chọn ngày khởi hành.");
        var endDateUtc = record.EndDateUtc
            ?? throw new BadRequestAppException("END_DATE_REQUIRED", "Vui lòng chọn ngày kết thúc.");

        var depOid = ObjectId.GenerateNewId();
        var depCode = string.IsNullOrWhiteSpace(record.DepartureCode)
            ? $"{existingTour.MaTour}-{startDateUtc:yyMMdd}-{Guid.NewGuid().ToString("N")[..3].ToUpperInvariant()}"
            : record.DepartureCode;

        var depExists = await Departures.CountDocumentsAsync(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Eq(x => x.MaDot, depCode),
            cancellationToken: cancellationToken) > 0;
        if (depExists)
        {
            throw new ConflictAppException("DEPARTURE_CODE_EXISTS", $"Mã đợt '{depCode}' đã tồn tại.");
        }

        var depDoc = new ManagerDotKhoiHanhDocument
        {
            Id = depOid,
            TourId = existingTourOid,
            MaDot = depCode,
            NgayKhoiHanh = startDateUtc,
            NgayKetThuc = endDateUtc,
            SoChoToiDa = record.MaxCapacity,
            SoChoDaDat = 0,
            GiaNguoiLon = record.AdultPrice,
            GiaTreEm = record.ChildPrice,
            GiaEmBe = record.InfantPrice,
            TrangThai = ManagerRules.DepartureStatusOpen,
            NgayTao = record.CreatedAtUtc
        };

        if (session is not null)
        {
            await Departures.InsertOneAsync(session, depDoc, cancellationToken: cancellationToken);
        }
        else
        {
            await Departures.InsertOneAsync(depDoc, cancellationToken: cancellationToken);
        }

        // Auto-publish DA_DUYET tour to CONG_KHAI so the opened departure is immediately bookable on Customer Web
        var finalTourStatus = existingTour.TrangThai;
        if (string.Equals(existingTour.TrangThai, ManagerRules.TourStatusApproved, StringComparison.Ordinal))
        {
            var tourUpdate = Builders<ManagerTourDocument>.Update
                .Set(x => x.TrangThai, ManagerRules.TourStatusPublished);

            if (session is not null)
            {
                await Tours.UpdateOneAsync(session, x => x.Id == existingTourOid, tourUpdate, cancellationToken: cancellationToken);
            }
            else
            {
                await Tours.UpdateOneAsync(x => x.Id == existingTourOid, tourUpdate, cancellationToken: cancellationToken);
            }

            finalTourStatus = ManagerRules.TourStatusPublished;
        }

        string? proposedGuideName = null;
        if (!string.IsNullOrWhiteSpace(record.ProposedGuideStaffId) &&
            ObjectId.TryParse(record.ProposedGuideStaffId, out var guideStaffOid))
        {
            var guideStaff = await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, guideStaffOid))
                .FirstOrDefaultAsync(cancellationToken);

            if (guideStaff is not null)
            {
                proposedGuideName = guideStaff.HoTen;
                var guideAssignment = new ManagerPhanCongHdvDocument
                {
                    Id = ObjectId.GenerateNewId(),
                    DotKhoiHanhId = depOid,
                    NhanSuId = guideStaffOid,
                    VaiTro = "HDV_CHINH",
                    NgayPhanCong = record.CreatedAtUtc,
                    TrangThai = ManagerRules.GuideAssignmentAssigned,
                    GhiChu = string.IsNullOrWhiteSpace(record.Note)
                        ? "Phân công bởi Trưởng ban"
                        : $"Phân công bởi Trưởng ban: {record.Note}"
                };

                if (session is not null)
                {
                    await GuideAssignments.InsertOneAsync(session, guideAssignment, cancellationToken: cancellationToken);
                }
                else
                {
                    await GuideAssignments.InsertOneAsync(guideAssignment, cancellationToken: cancellationToken);
                }
            }
        }

        return new DepartmentProposalPersistenceResult(
            ProposalType: "CREATE_DEPARTURE",
            TourId: existingTourOid.ToString(),
            TourCode: existingTour.MaTour,
            TourName: existingTour.TenTour,
            TourStatus: finalTourStatus,
            DepartureId: depOid.ToString(),
            DepartureCode: depCode,
            DepartureStatus: ManagerRules.DepartureStatusOpen,
            ProposedGuideName: proposedGuideName);
    }

    private async Task<string> GenerateNextTourCodeAsync(IClientSessionHandle? session, CancellationToken cancellationToken)
    {
        var counters = _context.Database.GetCollection<BsonDocument>("COUNTERS");
        var filter = Builders<BsonDocument>.Filter.Eq("_id", "TOUR_CODE");
        var update = Builders<BsonDocument>.Update.Inc("seq", 1L);
        var options = new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After };

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var counter = session is null
                ? await counters.FindOneAndUpdateAsync(filter, update, options, cancellationToken)
                : await counters.FindOneAndUpdateAsync(session, filter, update, options, cancellationToken);
            var seq = counter.GetValue("seq", 1L).ToInt64();
            var candidate = $"DPV-TOUR-{seq:D5}";
            var exists = await Tours.Find(x => x.MaTour == candidate).AnyAsync(cancellationToken);
            if (!exists) return candidate;
        }

        return $"DPV-TOUR-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }

    private static DepartmentHeadAnalyticsDto EmptyAnalytics(DateTime utcNow)
    {
        var currentMonthStart = new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var months = Enumerable.Range(0, 6)
            .Select(offset => currentMonthStart.AddMonths(offset - 5))
            .Select(m => new DepartmentMonthlyStatDto(m.Year, m.Month, $"T{m.Month}/{m.Year}", 0, 0, 0m))
            .ToList();

        return new DepartmentHeadAnalyticsDto(0m, 0, 0, months, Array.Empty<DepartmentTopTourStatDto>());
    }

    private static List<ObjectId> ParseObjectIds(IReadOnlyList<string> ids)
    {
        var list = new List<ObjectId>(ids.Count);
        foreach (var id in ids)
        {
            if (ObjectId.TryParse(id, out var oid))
            {
                list.Add(oid);
            }
        }
        return list;
    }
}

using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class ManagerLookupAndStaffRepository : IManagerStaffResolver, IManagerLookupRepository
{
    private readonly MongoDbContext _context;

    public ManagerLookupAndStaffRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<ManagerBanDocument> Bans =>
        _context.Database.GetCollection<ManagerBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<ManagerLoaiTourDocument> TourTypes =>
        _context.Database.GetCollection<ManagerLoaiTourDocument>(MongoCollectionNames.LoaiTour);

    private IMongoCollection<ManagerDiaDiemDocument> Places =>
        _context.Database.GetCollection<ManagerDiaDiemDocument>(MongoCollectionNames.DiaDiem);

    private IMongoCollection<ManagerTinhThanhDocument> Provinces =>
        _context.Database.GetCollection<ManagerTinhThanhDocument>(MongoCollectionNames.TinhThanh);

    private IMongoCollection<ManagerTourDocument> Tours =>
        _context.Database.GetCollection<ManagerTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<ManagerDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<ManagerDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<ManagerPhanCongHdvDocument> GuideAssignments =>
        _context.Database.GetCollection<ManagerPhanCongHdvDocument>(MongoCollectionNames.PhanCongHdv);

    public async Task<ManagerStaffContextDto?> GetActiveStaffByAccountIdAsync(
        string accountId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return null;
        }

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.And(
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid),
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.StaffStatusActive)))
            .FirstOrDefaultAsync(cancellationToken);

        return staff is null
            ? null
            : new ManagerStaffContextDto(
                AccountId: accountId,
                StaffProfileId: staff.Id.ToString(),
                FullName: staff.HoTen,
                StaffCode: staff.MaNhanSu);
    }

    public async Task<ManagerLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default)
    {
        var activeBansTask = Bans
            .Find(Builders<ManagerBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentStatusActive))
            .SortBy(x => x.TenBan)
            .ToListAsync(cancellationToken);

        var activeTourTypesTask = TourTypes
            .Find(Builders<ManagerLoaiTourDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentStatusActive))
            .SortBy(x => x.TenLoaiTour)
            .ToListAsync(cancellationToken);

        var placesTask = Places
            .Find(Builders<ManagerDiaDiemDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentStatusActive))
            .SortBy(x => x.TenDiaDiem)
            .ToListAsync(cancellationToken);

        var activeStaffTask = _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.StaffStatusActive))
            .SortBy(x => x.HoTen)
            .ToListAsync(cancellationToken);

        var rolesTask = _context.VaiTro.Find(FilterDefinition<VaiTroDocument>.Empty).ToListAsync(cancellationToken);

        await Task.WhenAll(activeBansTask, activeTourTypesTask, placesTask, activeStaffTask, rolesTask);

        var activeBans = await activeBansTask;
        var activeTourTypes = await activeTourTypesTask;
        var places = await placesTask;
        var activeStaff = await activeStaffTask;
        var roles = await rolesTask;

        var provinceIds = places.Select(p => p.TinhThanhId).Distinct().ToList();
        var staffAccountIds = activeStaff.Select(s => s.TaiKhoanId).Distinct().ToList();
        var roleCodeById = roles.ToDictionary(r => r.Id, r => r.MaVaiTro);
        var utcNow = DateTime.UtcNow;

        var provincesTask = provinceIds.Count > 0
            ? Provinces.Find(Builders<ManagerTinhThanhDocument>.Filter.In(x => x.Id, provinceIds))
                .ToListAsync(cancellationToken)
            : Task.FromResult(new List<ManagerTinhThanhDocument>());

        var activeAssignmentsTask = staffAccountIds.Count > 0
            ? _context.TaiKhoanVaiTro
                .Find(Builders<TaiKhoanVaiTroDocument>.Filter.And(
                    Builders<TaiKhoanVaiTroDocument>.Filter.In(x => x.TaiKhoanId, staffAccountIds),
                    Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                        Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                        Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow))))
                .ToListAsync(cancellationToken)
            : Task.FromResult(new List<TaiKhoanVaiTroDocument>());

        await Task.WhenAll(provincesTask, activeAssignmentsTask);

        var provinces = await provincesTask;
        var provinceMap = provinces.ToDictionary(p => p.Id, p => p.TenTinhThanh);
        var activeAssignments = await activeAssignmentsTask;

        var rolesByAccountId = activeAssignments
            .GroupBy(a => a.TaiKhoanId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<string>)g
                    .Select(a => roleCodeById.GetValueOrDefault(a.VaiTroId))
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code!)
                    .Distinct(StringComparer.Ordinal)
                    .ToList());

        var staffLookups = activeStaff
            .Select(s => new ManagerStaffLookupDto(
                StaffProfileId: s.Id.ToString(),
                StaffCode: s.MaNhanSu,
                FullName: s.HoTen,
                Roles: rolesByAccountId.GetValueOrDefault(s.TaiKhoanId) ?? Array.Empty<string>()))
            .ToList();

        var deptHeads = staffLookups
            .Where(s => s.Roles.Contains(Role.DepartmentHeadRoleCode, StringComparer.Ordinal))
            .ToList();

        var guides = staffLookups
            .Where(s => s.Roles.Contains(Role.GuideRoleCode, StringComparer.Ordinal))
            .ToList();

        return new ManagerLookupsDto(
            Departments: activeBans
                .Select(b => new ManagerLookupOptionDto(b.Id.ToString(), b.MaBan, b.TenBan, b.LinhVucPhuTrach))
                .ToList(),
            TourTypes: activeTourTypes
                .Select(t => new ManagerLookupOptionDto(t.Id.ToString(), t.MaLoaiTour, t.TenLoaiTour))
                .ToList(),
            Places: places
                .Select(p => new ManagerPlaceLookupDto(
                    p.Id.ToString(),
                    p.TenDiaDiem,
                    provinceMap.GetValueOrDefault(p.TinhThanhId)))
                .ToList(),
            DepartmentHeadCandidates: deptHeads,
            GuideCandidates: guides);
    }

    public async Task<ManagerDashboardDto> GetDashboardAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var upcomingFilter = Builders<ManagerDotKhoiHanhDocument>.Filter.And(
            Builders<ManagerDotKhoiHanhDocument>.Filter.Gte(x => x.NgayKhoiHanh, utcNow),
            Builders<ManagerDotKhoiHanhDocument>.Filter.Ne(x => x.TrangThai, ManagerRules.DepartureStatusCancelled));

        var bansTask = Bans.Find(FilterDefinition<ManagerBanDocument>.Empty).ToListAsync(cancellationToken);
        var typesTask = TourTypes.Find(FilterDefinition<ManagerLoaiTourDocument>.Empty).ToListAsync(cancellationToken);
        var allToursTask = Tours.Find(FilterDefinition<ManagerTourDocument>.Empty)
            .SortByDescending(x => x.NgayTao)
            .ToListAsync(cancellationToken);
        var upcomingAllTask = Departures.Find(upcomingFilter)
            .SortBy(x => x.NgayKhoiHanh)
            .ToListAsync(cancellationToken);

        await Task.WhenAll(bansTask, typesTask, allToursTask, upcomingAllTask);

        var bans = await bansTask;
        var totalDepartments = bans.Count;
        var activeDepartments = bans.Count(b => string.Equals(b.TrangThai, ManagerRules.DepartmentStatusActive, StringComparison.Ordinal));
        var banMap = bans.ToDictionary(b => b.Id, b => b.TenBan);

        var types = await typesTask;
        var typeMap = types.ToDictionary(t => t.Id, t => t.TenLoaiTour);

        var allTours = await allToursTask;
        var statusCounts = ManagerRules.OfficialTourStatuses.ToDictionary(s => s, _ => 0L, StringComparer.Ordinal);
        foreach (var tour in allTours)
        {
            if (statusCounts.ContainsKey(tour.TrangThai))
            {
                statusCounts[tour.TrangThai]++;
            }
        }

        var upcomingAll = await upcomingAllTask;
        long seatsBooked = upcomingAll.Sum(d => (long)d.SoChoDaDat);
        long seatsCapacity = upcomingAll.Sum(d => (long)d.SoChoToiDa);

        var tourMap = allTours.ToDictionary(t => t.Id);
        var recentTourDocs = allTours.Take(6).ToList();
        var creatorIds = recentTourDocs.Select(t => t.NguoiTaoId).Distinct().ToList();
        var recentTourIds = recentTourDocs.Select(t => t.Id).ToList();
        var topUpcomingDocs = upcomingAll.Take(6).ToList();
        var topUpcomingIds = topUpcomingDocs.Select(d => d.Id).ToList();

        var staffTask = creatorIds.Count > 0
            ? _context.HoSoNhanSu.Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, creatorIds))
                .ToListAsync(cancellationToken)
            : Task.FromResult(new List<HoSoNhanSuDocument>());

        var depCountsTask = recentTourIds.Count > 0
            ? Departures.Aggregate()
                .Match(Builders<ManagerDotKhoiHanhDocument>.Filter.In(x => x.TourId, recentTourIds))
                .Group(x => x.TourId, g => new { TourId = g.Key, Count = (long)g.Count() })
                .ToListAsync(cancellationToken)
            : Task.FromResult(new[] { new { TourId = ObjectId.Empty, Count = 0L } }.Take(0).ToList());

        var guideCountsTask = topUpcomingIds.Count > 0
            ? GuideAssignments.Aggregate()
                .Match(Builders<ManagerPhanCongHdvDocument>.Filter.And(
                    Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.DotKhoiHanhId, topUpcomingIds),
                    Builders<ManagerPhanCongHdvDocument>.Filter.In(x => x.TrangThai, ManagerRules.ActiveGuideAssignmentStatuses)))
                .Group(x => x.DotKhoiHanhId, g => new { DepartureId = g.Key, Count = (long)g.Count() })
                .ToListAsync(cancellationToken)
            : Task.FromResult(new[] { new { DepartureId = ObjectId.Empty, Count = 0L } }.Take(0).ToList());

        await Task.WhenAll(staffTask, depCountsTask, guideCountsTask);

        var staffMap = (await staffTask).ToDictionary(s => s.Id, s => s.HoTen);
        var depCountMap = (await depCountsTask).ToDictionary(x => x.TourId, x => x.Count);
        var guideCountMap = (await guideCountsTask).ToDictionary(x => x.DepartureId, x => x.Count);

        var recentTours = recentTourDocs.Select(t => new ManagerTourSummaryDto(
            TourId: t.Id.ToString(),
            Code: t.MaTour,
            Name: t.TenTour,
            DepartmentId: t.BanId.ToString(),
            DepartmentName: banMap.GetValueOrDefault(t.BanId) ?? string.Empty,
            TourTypeId: t.LoaiTourId.ToString(),
            TourTypeName: typeMap.GetValueOrDefault(t.LoaiTourId) ?? string.Empty,
            Days: t.SoNgay,
            Nights: t.SoDem,
            AdultPrice: t.GiaNguoiLon,
            Status: t.TrangThai,
            CreatedByName: staffMap.GetValueOrDefault(t.NguoiTaoId) ?? string.Empty,
            CreatedAtUtc: t.NgayTao,
            DepartureCount: depCountMap.GetValueOrDefault(t.Id),
            CoverImageUrl: t.AnhBia)).ToList();

        var upcomingDepartures = topUpcomingDocs.Select(d =>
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

        return new ManagerDashboardDto(
            TotalDepartments: totalDepartments,
            ActiveDepartments: activeDepartments,
            TourCountsByStatus: statusCounts,
            TotalTours: allTours.Count,
            UpcomingDepartureCount: upcomingAll.Count,
            SeatsBooked: seatsBooked,
            SeatsCapacity: seatsCapacity,
            RecentTours: recentTours,
            UpcomingDepartures: upcomingDepartures,
            StaffFullName: null,
            HasStaffProfile: false);
    }
}

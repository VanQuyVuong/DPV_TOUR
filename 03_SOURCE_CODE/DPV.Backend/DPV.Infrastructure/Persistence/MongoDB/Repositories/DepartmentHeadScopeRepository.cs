using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class DepartmentHeadScopeRepository : IDepartmentHeadScopeRepository
{
    private readonly MongoDbContext _context;

    public DepartmentHeadScopeRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<DepartmentHeadScopeDto?> GetActiveScopeByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;

        var staffFilter = Builders<HoSoNhanSuDocument>.Filter.And(
            Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid),
            Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, TourReviewRules.StaffActiveStatus));

        var staff = session is not null
            ? await _context.HoSoNhanSu.Find(session, staffFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.HoSoNhanSu.Find(staffFilter).FirstOrDefaultAsync(cancellationToken);

        if (staff is null)
        {
            return null;
        }

        var assignmentsCol = _context.Database.GetCollection<DepartmentHeadPhanCongBanDocument>(
            MongoCollectionNames.PhanCongBan);

        var assignmentFilter = Builders<DepartmentHeadPhanCongBanDocument>.Filter.And(
            Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.NhanSuId, staff.Id),
            Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.ViTriTrongBan, TourReviewRules.DepartmentLeaderPosition),
            Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, TourReviewRules.AssignmentActiveStatus),
            Builders<DepartmentHeadPhanCongBanDocument>.Filter.Lte(x => x.NgayBatDau, utcNow),
            Builders<DepartmentHeadPhanCongBanDocument>.Filter.Or(
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<DepartmentHeadPhanCongBanDocument>.Filter.Gte(x => x.NgayKetThuc, utcNow)));

        var assignments = session is not null
            ? await assignmentsCol.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await assignmentsCol.Find(assignmentFilter).ToListAsync(cancellationToken);

        if (assignments.Count == 0)
        {
            return null;
        }

        var banIds = assignments.Select(a => a.BanId).Distinct().ToList();
        var bansCol = _context.Database.GetCollection<DepartmentHeadBanDocument>(MongoCollectionNames.Ban);
        var banFilter = Builders<DepartmentHeadBanDocument>.Filter.And(
            Builders<DepartmentHeadBanDocument>.Filter.In(x => x.Id, banIds),
            Builders<DepartmentHeadBanDocument>.Filter.Eq(x => x.TrangThai, TourReviewRules.DepartmentActiveStatus));

        var activeBans = session is not null
            ? await bansCol.Find(session, banFilter).SortBy(x => x.TenBan).ToListAsync(cancellationToken)
            : await bansCol.Find(banFilter).SortBy(x => x.TenBan).ToListAsync(cancellationToken);

        if (activeBans.Count == 0)
        {
            return null;
        }

        var departments = activeBans
            .Select(b => new AssignedDepartmentDto(b.Id.ToString(), b.MaBan, b.TenBan))
            .ToList();

        return new DepartmentHeadScopeDto(
            AccountId: accountId,
            StaffProfileId: staff.Id.ToString(),
            StaffFullName: staff.HoTen,
            Departments: departments);
    }
}

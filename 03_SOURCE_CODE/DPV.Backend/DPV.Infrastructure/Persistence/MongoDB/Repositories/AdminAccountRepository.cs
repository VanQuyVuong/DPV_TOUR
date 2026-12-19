using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminAccountRepository : IAdminAccountRepository
{
    private readonly MongoDbContext _context;

    public AdminAccountRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(
        AdminAccountQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var session = MongoTransactionContext.CurrentSession;
        var filters = new List<FilterDefinition<TaiKhoanDocument>>();

        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            filters.Add(Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, criteria.Status));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            filters.Add(Builders<TaiKhoanDocument>.Filter.Or(
                Builders<TaiKhoanDocument>.Filter.Regex(x => x.TenDangNhap, regex),
                Builders<TaiKhoanDocument>.Filter.Regex(x => x.Email, regex)));
        }

        if (!string.IsNullOrWhiteSpace(criteria.RoleCode))
        {
            var matchingAccountIds = await GetActiveAccountIdsForRoleCodeAsync(
                criteria.RoleCode,
                criteria.UtcNow,
                session,
                cancellationToken);

            if (matchingAccountIds.Count == 0)
            {
                return new PagedResult<AdminAccountSummaryDto>(
                    Items: Array.Empty<AdminAccountSummaryDto>(),
                    TotalCount: 0,
                    Page: criteria.Page,
                    PageSize: criteria.PageSize);
            }

            filters.Add(Builders<TaiKhoanDocument>.Filter.In(x => x.Id, matchingAccountIds));
        }

        var combinedFilter = filters.Count == 0
            ? Builders<TaiKhoanDocument>.Filter.Empty
            : Builders<TaiKhoanDocument>.Filter.And(filters);

        var totalCount = session is not null
            ? await _context.TaiKhoan.CountDocumentsAsync(session, combinedFilter, cancellationToken: cancellationToken)
            : await _context.TaiKhoan.CountDocumentsAsync(combinedFilter, cancellationToken: cancellationToken);

        if (totalCount == 0)
        {
            return new PagedResult<AdminAccountSummaryDto>(
                Items: Array.Empty<AdminAccountSummaryDto>(),
                TotalCount: 0,
                Page: criteria.Page,
                PageSize: criteria.PageSize);
        }

        var skip = (criteria.Page - 1) * criteria.PageSize;
        var sort = Builders<TaiKhoanDocument>.Sort
            .Descending(x => x.NgayTao)
            .Descending(x => x.Id);

        var findFluent = session is not null
            ? _context.TaiKhoan.Find(session, combinedFilter)
            : _context.TaiKhoan.Find(combinedFilter);

        var accountDocs = await findFluent
            .Sort(sort)
            .Skip(skip)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        if (accountDocs.Count == 0)
        {
            return new PagedResult<AdminAccountSummaryDto>(
                Items: Array.Empty<AdminAccountSummaryDto>(),
                TotalCount: totalCount,
                Page: criteria.Page,
                PageSize: criteria.PageSize);
        }

        var pageAccountIds = accountDocs.Select(a => a.Id).ToList();
        var rolesByAccountId = await LoadActiveRoleCodesMapAsync(
            pageAccountIds,
            criteria.UtcNow,
            session,
            cancellationToken);
        var staffProfiles = await LoadStaffProfilesAsync(
            pageAccountIds,
            criteria.UtcNow,
            session,
            cancellationToken);

        var items = accountDocs
            .Select(doc =>
            {
                var roles = rolesByAccountId.TryGetValue(doc.Id, out var list)
                    ? list
                    : Array.Empty<string>();

                var isTempLocked = doc.KhoaDen.HasValue && doc.KhoaDen.Value > criteria.UtcNow;
                staffProfiles.TryGetValue(doc.Id, out var staffProfile);

                return new AdminAccountSummaryDto(
                    AccountId: doc.Id.ToString(),
                    Username: doc.TenDangNhap,
                    Email: doc.Email,
                    Status: doc.TrangThai,
                    EmailVerified: doc.EmailDaXacThuc ?? false,
                    PhoneNumber: doc.SoDienThoai,
                    Roles: roles,
                    IsTemporarilyLocked: isTempLocked,
                    LockedUntilUtc: isTempLocked ? doc.KhoaDen : null,
                    LastLoginAtUtc: doc.LanDangNhapCuoi,
                    CreatedAtUtc: doc.NgayTao,
                    UpdatedAtUtc: doc.NgayCapNhat,
                    StaffName: staffProfile?.FullName,
                    DepartmentAssignments: staffProfile?.DepartmentAssignments ?? Array.Empty<AdminAccountDepartmentAssignmentDto>());
            })
            .ToList();

        return new PagedResult<AdminAccountSummaryDto>(
            Items: items,
            TotalCount: totalCount,
            Page: criteria.Page,
            PageSize: criteria.PageSize);
    }

    public async Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var objectId))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var accountFilter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, objectId);
        var accountDoc = session is not null
            ? await _context.TaiKhoan.Find(session, accountFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.TaiKhoan.Find(accountFilter).FirstOrDefaultAsync(cancellationToken);

        if (accountDoc is null)
        {
            return null;
        }

        var assignmentFilter = BuildActiveAssignmentsFilter([objectId], utcNow);
        var assignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(assignmentFilter).ToListAsync(cancellationToken);

        var activeRoles = new List<AdminAccountRoleDto>();
        if (assignments.Count > 0)
        {
            var roleIds = assignments.Select(a => a.VaiTroId).Distinct().ToList();
            var roleFilter = Builders<VaiTroDocument>.Filter.In(x => x.Id, roleIds);
            var roles = session is not null
                ? await _context.VaiTro.Find(session, roleFilter).ToListAsync(cancellationToken)
                : await _context.VaiTro.Find(roleFilter).ToListAsync(cancellationToken);

            var roleMap = roles.ToDictionary(r => r.Id);
            foreach (var assignment in assignments.OrderBy(a => a.NgayGan))
            {
                if (roleMap.TryGetValue(assignment.VaiTroId, out var roleDoc))
                {
                    activeRoles.Add(new AdminAccountRoleDto(
                        RoleCode: roleDoc.MaVaiTro,
                        RoleName: roleDoc.TenVaiTro,
                        AssignedAtUtc: assignment.NgayGan,
                        EndsAtUtc: assignment.NgayKetThuc));
                }
            }

            activeRoles = activeRoles
                .OrderBy(r => r.RoleCode, StringComparer.Ordinal)
                .ToList();
        }

        var staffFilter = Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, objectId);
        var staffDoc = session is not null
            ? await _context.HoSoNhanSu.Find(session, staffFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.HoSoNhanSu.Find(staffFilter).FirstOrDefaultAsync(cancellationToken);

        var customerFilter = Builders<KhachHangDocument>.Filter.Eq(x => x.TaiKhoanId, objectId);
        var customerDoc = session is not null
            ? await _context.KhachHang.Find(session, customerFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.KhachHang.Find(customerFilter).FirstOrDefaultAsync(cancellationToken);

        var staffProfile = staffDoc is null
            ? null
            : new LinkedStaffProfileSummaryDto(
                StaffProfileId: staffDoc.Id.ToString(),
                StaffCode: staffDoc.MaNhanSu,
                FullName: staffDoc.HoTen,
                PhoneNumber: staffDoc.SoDienThoai,
                Status: staffDoc.TrangThai,
                JoinedAtUtc: staffDoc.NgayVaoLam,
                DepartmentAssignments: (await LoadDepartmentAssignmentsAsync(
                    [staffDoc.Id],
                    utcNow,
                    session,
                    cancellationToken)).GetValueOrDefault(staffDoc.Id) ?? Array.Empty<AdminAccountDepartmentAssignmentDto>());

        var customerProfile = customerDoc is null
            ? null
            : new LinkedCustomerProfileSummaryDto(
                CustomerProfileId: customerDoc.Id.ToString(),
                CustomerCode: customerDoc.MaKhachHang,
                FullName: customerDoc.HoTen,
                PhoneNumber: customerDoc.SoDienThoai,
                Nationality: customerDoc.QuocTich,
                CreatedAtUtc: customerDoc.NgayTao);

        var isTempLocked = accountDoc.KhoaDen.HasValue && accountDoc.KhoaDen.Value > utcNow;

        return new AdminAccountDetailDto(
            AccountId: accountDoc.Id.ToString(),
            Username: accountDoc.TenDangNhap,
            Email: accountDoc.Email,
            Status: accountDoc.TrangThai,
            EmailVerified: accountDoc.EmailDaXacThuc ?? false,
            PhoneNumber: accountDoc.SoDienThoai,
            FailedLoginCount: Math.Max(0, accountDoc.SoLanDangNhapThatBai ?? 0),
            IsTemporarilyLocked: isTempLocked,
            LockedUntilUtc: isTempLocked ? accountDoc.KhoaDen : null,
            LastLoginAtUtc: accountDoc.LanDangNhapCuoi,
            CreatedAtUtc: accountDoc.NgayTao,
            UpdatedAtUtc: accountDoc.NgayCapNhat,
            ActiveRoles: activeRoles,
            StaffProfile: staffProfile,
            CustomerProfile: customerProfile);
    }

    public async Task<long> CountActiveAccountsWithRoleAsync(
        string roleCode,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        var session = MongoTransactionContext.CurrentSession;
        var activeRoleAccountIds = await GetActiveAccountIdsForRoleCodeAsync(
            roleCode,
            utcNow,
            session,
            cancellationToken);

        if (activeRoleAccountIds.Count == 0)
        {
            return 0;
        }

        var filter = Builders<TaiKhoanDocument>.Filter.And(
            Builders<TaiKhoanDocument>.Filter.In(x => x.Id, activeRoleAccountIds),
            Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.ActiveStatus));

        return session is not null
            ? await _context.TaiKhoan.CountDocumentsAsync(session, filter, cancellationToken: cancellationToken)
            : await _context.TaiKhoan.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }

    public async Task UpdateAdministrativeStatusAsync(
        Account account,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        var objectId = IdentityDocumentMapper.ParseObjectId(account.Id, nameof(account.Id));
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<TaiKhoanDocument>.Update
            .Set(x => x.TrangThai, account.Status)
            .Set(x => x.SoLanDangNhapThatBai, account.FailedLoginCount)
            .Set(x => x.KhoaDen, account.LockedUntilUtc)
            .Set(x => x.NgayCapNhat, account.UpdatedAtUtc);

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.TaiKhoan.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoan.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        }
    }

    private async Task<List<ObjectId>> GetActiveAccountIdsForRoleCodeAsync(
        string roleCode,
        DateTime utcNow,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        var roleFilter = Builders<VaiTroDocument>.Filter.Eq(x => x.MaVaiTro, roleCode);
        var roleDoc = session is not null
            ? await _context.VaiTro.Find(session, roleFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.VaiTro.Find(roleFilter).FirstOrDefaultAsync(cancellationToken);

        if (roleDoc is null)
        {
            return [];
        }

        var assignmentFilter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.VaiTroId, roleDoc.Id),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

        var assignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(assignmentFilter).ToListAsync(cancellationToken);

        return assignments
            .Select(a => a.TaiKhoanId)
            .Distinct()
            .ToList();
    }

    private async Task<Dictionary<ObjectId, IReadOnlyList<string>>> LoadActiveRoleCodesMapAsync(
        IReadOnlyList<ObjectId> accountIds,
        DateTime utcNow,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        var assignmentFilter = BuildActiveAssignmentsFilter(accountIds, utcNow);
        var assignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(assignmentFilter).ToListAsync(cancellationToken);

        if (assignments.Count == 0)
        {
            return new Dictionary<ObjectId, IReadOnlyList<string>>();
        }

        var roleIds = assignments.Select(a => a.VaiTroId).Distinct().ToList();
        var roleFilter = Builders<VaiTroDocument>.Filter.In(x => x.Id, roleIds);
        var roles = session is not null
            ? await _context.VaiTro.Find(session, roleFilter).ToListAsync(cancellationToken)
            : await _context.VaiTro.Find(roleFilter).ToListAsync(cancellationToken);

        var codeByRoleId = roles.ToDictionary(r => r.Id, r => r.MaVaiTro);

        return assignments
            .GroupBy(a => a.TaiKhoanId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<string>)g
                    .Select(a => codeByRoleId.TryGetValue(a.VaiTroId, out var code) ? code : null)
                    .Where(code => !string.IsNullOrWhiteSpace(code))
                    .Select(code => code!)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(code => code, StringComparer.Ordinal)
                    .ToList());
    }

    private async Task<Dictionary<ObjectId, AdminStaffReadModel>> LoadStaffProfilesAsync(
        IReadOnlyList<ObjectId> accountIds,
        DateTime utcNow,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        var staffFilter = Builders<HoSoNhanSuDocument>.Filter.In(x => x.TaiKhoanId, accountIds);
        var staffDocs = session is not null
            ? await _context.HoSoNhanSu.Find(session, staffFilter).ToListAsync(cancellationToken)
            : await _context.HoSoNhanSu.Find(staffFilter).ToListAsync(cancellationToken);

        if (staffDocs.Count == 0)
        {
            return new Dictionary<ObjectId, AdminStaffReadModel>();
        }

        var departmentsByStaffId = await LoadDepartmentAssignmentsAsync(
            staffDocs.Select(x => x.Id).ToList(),
            utcNow,
            session,
            cancellationToken);

        return staffDocs.ToDictionary(
            staff => staff.TaiKhoanId,
            staff => new AdminStaffReadModel(
                staff.HoTen,
                departmentsByStaffId.GetValueOrDefault(staff.Id) ?? Array.Empty<AdminAccountDepartmentAssignmentDto>()));
    }

    private async Task<Dictionary<ObjectId, IReadOnlyList<AdminAccountDepartmentAssignmentDto>>> LoadDepartmentAssignmentsAsync(
        IReadOnlyList<ObjectId> staffProfileIds,
        DateTime utcNow,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        if (staffProfileIds.Count == 0)
        {
            return new Dictionary<ObjectId, IReadOnlyList<AdminAccountDepartmentAssignmentDto>>();
        }

        var assignmentsCollection = _context.Database.GetCollection<AdminAccountDepartmentAssignmentReadDocument>(
            MongoCollectionNames.PhanCongBan);
        var assignmentFilter = Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.And(
            Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.In(x => x.NhanSuId, staffProfileIds),
            Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Eq(x => x.TrangThai, TourReviewRules.AssignmentActiveStatus),
            Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Lte(x => x.NgayBatDau, utcNow),
            Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Or(
                Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Gte(x => x.NgayKetThuc, utcNow)));

        var assignments = session is not null
            ? await assignmentsCollection.Find(session, assignmentFilter).ToListAsync(cancellationToken)
            : await assignmentsCollection.Find(assignmentFilter).ToListAsync(cancellationToken);

        if (assignments.Count == 0)
        {
            return new Dictionary<ObjectId, IReadOnlyList<AdminAccountDepartmentAssignmentDto>>();
        }

        var departmentIds = assignments.Select(x => x.BanId).Distinct().ToList();
        var departmentsCollection = _context.Database.GetCollection<AdminAccountDepartmentReadDocument>(
            MongoCollectionNames.Ban);
        var departmentFilter = Builders<AdminAccountDepartmentReadDocument>.Filter.In(x => x.Id, departmentIds);
        var departments = session is not null
            ? await departmentsCollection.Find(session, departmentFilter).ToListAsync(cancellationToken)
            : await departmentsCollection.Find(departmentFilter).ToListAsync(cancellationToken);
        var departmentsById = departments.ToDictionary(x => x.Id);

        return assignments
            .GroupBy(x => x.NhanSuId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<AdminAccountDepartmentAssignmentDto>)group
                    .Select(assignment =>
                    {
                        departmentsById.TryGetValue(assignment.BanId, out var department);
                        return new AdminAccountDepartmentAssignmentDto(
                            DepartmentId: assignment.BanId.ToString(),
                            DepartmentCode: department?.MaBan ?? string.Empty,
                            DepartmentName: department?.TenBan ?? "Phòng ban không tồn tại",
                            DepartmentStatus: department?.TrangThai ?? "UNKNOWN",
                            Position: assignment.ViTriTrongBan,
                            AssignedAtUtc: assignment.NgayBatDau);
                    })
                    .OrderBy(x => x.DepartmentName, StringComparer.Ordinal)
                    .ToList());
    }

    private static FilterDefinition<TaiKhoanVaiTroDocument> BuildActiveAssignmentsFilter(
        IReadOnlyList<ObjectId> accountIds,
        DateTime utcNow)
    {
        return Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.In(x => x.TaiKhoanId, accountIds),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));
    }

    private sealed record AdminStaffReadModel(
        string FullName,
        IReadOnlyList<AdminAccountDepartmentAssignmentDto> DepartmentAssignments);
}

using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminProfileRepository : IAdminProfileRepository
{
    private static readonly IReadOnlyList<string> InternalRoleOrder =
    [
        Role.AdminRoleCode,
        Role.ManagerRoleCode,
        Role.DepartmentHeadRoleCode,
        Role.GuideRoleCode
    ];

    private readonly MongoDbContext _context;

    public AdminProfileRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<AdminSelfProfileDto?> GetAdminSelfProfileAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountOid))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;

        var accountFilter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid);
        var accountDoc = session is not null
            ? await _context.TaiKhoan.Find(session, accountFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.TaiKhoan.Find(accountFilter).FirstOrDefaultAsync(cancellationToken);

        if (accountDoc is null)
        {
            return null;
        }

        // Load all roles once (only 5 official roles) to map active roles and internal role counts.
        var allRoles = session is not null
            ? await _context.VaiTro.Find(session, Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken)
            : await _context.VaiTro.Find(Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken);

        var roleById = allRoles.ToDictionary(r => r.Id);
        var roleByCode = allRoles.ToDictionary(r => r.MaVaiTro, StringComparer.Ordinal);

        // Self active assignments
        var selfAssignmentFilter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

        var selfAssignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, selfAssignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(selfAssignmentFilter).ToListAsync(cancellationToken);

        var activeRoles = selfAssignments
            .Where(a => roleById.ContainsKey(a.VaiTroId))
            .Select(a =>
            {
                var r = roleById[a.VaiTroId];
                return new AdminAccountRoleDto(
                    RoleCode: r.MaVaiTro,
                    RoleName: r.TenVaiTro,
                    AssignedAtUtc: a.NgayGan,
                    EndsAtUtc: a.NgayKetThuc);
            })
            .OrderBy(r => r.RoleCode, StringComparer.Ordinal)
            .ToList();

        // Linked HO_SO_NHAN_SU (nullable by design, e.g., demo_admin)
        var staffFilter = Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid);
        var staffDoc = session is not null
            ? await _context.HoSoNhanSu.Find(session, staffFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.HoSoNhanSu.Find(staffFilter).FirstOrDefaultAsync(cancellationToken);

        var staffProfile = staffDoc is null
            ? null
            : new AdminStaffProfileDetailDto(
                StaffProfileId: staffDoc.Id.ToString(),
                StaffCode: staffDoc.MaNhanSu,
                FullName: staffDoc.HoTen,
                BirthDateUtc: staffDoc.NgaySinh,
                Gender: staffDoc.GioiTinh,
                PhoneNumber: staffDoc.SoDienThoai,
                Address: staffDoc.DiaChi,
                JoinedAtUtc: staffDoc.NgayVaoLam,
                Status: staffDoc.TrangThai,
                Note: staffDoc.GhiChu);

        // Compute live active account counts for the 4 internal roles
        var internalRoleIds = InternalRoleOrder
            .Where(roleByCode.ContainsKey)
            .Select(code => roleByCode[code].Id)
            .ToList();

        var activeCountByRoleId = new Dictionary<ObjectId, long>();
        if (internalRoleIds.Count > 0)
        {
            var internalAssignmentsFilter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
                Builders<TaiKhoanVaiTroDocument>.Filter.In(x => x.VaiTroId, internalRoleIds),
                Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                    Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

            var internalAssignments = session is not null
                ? await _context.TaiKhoanVaiTro.Find(session, internalAssignmentsFilter).ToListAsync(cancellationToken)
                : await _context.TaiKhoanVaiTro.Find(internalAssignmentsFilter).ToListAsync(cancellationToken);

            var candidateAccountIds = internalAssignments.Select(a => a.TaiKhoanId).Distinct().ToList();
            var activeAccountIdSet = new HashSet<ObjectId>();

            if (candidateAccountIds.Count > 0)
            {
                var activeAccFilter = Builders<TaiKhoanDocument>.Filter.And(
                    Builders<TaiKhoanDocument>.Filter.In(x => x.Id, candidateAccountIds),
                    Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.ActiveStatus));

                var activeIds = session is not null
                    ? await _context.TaiKhoan.Find(session, activeAccFilter).Project(x => x.Id).ToListAsync(cancellationToken)
                    : await _context.TaiKhoan.Find(activeAccFilter).Project(x => x.Id).ToListAsync(cancellationToken);

                activeAccountIdSet = activeIds.ToHashSet();
            }

            activeCountByRoleId = internalAssignments
                .Where(a => activeAccountIdSet.Contains(a.TaiKhoanId))
                .GroupBy(a => a.VaiTroId)
                .ToDictionary(g => g.Key, g => (long)g.Select(a => a.TaiKhoanId).Distinct().Count());
        }

        var internalRoleCounts = InternalRoleOrder
            .Select(code =>
            {
                if (roleByCode.TryGetValue(code, out var roleDoc))
                {
                    var cnt = activeCountByRoleId.TryGetValue(roleDoc.Id, out var c) ? c : 0;
                    return new InternalRoleCountDto(roleDoc.MaVaiTro, roleDoc.TenVaiTro, cnt);
                }

                return new InternalRoleCountDto(code, code, 0);
            })
            .ToList();

        var activeAdminCount = internalRoleCounts
            .FirstOrDefault(x => string.Equals(x.RoleCode, Role.AdminRoleCode, StringComparison.Ordinal))
            ?.ActiveAccountCount ?? 0;

        var policy = new PrivilegedProvisioningPolicyDto(
            PublicSignupAllowedRoles: [Role.CustomerRoleCode],
            PrivilegedBootstrapMethod: "BACKEND_CLI_SEED_ADMIN",
            WebPrivilegedCreationEnabled: false,
            BootstrapCommandHint: "dotnet run -- --seed-admin (thông tin nạp từ dotnet user-secrets / biến môi trường; không mở đăng ký công khai cho vai trò nội bộ)",
            ActiveAdminCount: activeAdminCount,
            InternalRoleCounts: internalRoleCounts);

        return new AdminSelfProfileDto(
            Account: new AdminSelfAccountDto(
                AccountId: accountDoc.Id.ToString(),
                Username: accountDoc.TenDangNhap,
                Email: accountDoc.Email,
                Status: accountDoc.TrangThai,
                EmailVerified: accountDoc.EmailDaXacThuc ?? false,
                PhoneNumber: accountDoc.SoDienThoai,
                FailedLoginCount: Math.Max(0, accountDoc.SoLanDangNhapThatBai ?? 0),
                LastLoginAtUtc: accountDoc.LanDangNhapCuoi,
                CreatedAtUtc: accountDoc.NgayTao,
                UpdatedAtUtc: accountDoc.NgayCapNhat),
            ActiveRoles: activeRoles,
            StaffProfile: staffProfile,
            PrivilegedPolicy: policy);
    }

    public async Task UpdateAccountContactAsync(
        string accountId,
        string? phoneNumber,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(accountId, nameof(accountId));
        var filter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<TaiKhoanDocument>.Update
            .Set(x => x.SoDienThoai, phoneNumber)
            .Set(x => x.NgayCapNhat, updatedAtUtc);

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

    public async Task UpdateLinkedStaffProfileAsync(
        string staffProfileId,
        string fullName,
        DateTime? birthDateUtc,
        string? gender,
        string? phoneNumber,
        string? address,
        string? note,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(staffProfileId, nameof(staffProfileId));
        var filter = Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<HoSoNhanSuDocument>.Update
            .Set(x => x.HoTen, fullName)
            .Set(x => x.NgaySinh, birthDateUtc)
            .Set(x => x.GioiTinh, gender)
            .Set(x => x.SoDienThoai, phoneNumber)
            .Set(x => x.DiaChi, address)
            .Set(x => x.GhiChu, note);

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.HoSoNhanSu.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.HoSoNhanSu.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        }
    }
}

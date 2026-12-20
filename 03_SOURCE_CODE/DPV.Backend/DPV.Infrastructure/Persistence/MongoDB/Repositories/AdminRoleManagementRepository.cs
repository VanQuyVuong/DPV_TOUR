using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Mappings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminRoleManagementRepository : IAdminRoleManagementRepository
{
    private const int DuplicateKeyErrorCode = 11000;
    private readonly MongoDbContext _context;

    public AdminRoleManagementRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string GenerateAssignmentId() => ObjectId.GenerateNewId().ToString();

    public string GenerateRoleHistoryId() => ObjectId.GenerateNewId().ToString();

    public async Task<IReadOnlyList<AdminRoleCatalogItemDto>> GetRoleCatalogAsync(
        DateTime utcNow,
        bool includePermissions,
        CancellationToken cancellationToken = default)
    {
        var session = MongoTransactionContext.CurrentSession;

        var roles = session is not null
            ? await _context.VaiTro.Find(session, Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken)
            : await _context.VaiTro.Find(Builders<VaiTroDocument>.Filter.Empty).ToListAsync(cancellationToken);

        if (roles.Count == 0)
        {
            return Array.Empty<AdminRoleCatalogItemDto>();
        }

        var activeAssignmentFilter = Builders<TaiKhoanVaiTroDocument>.Filter.Or(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
            Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow));

        var activeAssignments = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, activeAssignmentFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(activeAssignmentFilter).ToListAsync(cancellationToken);

        var activeAccountIds = new HashSet<ObjectId>();
        var distinctAssignedAccountIds = activeAssignments.Select(a => a.TaiKhoanId).Distinct().ToList();
        if (distinctAssignedAccountIds.Count > 0)
        {
            var activeAccountFilter = Builders<TaiKhoanDocument>.Filter.And(
                Builders<TaiKhoanDocument>.Filter.In(x => x.Id, distinctAssignedAccountIds),
                Builders<TaiKhoanDocument>.Filter.Eq(x => x.TrangThai, Account.ActiveStatus));

            var activeAccounts = session is not null
                ? await _context.TaiKhoan.Find(session, activeAccountFilter)
                    .Project(x => x.Id)
                    .ToListAsync(cancellationToken)
                : await _context.TaiKhoan.Find(activeAccountFilter)
                    .Project(x => x.Id)
                    .ToListAsync(cancellationToken);

            activeAccountIds = activeAccounts.ToHashSet();
        }

        var totalByRoleId = activeAssignments
            .GroupBy(a => a.VaiTroId)
            .ToDictionary(
                g => g.Key,
                g => (long)g.Select(a => a.TaiKhoanId).Distinct().Count());

        var activeByRoleId = activeAssignments
            .Where(a => activeAccountIds.Contains(a.TaiKhoanId))
            .GroupBy(a => a.VaiTroId)
            .ToDictionary(
                g => g.Key,
                g => (long)g.Select(a => a.TaiKhoanId).Distinct().Count());

        var permissionsByRoleId = new Dictionary<ObjectId, IReadOnlyList<AdminPermissionItemDto>>();
        if (includePermissions)
        {
            var rolePermissionLinks = session is not null
                ? await _context.VaiTroQuyen.Find(session, Builders<VaiTroQuyenDocument>.Filter.Empty).ToListAsync(cancellationToken)
                : await _context.VaiTroQuyen.Find(Builders<VaiTroQuyenDocument>.Filter.Empty).ToListAsync(cancellationToken);

            if (rolePermissionLinks.Count > 0)
            {
                var permissionIds = rolePermissionLinks.Select(l => l.QuyenId).Distinct().ToList();
                var permFilter = Builders<QuyenDocument>.Filter.In(x => x.Id, permissionIds);
                var permissions = session is not null
                    ? await _context.Quyen.Find(session, permFilter).ToListAsync(cancellationToken)
                    : await _context.Quyen.Find(permFilter).ToListAsync(cancellationToken);

                var permMap = permissions.ToDictionary(p => p.Id);
                permissionsByRoleId = rolePermissionLinks
                    .GroupBy(l => l.VaiTroId)
                    .ToDictionary(
                        g => g.Key,
                        g => (IReadOnlyList<AdminPermissionItemDto>)g
                            .Select(l => permMap.TryGetValue(l.QuyenId, out var p) ? p : null)
                            .Where(p => p is not null)
                            .Select(p => new AdminPermissionItemDto(
                                PermissionId: p!.Id.ToString(),
                                Code: p.MaQuyen,
                                Name: p.TenQuyen,
                                Group: p.NhomQuyen,
                                Description: p.MoTa))
                            .OrderBy(p => p.Group ?? string.Empty, StringComparer.Ordinal)
                            .ThenBy(p => p.Code, StringComparer.Ordinal)
                            .ToList());
            }
        }

        return roles
            .OrderBy(r => GetOfficialRoleSortOrder(r.MaVaiTro))
            .ThenBy(r => r.MaVaiTro, StringComparer.Ordinal)
            .Select(r => new AdminRoleCatalogItemDto(
                RoleId: r.Id.ToString(),
                RoleCode: r.MaVaiTro,
                RoleName: r.TenVaiTro,
                Description: r.MoTa,
                ActiveAccountCount: activeByRoleId.TryGetValue(r.Id, out var activeCnt) ? activeCnt : 0,
                TotalAssignedCount: totalByRoleId.TryGetValue(r.Id, out var totalCnt) ? totalCnt : 0,
                Permissions: permissionsByRoleId.TryGetValue(r.Id, out var perms)
                    ? perms
                    : Array.Empty<AdminPermissionItemDto>()))
            .ToList();
    }

    public async Task<AccountRoleAssignmentsDto?> GetAccountRoleAssignmentsAsync(
        string accountId,
        DateTime utcNow,
        int historyLimit,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId))
        {
            return null;
        }

        var session = MongoTransactionContext.CurrentSession;
        var accountFilter = Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountObjectId);
        var accountDoc = session is not null
            ? await _context.TaiKhoan.Find(session, accountFilter).FirstOrDefaultAsync(cancellationToken)
            : await _context.TaiKhoan.Find(accountFilter).FirstOrDefaultAsync(cancellationToken);

        if (accountDoc is null)
        {
            return null;
        }

        var activeFilter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountObjectId),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

        var activeDocs = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, activeFilter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(activeFilter).ToListAsync(cancellationToken);

        var historyFilter = Builders<LichSuVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountObjectId);
        var historySort = Builders<LichSuVaiTroDocument>.Sort
            .Descending(x => x.NgayTao)
            .Descending(x => x.Id);

        var historyFind = session is not null
            ? _context.LichSuVaiTro.Find(session, historyFilter)
            : _context.LichSuVaiTro.Find(historyFilter);

        var historyDocs = await historyFind
            .Sort(historySort)
            .Limit(historyLimit)
            .ToListAsync(cancellationToken);

        var roleIds = activeDocs.Select(a => a.VaiTroId)
            .Concat(historyDocs.Select(h => h.VaiTroId))
            .Distinct()
            .ToList();

        var roleMap = new Dictionary<ObjectId, VaiTroDocument>();
        if (roleIds.Count > 0)
        {
            var roleFilter = Builders<VaiTroDocument>.Filter.In(x => x.Id, roleIds);
            var roles = session is not null
                ? await _context.VaiTro.Find(session, roleFilter).ToListAsync(cancellationToken)
                : await _context.VaiTro.Find(roleFilter).ToListAsync(cancellationToken);

            roleMap = roles.ToDictionary(r => r.Id);
        }

        var actorIds = activeDocs
            .Where(a => a.NguoiGanId.HasValue)
            .Select(a => a.NguoiGanId!.Value)
            .Concat(historyDocs.Where(h => h.NguoiThucHienId.HasValue).Select(h => h.NguoiThucHienId!.Value))
            .Distinct()
            .ToList();

        var actorUsernameMap = await LoadUsernameMapAsync(actorIds, session, cancellationToken);

        var activeRoles = activeDocs
            .Where(a => roleMap.ContainsKey(a.VaiTroId))
            .Select(a =>
            {
                var role = roleMap[a.VaiTroId];
                var actorName = a.NguoiGanId.HasValue && actorUsernameMap.TryGetValue(a.NguoiGanId.Value, out var u)
                    ? u
                    : null;

                return new AccountActiveRoleItemDto(
                    AssignmentId: a.Id.ToString(),
                    RoleId: role.Id.ToString(),
                    RoleCode: role.MaVaiTro,
                    RoleName: role.TenVaiTro,
                    AssignedAtUtc: a.NgayGan,
                    EndsAtUtc: a.NgayKetThuc,
                    AssignedByAccountId: a.NguoiGanId?.ToString(),
                    AssignedByUsername: actorName,
                    Reason: a.LyDo);
            })
            .OrderBy(r => GetOfficialRoleSortOrder(r.RoleCode))
            .ThenBy(r => r.RoleCode, StringComparer.Ordinal)
            .ToList();

        var roleHistory = historyDocs
            .Select(h =>
            {
                roleMap.TryGetValue(h.VaiTroId, out var role);
                var performerName = h.NguoiThucHienId.HasValue && actorUsernameMap.TryGetValue(h.NguoiThucHienId.Value, out var u)
                    ? u
                    : null;

                return new AccountRoleHistoryItemDto(
                    HistoryId: h.Id.ToString(),
                    RoleId: h.VaiTroId.ToString(),
                    RoleCode: role?.MaVaiTro ?? string.Empty,
                    RoleName: role?.TenVaiTro ?? string.Empty,
                    Action: h.HanhDong,
                    StartedAtUtc: h.ThoiGianBatDau,
                    EndedAtUtc: h.ThoiGianKetThuc,
                    PerformedByAccountId: h.NguoiThucHienId?.ToString(),
                    PerformedByUsername: performerName,
                    Reason: h.LyDo,
                    CreatedAtUtc: h.NgayTao);
            })
            .ToList();

        return new AccountRoleAssignmentsDto(
            AccountId: accountDoc.Id.ToString(),
            Username: accountDoc.TenDangNhap,
            Email: accountDoc.Email,
            Status: accountDoc.TrangThai,
            ActiveRoles: activeRoles,
            RoleHistory: roleHistory);
    }

    public async Task<AccountRoleAssignment?> GetAssignmentAsync(
        string accountId,
        string roleId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId) ||
            !ObjectId.TryParse(roleId, out var roleObjectId))
        {
            return null;
        }

        var filter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountObjectId),
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.VaiTroId, roleObjectId));

        var session = MongoTransactionContext.CurrentSession;
        var doc = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, filter).FirstOrDefaultAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(filter).FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : MapToDomain(doc);
    }

    public async Task<IReadOnlyList<AccountRoleAssignment>> GetEffectiveAssignmentsByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId))
        {
            return Array.Empty<AccountRoleAssignment>();
        }

        var filter = Builders<TaiKhoanVaiTroDocument>.Filter.And(
            Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountObjectId),
            Builders<TaiKhoanVaiTroDocument>.Filter.Or(
                Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                Builders<TaiKhoanVaiTroDocument>.Filter.Gt(x => x.NgayKetThuc, utcNow)));

        var session = MongoTransactionContext.CurrentSession;
        var docs = session is not null
            ? await _context.TaiKhoanVaiTro.Find(session, filter).ToListAsync(cancellationToken)
            : await _context.TaiKhoanVaiTro.Find(filter).ToListAsync(cancellationToken);

        return docs.Select(MapToDomain).ToList();
    }

    public async Task CreateAssignmentAsync(
        AccountRoleAssignment assignment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);

        var doc = IdentityDocumentMapper.ToDocument(assignment);
        var session = MongoTransactionContext.CurrentSession;

        try
        {
            if (session is not null)
            {
                await _context.TaiKhoanVaiTro.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
            }
            else
            {
                await _context.TaiKhoanVaiTro.InsertOneAsync(doc, cancellationToken: cancellationToken);
            }
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == DuplicateKeyErrorCode)
        {
            throw new ConflictAppException(
                "ROLE_ALREADY_ASSIGNED",
                "Tài khoản đã có bản ghi gán vai trò này. Vui lòng thử lại.");
        }
    }

    public async Task ReactivateAssignmentAsync(
        AccountRoleAssignment assignment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assignment);

        var objectId = IdentityDocumentMapper.ParseObjectId(assignment.Id, nameof(assignment.Id));
        var assignedByOid = string.IsNullOrWhiteSpace(assignment.AssignedByAccountId)
            ? (ObjectId?)null
            : IdentityDocumentMapper.ParseObjectId(assignment.AssignedByAccountId, nameof(assignment.AssignedByAccountId));

        var filter = Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<TaiKhoanVaiTroDocument>.Update
            .Set(x => x.NgayGan, assignment.AssignedAtUtc)
            .Set(x => x.NgayKetThuc, assignment.EndedAtUtc)
            .Set(x => x.NguoiGanId, assignedByOid)
            .Set(x => x.LyDo, assignment.Reason);

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.TaiKhoanVaiTro.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoanVaiTro.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        }
    }

    public async Task EndAssignmentAsync(
        string assignmentId,
        DateTime endedAtUtc,
        CancellationToken cancellationToken = default)
    {
        var objectId = IdentityDocumentMapper.ParseObjectId(assignmentId, nameof(assignmentId));
        var filter = Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.Id, objectId);
        var update = Builders<TaiKhoanVaiTroDocument>.Update.Set(x => x.NgayKetThuc, endedAtUtc);

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.TaiKhoanVaiTro.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.TaiKhoanVaiTro.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        }
    }

    public async Task CreateRoleHistoryAsync(
        RoleHistoryEntry historyEntry,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(historyEntry);

        var doc = new LichSuVaiTroDocument
        {
            Id = IdentityDocumentMapper.ParseObjectId(historyEntry.Id, nameof(historyEntry.Id)),
            TaiKhoanId = IdentityDocumentMapper.ParseObjectId(historyEntry.AccountId, nameof(historyEntry.AccountId)),
            VaiTroId = IdentityDocumentMapper.ParseObjectId(historyEntry.RoleId, nameof(historyEntry.RoleId)),
            HanhDong = historyEntry.Action,
            ThoiGianBatDau = historyEntry.StartedAtUtc,
            ThoiGianKetThuc = historyEntry.EndedAtUtc,
            NguoiThucHienId = string.IsNullOrWhiteSpace(historyEntry.PerformedByAccountId)
                ? null
                : IdentityDocumentMapper.ParseObjectId(historyEntry.PerformedByAccountId, nameof(historyEntry.PerformedByAccountId)),
            LyDo = historyEntry.Reason,
            NgayTao = historyEntry.CreatedAtUtc
        };

        var session = MongoTransactionContext.CurrentSession;
        if (session is not null)
        {
            await _context.LichSuVaiTro.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.LichSuVaiTro.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }
    }

    private async Task<Dictionary<ObjectId, string>> LoadUsernameMapAsync(
        IReadOnlyList<ObjectId> accountIds,
        IClientSessionHandle? session,
        CancellationToken cancellationToken)
    {
        if (accountIds.Count == 0)
        {
            return new Dictionary<ObjectId, string>();
        }

        var filter = Builders<TaiKhoanDocument>.Filter.In(x => x.Id, accountIds);
        var find = session is not null
            ? _context.TaiKhoan.Find(session, filter)
            : _context.TaiKhoan.Find(filter);

        var rows = await find
            .Project(x => new { x.Id, x.TenDangNhap })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.Id, r => r.TenDangNhap);
    }

    private static AccountRoleAssignment MapToDomain(TaiKhoanVaiTroDocument doc) => new(
        id: doc.Id.ToString(),
        accountId: doc.TaiKhoanId.ToString(),
        roleId: doc.VaiTroId.ToString(),
        assignedAtUtc: doc.NgayGan,
        endedAtUtc: doc.NgayKetThuc,
        assignedByAccountId: doc.NguoiGanId?.ToString(),
        reason: doc.LyDo);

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
}

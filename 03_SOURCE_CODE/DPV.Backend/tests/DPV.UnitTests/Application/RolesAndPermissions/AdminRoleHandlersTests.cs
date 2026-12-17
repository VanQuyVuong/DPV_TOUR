using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.RolesAndPermissions.Commands;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Application.Features.RolesAndPermissions.Queries;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.RolesAndPermissions;

public sealed class AdminRoleHandlersTests
{
    [Fact]
    public async Task GetRoleCatalog_ReturnsOfficialRolesWithActiveCountsAndEmptyPermissionsWhenUnseeded()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        store.AddAccount("acc-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-5));
        store.AddAccount("acc-2", "locked_admin", "locked@dpv.local", Account.LockedStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-4));
        store.AddAccount("acc-3", "demo_hdv", "hdv@dpv.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow.AddDays(-3));

        var handler = new GetRoleCatalogQueryHandler(store, clock);
        var roles = await handler.HandleAsync(new GetRoleCatalogQuery(IncludePermissions: true));

        Assert.Equal(5, roles.Count);
        var adminRole = Assert.Single(roles, r => r.RoleCode == Role.AdminRoleCode);
        Assert.Equal(1, adminRole.ActiveAccountCount);
        Assert.Equal(2, adminRole.TotalAssignedCount);
        Assert.Empty(adminRole.Permissions);

        var hdvRole = Assert.Single(roles, r => r.RoleCode == Role.GuideRoleCode);
        Assert.Equal(1, hdvRole.ActiveAccountCount);
        Assert.Equal(1, hdvRole.TotalAssignedCount);
    }

    [Fact]
    public async Task GetAccountRoleAssignments_MissingAccount_Throws404()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var handler = new GetAccountRoleAssignmentsQueryHandler(store, clock);

        var ex = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetAccountRoleAssignmentsQuery("507f1f77bcf86cd799439099")));

        Assert.Equal(404, ex.StatusCode);
        Assert.Equal("ACCOUNT_NOT_FOUND", ex.ErrorCode);
    }

    [Fact]
    public async Task AssignRole_NewAndReactivated_UpdatesAssignmentWithoutDuplicatesAndWritesHistoryAndAudit()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin = store.AddAccount("acc-admin", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-10));
        var user = store.AddAccount("acc-user", "staff_01", "staff01@dpv.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow.AddDays(-5));

        var currentUser = new FakeCurrentUser(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var assignHandler = new AssignAccountRoleCommandHandler(currentUser, store, store, store, store, store, clock);
        var revokeHandler = new RevokeAccountRoleCommandHandler(currentUser, store, store, store, store, store, store, clock);

        // 1. Assign new role TRUONG_BAN
        var assign1 = await assignHandler.HandleAsync(new AssignAccountRoleCommand(
            AccountId: user.Id,
            RoleCode: "truong_ban",
            Reason: "Bổ nhiệm phụ trách ban nội địa",
            IpAddress: "127.0.0.1",
            CorrelationId: "corr-assign-1"));

        Assert.False(assign1.Reactivated);
        Assert.Equal(Role.DepartmentHeadRoleCode, assign1.RoleCode);
        Assert.Contains(Role.DepartmentHeadRoleCode, assign1.ActiveRoles);
        Assert.Contains(Role.GuideRoleCode, assign1.ActiveRoles);
        Assert.Single(store.RoleHistories);
        Assert.Equal(AdminAuditActions.AssignRole, store.RoleHistories[0].Action);
        Assert.Single(store.AuditLogs);
        Assert.Equal(AdminAuditActions.AssignRole, store.AuditLogs[0].Action);

        // 2. Revoke TRUONG_BAN (sets ngay_ket_thuc = utcNow)
        clock.AdvanceMinutes(5);
        var revoke1 = await revokeHandler.HandleAsync(new RevokeAccountRoleCommand(
            AccountId: user.Id,
            RoleCode: Role.DepartmentHeadRoleCode,
            Reason: "Hoàn thành nhiệm kỳ",
            IpAddress: "127.0.0.1",
            CorrelationId: "corr-revoke-1"));

        Assert.Equal(Role.DepartmentHeadRoleCode, revoke1.RevokedRoleCode);
        Assert.Equal([Role.GuideRoleCode], revoke1.RemainingActiveRoles);
        Assert.Equal(2, store.RoleHistories.Count);
        Assert.Equal(AdminAuditActions.RevokeRole, store.RoleHistories[1].Action);

        // 3. Re-assign TRUONG_BAN -> MUST reactivate existing assignment id (satisfies uq_tai_khoan_vai_tro)
        clock.AdvanceMinutes(5);
        var assign2 = await assignHandler.HandleAsync(new AssignAccountRoleCommand(
            AccountId: user.Id,
            RoleCode: Role.DepartmentHeadRoleCode,
            Reason: "Tái bổ nhiệm"));

        Assert.True(assign2.Reactivated);
        Assert.Equal(assign1.AssignmentId, assign2.AssignmentId);
        Assert.Equal(2, store.Assignments.Count(a => a.AccountId == user.Id)); // Still only HDV + TRUONG_BAN (no duplicate row)
        Assert.Equal(3, store.RoleHistories.Count);
        Assert.Equal(3, store.AuditLogs.Count);
    }

    [Fact]
    public async Task AssignRole_LockedAccount_Throws409AccountNotActive()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin = store.AddAccount("acc-admin", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        var locked = store.AddAccount("acc-locked", "locked_user", "locked@dpv.local", Account.LockedStatus, [Role.CustomerRoleCode], clock.UtcNow);

        var handler = new AssignAccountRoleCommandHandler(
            new FakeCurrentUser(true, admin.Id, admin.Email, [Role.AdminRoleCode]),
            store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new AssignAccountRoleCommand(locked.Id, Role.GuideRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("ACCOUNT_NOT_ACTIVE", ex.ErrorCode);
    }

    [Fact]
    public async Task AssignRole_AlreadyEffective_Throws409RoleAlreadyAssigned()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin = store.AddAccount("acc-admin", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        var user = store.AddAccount("acc-user", "hdv_01", "hdv@dpv.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);

        var handler = new AssignAccountRoleCommandHandler(
            new FakeCurrentUser(true, admin.Id, admin.Email, [Role.AdminRoleCode]),
            store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new AssignAccountRoleCommand(user.Id, Role.GuideRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("ROLE_ALREADY_ASSIGNED", ex.ErrorCode);
    }

    [Theory]
    [InlineData("", "HDV", null)]
    [InlineData("acc-1", "SUPER_ADMIN", null)]
    [InlineData("acc-1", "", null)]
    public async Task AssignRole_InvalidInput_Throws400ValidationError(string accountId, string roleCode, string? reason)
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var handler = new AssignAccountRoleCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "admin@dpv.local", [Role.AdminRoleCode]),
            store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new AssignAccountRoleCommand(accountId, roleCode, reason)));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task AssignRole_PastEndsAtUtc_Throws400ValidationError()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var handler = new AssignAccountRoleCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "admin@dpv.local", [Role.AdminRoleCode]),
            store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new AssignAccountRoleCommand("acc-1", Role.GuideRoleCode, EndsAtUtc: clock.UtcNow.AddMinutes(-1))));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task RevokeRole_SelfAdmin_Throws409CannotRevokeOwnAdminRole()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin1 = store.AddAccount("acc-admin-1", "admin1", "a1@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode, Role.ManagerRoleCode], clock.UtcNow);
        store.AddAccount("acc-admin-2", "admin2", "a2@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);

        var handler = new RevokeAccountRoleCommandHandler(
            new FakeCurrentUser(true, admin1.Id, admin1.Email, [Role.AdminRoleCode]),
            store, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RevokeAccountRoleCommand(admin1.Id, Role.AdminRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("CANNOT_REVOKE_OWN_ADMIN_ROLE", ex.ErrorCode);
    }

    [Fact]
    public async Task RevokeRole_LastActiveAdmin_Throws409CannotRevokeLastAdminRole()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var onlyAdmin = store.AddAccount("acc-admin-1", "admin1", "a1@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode, Role.ManagerRoleCode], clock.UtcNow);
        // Simulate actor with a different ID calling handler while only 1 active ADMIN remains in store
        var handler = new RevokeAccountRoleCommandHandler(
            new FakeCurrentUser(true, "acc-other-actor", "other@dpv.local", [Role.AdminRoleCode]),
            store, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RevokeAccountRoleCommand(onlyAdmin.Id, Role.AdminRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("CANNOT_REVOKE_LAST_ADMIN_ROLE", ex.ErrorCode);
    }

    [Fact]
    public async Task RevokeRole_LastRemainingRoleOnAccount_Throws409CannotRevokeLastRole()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin = store.AddAccount("acc-admin", "admin", "a@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        var user = store.AddAccount("acc-user", "user1", "u1@dpv.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);

        var handler = new RevokeAccountRoleCommandHandler(
            new FakeCurrentUser(true, admin.Id, admin.Email, [Role.AdminRoleCode]),
            store, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RevokeAccountRoleCommand(user.Id, Role.GuideRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("CANNOT_REVOKE_LAST_ROLE", ex.ErrorCode);
    }

    [Fact]
    public async Task RevokeRole_NotAssigned_Throws409RoleNotAssigned()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 8, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryRoleStore();
        var admin = store.AddAccount("acc-admin", "admin", "a@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        var user = store.AddAccount("acc-user", "user1", "u1@dpv.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);

        var handler = new RevokeAccountRoleCommandHandler(
            new FakeCurrentUser(true, admin.Id, admin.Email, [Role.AdminRoleCode]),
            store, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RevokeAccountRoleCommand(user.Id, Role.ManagerRoleCode)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("ROLE_NOT_ASSIGNED", ex.ErrorCode);
    }

    private sealed class FakeClock(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; private set; } = utcNow;
        public void AdvanceMinutes(int minutes) => UtcNow = UtcNow.AddMinutes(minutes);
    }

    private sealed class FakeCurrentUser(bool isAuthenticated, string? accountId, string? email, IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public string? AccountId { get; } = accountId;
        public string? Email { get; } = email;
        public IReadOnlyList<string> Roles { get; } = roles;
    }

    private sealed class InMemoryRoleStore :
        IAccountRepository,
        IRoleRepository,
        IAdminAccountRepository,
        IAdminRoleManagementRepository,
        ISystemAuditLogRepository,
        ITransactionUnitOfWork
    {
        private int _seq;
        public Dictionary<string, Account> Accounts { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, Role> RolesByCode { get; } = new(StringComparer.Ordinal)
        {
            [Role.AdminRoleCode] = new Role("role-admin", Role.AdminRoleCode, "Quản trị viên", "Quản lý toàn bộ hệ thống"),
            [Role.ManagerRoleCode] = new Role("role-mgr", Role.ManagerRoleCode, "Quản lý tổng", "Quản lý tổng thể"),
            [Role.DepartmentHeadRoleCode] = new Role("role-tb", Role.DepartmentHeadRoleCode, "Trưởng ban", "Quản lý một ban"),
            [Role.GuideRoleCode] = new Role("role-hdv", Role.GuideRoleCode, "Hướng dẫn viên", "Thực hiện tour"),
            [Role.CustomerRoleCode] = new Role("role-cus", Role.CustomerRoleCode, "Khách hàng", "Người sử dụng dịch vụ")
        };
        public List<AccountRoleAssignment> Assignments { get; } = [];
        public List<RoleHistoryEntry> RoleHistories { get; } = [];
        public List<SystemAuditLog> AuditLogs { get; } = [];

        public string GenerateId() => $"id-{++_seq}";
        public string GenerateAssignmentId() => $"asgn-{++_seq}";
        public string GenerateRoleHistoryId() => $"hist-{++_seq}";

        public Account AddAccount(string id, string username, string email, string status, IReadOnlyList<string> roles, DateTime createdAt)
        {
            var account = new Account(id, username, email, "HASH", status, true, null, 0, null, null, createdAt, createdAt);
            Accounts[id] = account;
            foreach (var code in roles)
            {
                var role = RolesByCode[code];
                Assignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), id, role.Id, createdAt));
            }
            return account;
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken ct = default) =>
            operation(ct);

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(Accounts.TryGetValue(accountId, out var a) ? a : null);

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail));

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.FirstOrDefault(a => a.Username == username));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.Any(a => a.Email == normalizedEmail));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.Any(a => a.Username == username));

        public Task CreateAsync(Account account, CancellationToken ct = default) { Accounts[account.Id] = account; return Task.CompletedTask; }
        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) { Accounts[account.Id] = account; return Task.CompletedTask; }

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) =>
            Task.FromResult(RolesByCode.TryGetValue(roleCode, out var r) ? r : null);

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default) { Assignments.Add(assignment); return Task.CompletedTask; }

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default)
        {
            var roleById = RolesByCode.Values.ToDictionary(r => r.Id);
            IReadOnlyList<string> result = Assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a => roleById[a.RoleId].Code)
                .Distinct(StringComparer.Ordinal)
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToList();
            return Task.FromResult(result);
        }

        public Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(AdminAccountQueryCriteria criteria, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task<long> CountActiveAccountsWithRoleAsync(string roleCode, DateTime utcNow, CancellationToken ct = default)
        {
            if (!RolesByCode.TryGetValue(roleCode, out var role)) return Task.FromResult(0L);
            var ids = Assignments.Where(a => a.RoleId == role.Id && a.IsEffective(utcNow)).Select(a => a.AccountId).Distinct();
            var count = ids.Count(id => Accounts.TryGetValue(id, out var acc) && acc.IsActive());
            return Task.FromResult((long)count);
        }

        public Task UpdateAdministrativeStatusAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public Task<IReadOnlyList<AdminRoleCatalogItemDto>> GetRoleCatalogAsync(DateTime utcNow, bool includePermissions, CancellationToken ct = default)
        {
            IReadOnlyList<AdminRoleCatalogItemDto> items = RolesByCode.Values
                .Select(r =>
                {
                    var assignedIds = Assignments.Where(a => a.RoleId == r.Id && a.IsEffective(utcNow)).Select(a => a.AccountId).Distinct().ToList();
                    var activeCnt = assignedIds.Count(id => Accounts.TryGetValue(id, out var acc) && acc.IsActive());
                    return new AdminRoleCatalogItemDto(r.Id, r.Code, r.Name, r.Description, activeCnt, assignedIds.Count, Array.Empty<AdminPermissionItemDto>());
                })
                .ToList();
            return Task.FromResult(items);
        }

        public Task<AccountRoleAssignmentsDto?> GetAccountRoleAssignmentsAsync(string accountId, DateTime utcNow, int historyLimit, CancellationToken ct = default)
        {
            if (!Accounts.TryGetValue(accountId, out var acc)) return Task.FromResult<AccountRoleAssignmentsDto?>(null);
            var roleById = RolesByCode.Values.ToDictionary(r => r.Id);
            var active = Assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a =>
                {
                    var r = roleById[a.RoleId];
                    return new AccountActiveRoleItemDto(a.Id, r.Id, r.Code, r.Name, a.AssignedAtUtc, a.EndedAtUtc, a.AssignedByAccountId, null, a.Reason);
                })
                .ToList();
            var hist = RoleHistories
                .Where(h => h.AccountId == accountId)
                .OrderByDescending(h => h.CreatedAtUtc)
                .Take(historyLimit)
                .Select(h =>
                {
                    var r = roleById[h.RoleId];
                    return new AccountRoleHistoryItemDto(h.Id, r.Id, r.Code, r.Name, h.Action, h.StartedAtUtc, h.EndedAtUtc, h.PerformedByAccountId, null, h.Reason, h.CreatedAtUtc);
                })
                .ToList();
            return Task.FromResult<AccountRoleAssignmentsDto?>(new AccountRoleAssignmentsDto(acc.Id, acc.Username, acc.Email, acc.Status, active, hist));
        }

        public Task<AccountRoleAssignment?> GetAssignmentAsync(string accountId, string roleId, CancellationToken ct = default) =>
            Task.FromResult(Assignments.FirstOrDefault(a => a.AccountId == accountId && a.RoleId == roleId));

        public Task<IReadOnlyList<AccountRoleAssignment>> GetEffectiveAssignmentsByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<AccountRoleAssignment>>(Assignments.Where(a => a.AccountId == accountId && a.IsEffective(utcNow)).ToList());

        public Task CreateAssignmentAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            if (Assignments.Any(a => a.AccountId == assignment.AccountId && a.RoleId == assignment.RoleId))
            {
                throw new ConflictAppException("ROLE_ALREADY_ASSIGNED", "Duplicate");
            }
            Assignments.Add(assignment);
            return Task.CompletedTask;
        }

        public Task ReactivateAssignmentAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            var idx = Assignments.FindIndex(a => a.Id == assignment.Id);
            if (idx >= 0) Assignments[idx] = assignment;
            return Task.CompletedTask;
        }

        public Task EndAssignmentAsync(string assignmentId, DateTime endedAtUtc, CancellationToken ct = default)
        {
            var idx = Assignments.FindIndex(a => a.Id == assignmentId);
            if (idx >= 0)
            {
                var old = Assignments[idx];
                Assignments[idx] = new AccountRoleAssignment(old.Id, old.AccountId, old.RoleId, old.AssignedAtUtc, endedAtUtc, old.AssignedByAccountId, old.Reason);
            }
            return Task.CompletedTask;
        }

        public Task CreateRoleHistoryAsync(RoleHistoryEntry historyEntry, CancellationToken ct = default)
        {
            RoleHistories.Add(historyEntry);
            return Task.CompletedTask;
        }

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default)
        {
            AuditLogs.Add(auditLog);
            return Task.CompletedTask;
        }
    }
}

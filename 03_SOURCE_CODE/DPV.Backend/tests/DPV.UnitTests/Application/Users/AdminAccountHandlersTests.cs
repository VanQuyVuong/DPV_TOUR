using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Users;

public sealed class AdminAccountHandlersTests
{
    [Fact]
    public async Task GetAccounts_ValidFiltersAndPaging_NormalizesAndReturnsPagedResult()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        store.AddAccount("acc-1", "demo_admin", "demo.admin@dpv-tour.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-2));
        store.AddAccount("acc-2", "demo_hdv", "demo.hdv@dpv-tour.local", Account.LockedStatus, [Role.GuideRoleCode], clock.UtcNow.AddDays(-1));
        store.AddAccount("acc-3", "khach_a", "khach.a@dpv-tour.local", Account.ActiveStatus, [Role.CustomerRoleCode], clock.UtcNow);

        var handler = new GetAccountsQueryHandler(store, clock);

        var result = await handler.HandleAsync(new GetAccountsQuery(
            Search: "  hdv ",
            RoleCode: " hdv ",
            Status: " da_khoa ",
            Page: 1,
            PageSize: 10));

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Single(result.Items);
        Assert.Equal("demo_hdv", result.Items[0].Username);
        Assert.Equal(Account.LockedStatus, result.Items[0].Status);
        Assert.Equal([Role.GuideRoleCode], result.Items[0].Roles);
    }

    [Theory]
    [InlineData(0, 20, null, null)]
    [InlineData(1, 0, null, null)]
    [InlineData(1, 101, null, null)]
    [InlineData(1, 20, "SUPER_ADMIN", null)]
    [InlineData(1, 20, null, "BI_KHOA")]
    public async Task GetAccounts_InvalidQueryParams_ThrowsValidationError(
        int page,
        int pageSize,
        string? roleCode,
        string? status)
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var handler = new GetAccountsQueryHandler(store, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new GetAccountsQuery(null, roleCode, status, page, pageSize)));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task GetAccountDetail_ExistingAccount_ReturnsDetailWithRolesAndLinkedProfile()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        store.AddAccount("acc-staff", "demo_hdv", "demo.hdv@dpv-tour.local", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);
        store.StaffProfiles["acc-staff"] = new LinkedStaffProfileSummaryDto(
            StaffProfileId: "staff-1",
            StaffCode: "NS-001",
            FullName: "Nguyen Van Huong Dan",
            PhoneNumber: "0901234567",
            Status: "DANG_LAM_VIEC",
            JoinedAtUtc: clock.UtcNow.AddMonths(-6));

        var handler = new GetAccountDetailQueryHandler(store, clock);
        var detail = await handler.HandleAsync(new GetAccountDetailQuery("acc-staff"));

        Assert.Equal("acc-staff", detail.AccountId);
        Assert.Equal("demo_hdv", detail.Username);
        Assert.Single(detail.ActiveRoles);
        Assert.Equal(Role.GuideRoleCode, detail.ActiveRoles[0].RoleCode);
        Assert.NotNull(detail.StaffProfile);
        Assert.Equal("NS-001", detail.StaffProfile.StaffCode);
        Assert.Null(detail.CustomerProfile);
    }

    [Fact]
    public async Task GetAccountDetail_NotFound_Throws404()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var handler = new GetAccountDetailQueryHandler(store, clock);

        var ex = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetAccountDetailQuery("missing-id")));

        Assert.Equal(404, ex.StatusCode);
        Assert.Equal("ACCOUNT_NOT_FOUND", ex.ErrorCode);
    }

    [Fact]
    public async Task UpdateAccountStatus_LockActiveUser_UpdatesStatusPreservesTempLockoutAndWritesAuditLog()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin = store.AddAccount("admin-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-5));
        var tempLockedUntil = clock.UtcNow.AddMinutes(10);
        store.AddAccount(
            "user-1",
            "khach_01",
            "khach01@dpv.local",
            Account.ActiveStatus,
            [Role.CustomerRoleCode],
            clock.UtcNow.AddDays(-1),
            failedLoginCount: 3,
            lockedUntilUtc: tempLockedUntil);

        var currentUser = new FakeCurrentUserService(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var result = await handler.HandleAsync(new UpdateAccountStatusCommand(
            AccountId: "user-1",
            Status: Account.LockedStatus,
            Reason: "  Vi phạm điều khoản đặt tour  ",
            IpAddress: "127.0.0.1",
            CorrelationId: "trace-lock-1"));

        Assert.Equal("user-1", result.AccountId);
        Assert.Equal(Account.ActiveStatus, result.PreviousStatus);
        Assert.Equal(Account.LockedStatus, result.Status);
        Assert.Equal(3, result.FailedLoginCount);
        Assert.Equal(tempLockedUntil, result.LockedUntilUtc);
        Assert.Equal(1, store.CommittedTransactions);

        var updated = await store.GetByIdAsync("user-1");
        Assert.NotNull(updated);
        Assert.Equal(Account.LockedStatus, updated.Status);

        var audit = Assert.Single(store.AuditLogs);
        Assert.Equal(result.AuditLogId, audit.Id);
        Assert.Equal(admin.Id, audit.ActorAccountId);
        Assert.Equal(SystemAuditLog.ActionLockAccount, audit.Action);
        Assert.Equal("TAI_KHOAN", audit.TableName);
        Assert.Equal("user-1", audit.RecordId);
        Assert.Equal("TAI_KHOAN", audit.ResourceType);
        Assert.Equal("user-1", audit.ResourceId);
        Assert.Equal("127.0.0.1", audit.IpAddress);
        Assert.Equal("trace-lock-1", audit.CorrelationId);
        Assert.Equal(SystemAuditLog.ResultSuccess, audit.Result);
        Assert.Equal(Account.ActiveStatus, audit.OldData?["trang_thai"]);
        Assert.Equal(Account.LockedStatus, audit.NewData?["trang_thai"]);
        Assert.Equal("Vi phạm điều khoản đặt tour", audit.NewData?["ly_do"]);
        Assert.False(audit.OldData?.ContainsKey("password_hash") ?? false);
        Assert.False(audit.NewData?.ContainsKey("password_hash") ?? false);
    }

    [Fact]
    public async Task UpdateAccountStatus_UnlockAccount_ResetsFailedAttemptsAndClearsTempLockoutAndWritesAudit()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin = store.AddAccount("admin-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow.AddDays(-5));
        store.AddAccount(
            "user-2",
            "khach_02",
            "khach02@dpv.local",
            Account.LockedStatus,
            [Role.CustomerRoleCode],
            clock.UtcNow.AddDays(-1),
            failedLoginCount: 5,
            lockedUntilUtc: clock.UtcNow.AddMinutes(12));

        var currentUser = new FakeCurrentUserService(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var result = await handler.HandleAsync(new UpdateAccountStatusCommand(
            AccountId: "user-2",
            Status: Account.ActiveStatus,
            Reason: "Đã xác minh chủ tài khoản"));

        Assert.Equal(Account.LockedStatus, result.PreviousStatus);
        Assert.Equal(Account.ActiveStatus, result.Status);
        Assert.Equal(0, result.FailedLoginCount);
        Assert.Null(result.LockedUntilUtc);

        var updated = await store.GetByIdAsync("user-2");
        Assert.NotNull(updated);
        Assert.Equal(Account.ActiveStatus, updated.Status);
        Assert.Equal(0, updated.FailedLoginCount);
        Assert.Null(updated.LockedUntilUtc);

        var audit = Assert.Single(store.AuditLogs);
        Assert.Equal(SystemAuditLog.ActionUnlockAccount, audit.Action);
        Assert.Equal(Account.LockedStatus, audit.OldData?["trang_thai"]);
        Assert.Equal(Account.ActiveStatus, audit.NewData?["trang_thai"]);
        Assert.Equal("Đã xác minh chủ tài khoản", audit.NewData?["ly_do"]);
    }

    [Fact]
    public async Task UpdateAccountStatus_SelfLock_Throws409CannotLockSelfWithoutMutationOrAudit()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin = store.AddAccount("admin-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        store.AddAccount("admin-2", "demo_admin_2", "admin2@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);

        var currentUser = new FakeCurrentUserService(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateAccountStatusCommand(admin.Id, Account.LockedStatus)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("CANNOT_LOCK_SELF", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);
        Assert.Equal(Account.ActiveStatus, (await store.GetByIdAsync(admin.Id))!.Status);
    }

    [Fact]
    public async Task UpdateAccountStatus_LockLastActiveAdmin_Throws409CannotLockLastAdmin()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        // Actor is a different ID simulating another authorized caller attempting to lock the sole active ADMIN.
        store.AddAccount("admin-sole", "sole_admin", "sole@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        store.AddAccount("admin-locked", "locked_admin", "locked@dpv.local", Account.LockedStatus, [Role.AdminRoleCode], clock.UtcNow);

        var currentUser = new FakeCurrentUserService(true, "actor-other", "actor@dpv.local", [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateAccountStatusCommand("admin-sole", Account.LockedStatus)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("CANNOT_LOCK_LAST_ADMIN", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);
        Assert.Equal(Account.ActiveStatus, (await store.GetByIdAsync("admin-sole"))!.Status);
    }

    [Fact]
    public async Task UpdateAccountStatus_LockSecondAdminWhenAnotherActiveAdminExists_Succeeds()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin1 = store.AddAccount("admin-1", "demo_admin_1", "admin1@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        store.AddAccount("admin-2", "demo_admin_2", "admin2@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);

        var currentUser = new FakeCurrentUserService(true, admin1.Id, admin1.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var result = await handler.HandleAsync(new UpdateAccountStatusCommand("admin-2", Account.LockedStatus, "Chuyển công tác"));

        Assert.Equal(Account.LockedStatus, result.Status);
        Assert.Single(store.AuditLogs);
    }

    [Fact]
    public async Task UpdateAccountStatus_UnchangedStatus_Throws409()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin = store.AddAccount("admin-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        store.AddAccount("user-1", "khach_01", "khach01@dpv.local", Account.ActiveStatus, [Role.CustomerRoleCode], clock.UtcNow);

        var currentUser = new FakeCurrentUserService(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateAccountStatusCommand("user-1", Account.ActiveStatus)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("ACCOUNT_STATUS_UNCHANGED", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);
    }

    [Theory]
    [InlineData("NGUNG_HOAT_DONG", Account.ActiveStatus)]
    [InlineData("CHO_XAC_THUC", Account.LockedStatus)]
    public async Task UpdateAccountStatus_UnsupportedSourceStatus_Throws409AndPreservesLockoutAndWritesNoAudit(
        string sourceStatus,
        string targetStatus)
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        var admin = store.AddAccount("admin-1", "demo_admin", "admin@dpv.local", Account.ActiveStatus, [Role.AdminRoleCode], clock.UtcNow);
        var lockedUntil = clock.UtcNow.AddMinutes(10);
        store.AddAccount(
            "user-legacy",
            "legacy_user",
            "legacy@dpv.local",
            sourceStatus,
            [Role.CustomerRoleCode],
            clock.UtcNow.AddDays(-2),
            failedLoginCount: 4,
            lockedUntilUtc: lockedUntil);

        var currentUser = new FakeCurrentUserService(true, admin.Id, admin.Email, [Role.AdminRoleCode]);
        var handler = new UpdateAccountStatusCommandHandler(currentUser, store, store, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateAccountStatusCommand("user-legacy", targetStatus, "Attempt invalid transition")));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("INVALID_ACCOUNT_STATUS_TRANSITION", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);

        var untouched = await store.GetByIdAsync("user-legacy");
        Assert.NotNull(untouched);
        Assert.Equal(sourceStatus, untouched.Status);
        Assert.Equal(4, untouched.FailedLoginCount);
        Assert.Equal(lockedUntil, untouched.LockedUntilUtc);
    }

    [Fact]
    public void AccountDomain_ApplyAdministrativeStatus_WithInvalidSourceStatus_ThrowsInvalidOperationException()
    {
        var utcNow = new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc);
        var account = new Account(
            id: "acc-legacy",
            username: "legacy",
            email: "legacy@dpv.local",
            passwordHash: "HASH",
            status: "NGUNG_HOAT_DONG",
            isEmailVerified: true,
            phoneNumber: null,
            failedLoginCount: 3,
            lockedUntilUtc: utcNow.AddMinutes(5),
            lastLoginAtUtc: null,
            createdAtUtc: utcNow.AddDays(-1),
            updatedAtUtc: utcNow.AddDays(-1));

        Assert.False(account.CanTransitionAdministrativeStatusTo(Account.ActiveStatus));
        Assert.Throws<InvalidOperationException>(() => account.ApplyAdministrativeStatus(Account.ActiveStatus, utcNow));
        Assert.Equal("NGUNG_HOAT_DONG", account.Status);
        Assert.Equal(3, account.FailedLoginCount);
        Assert.NotNull(account.LockedUntilUtc);
    }

    [Fact]
    public async Task UpdateAccountStatus_InvalidStatusOrUnauthenticated_ThrowsExpectedErrors()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAdminAccountStore();
        store.AddAccount("user-1", "khach_01", "khach01@dpv.local", Account.ActiveStatus, [Role.CustomerRoleCode], clock.UtcNow);

        var anonHandler = new UpdateAccountStatusCommandHandler(
            new FakeCurrentUserService(false, null, null, []),
            store, store, store, store, store, clock);

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            anonHandler.HandleAsync(new UpdateAccountStatusCommand("user-1", Account.LockedStatus)));

        var adminHandler = new UpdateAccountStatusCommandHandler(
            new FakeCurrentUserService(true, "admin-1", "admin@dpv.local", [Role.AdminRoleCode]),
            store, store, store, store, store, clock);

        await Assert.ThrowsAsync<ValidationAppException>(() =>
            adminHandler.HandleAsync(new UpdateAccountStatusCommand("user-1", "INVALID_STATUS")));

        await Assert.ThrowsAsync<ValidationAppException>(() =>
            adminHandler.HandleAsync(new UpdateAccountStatusCommand("user-1", Account.LockedStatus, new string('x', 501))));
    }

    private sealed class FakeDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
    }

    private sealed class FakeCurrentUserService(
        bool isAuthenticated,
        string? accountId,
        string? email,
        IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public string? AccountId { get; } = accountId;
        public string? Email { get; } = email;
        public IReadOnlyList<string> Roles { get; } = roles;
    }

    private sealed class InMemoryAdminAccountStore :
        IAccountRepository,
        IRoleRepository,
        IAdminAccountRepository,
        ISystemAuditLogRepository,
        ITransactionUnitOfWork
    {
        private int _seq;
        public Dictionary<string, Account> Accounts { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, IReadOnlyList<string>> RolesByAccountId { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, LinkedStaffProfileSummaryDto> StaffProfiles { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, LinkedCustomerProfileSummaryDto> CustomerProfiles { get; } = new(StringComparer.Ordinal);
        public List<SystemAuditLog> AuditLogs { get; } = [];
        public int CommittedTransactions { get; private set; }

        public Account AddAccount(
            string id,
            string username,
            string email,
            string status,
            IReadOnlyList<string> roles,
            DateTime createdAtUtc,
            int failedLoginCount = 0,
            DateTime? lockedUntilUtc = null)
        {
            var account = new Account(
                id: id,
                username: username,
                email: email,
                passwordHash: "HASHED_SECRET_NEVER_EXPOSED",
                status: status,
                isEmailVerified: true,
                phoneNumber: null,
                failedLoginCount: failedLoginCount,
                lockedUntilUtc: lockedUntilUtc,
                lastLoginAtUtc: null,
                createdAtUtc: createdAtUtc,
                updatedAtUtc: createdAtUtc);

            Accounts[id] = account;
            RolesByAccountId[id] = roles;
            return account;
        }

        public string GenerateId() => $"id-{Interlocked.Increment(ref _seq)}";
        public string GenerateAssignmentId() => $"asg-{Interlocked.Increment(ref _seq)}";

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(Accounts.TryGetValue(accountId, out var acc) ? acc : null);

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail));

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.FirstOrDefault(a => a.Username == username));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.Any(a => a.Email == normalizedEmail));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Values.Any(a => a.Username == username));

        public Task CreateAsync(Account account, CancellationToken ct = default)
        {
            Accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default)
        {
            Accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) =>
            Task.FromResult<Role?>(new Role($"role-{roleCode}", roleCode, roleCode));

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default) =>
            Task.CompletedTask;

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default) =>
            Task.FromResult(RolesByAccountId.TryGetValue(accountId, out var roles) ? roles : Array.Empty<string>());

        public Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(
            AdminAccountQueryCriteria criteria,
            CancellationToken ct = default)
        {
            var query = Accounts.Values.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(criteria.Status))
            {
                query = query.Where(a => a.Status == criteria.Status);
            }

            if (!string.IsNullOrWhiteSpace(criteria.Search))
            {
                query = query.Where(a =>
                    a.Username.Contains(criteria.Search, StringComparison.OrdinalIgnoreCase) ||
                    a.Email.Contains(criteria.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(criteria.RoleCode))
            {
                query = query.Where(a =>
                    RolesByAccountId.TryGetValue(a.Id, out var roles) &&
                    roles.Contains(criteria.RoleCode, StringComparer.Ordinal));
            }

            var ordered = query.OrderByDescending(a => a.CreatedAtUtc).ToList();
            var pageItems = ordered
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize)
                .Select(a =>
                {
                    var tempLocked = a.IsLocked(criteria.UtcNow);
                    return new AdminAccountSummaryDto(
                        AccountId: a.Id,
                        Username: a.Username,
                        Email: a.Email,
                        Status: a.Status,
                        EmailVerified: a.IsEmailVerified,
                        PhoneNumber: a.PhoneNumber,
                        Roles: RolesByAccountId.TryGetValue(a.Id, out var roles) ? roles : Array.Empty<string>(),
                        IsTemporarilyLocked: tempLocked,
                        LockedUntilUtc: tempLocked ? a.LockedUntilUtc : null,
                        LastLoginAtUtc: a.LastLoginAtUtc,
                        CreatedAtUtc: a.CreatedAtUtc,
                        UpdatedAtUtc: a.UpdatedAtUtc);
                })
                .ToList();

            return Task.FromResult(new PagedResult<AdminAccountSummaryDto>(
                Items: pageItems,
                TotalCount: ordered.Count,
                Page: criteria.Page,
                PageSize: criteria.PageSize));
        }

        public Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            if (!Accounts.TryGetValue(accountId, out var a))
            {
                return Task.FromResult<AdminAccountDetailDto?>(null);
            }

            var roles = (RolesByAccountId.TryGetValue(a.Id, out var roleCodes) ? roleCodes : Array.Empty<string>())
                .Select(code => new AdminAccountRoleDto(code, code, a.CreatedAtUtc, null))
                .ToList();

            var tempLocked = a.IsLocked(utcNow);
            StaffProfiles.TryGetValue(a.Id, out var staffProfile);
            CustomerProfiles.TryGetValue(a.Id, out var customerProfile);

            return Task.FromResult<AdminAccountDetailDto?>(new AdminAccountDetailDto(
                AccountId: a.Id,
                Username: a.Username,
                Email: a.Email,
                Status: a.Status,
                EmailVerified: a.IsEmailVerified,
                PhoneNumber: a.PhoneNumber,
                FailedLoginCount: a.FailedLoginCount,
                IsTemporarilyLocked: tempLocked,
                LockedUntilUtc: tempLocked ? a.LockedUntilUtc : null,
                LastLoginAtUtc: a.LastLoginAtUtc,
                CreatedAtUtc: a.CreatedAtUtc,
                UpdatedAtUtc: a.UpdatedAtUtc,
                ActiveRoles: roles,
                StaffProfile: staffProfile,
                CustomerProfile: customerProfile));
        }

        public Task<long> CountActiveAccountsWithRoleAsync(
            string roleCode,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            var count = Accounts.Values.LongCount(a =>
                a.IsActive() &&
                RolesByAccountId.TryGetValue(a.Id, out var roles) &&
                roles.Contains(roleCode, StringComparer.Ordinal));

            return Task.FromResult(count);
        }

        public Task UpdateAdministrativeStatusAsync(Account account, CancellationToken ct = default)
        {
            Accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default)
        {
            AuditLogs.Add(auditLog);
            return Task.CompletedTask;
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default)
        {
            var result = await operation(ct);
            CommittedTransactions++;
            return result;
        }
    }
}

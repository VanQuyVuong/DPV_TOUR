using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Contracts.Users.Requests;
using DPV_BACKEND.Contracts.Users.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class AdminAccountsEndpointsTests : IClassFixture<AdminAccountsEndpointsTests.AdminAccountsApiFactory>
{
    private readonly AdminAccountsApiFactory _factory;

    public AdminAccountsEndpointsTests(AdminAccountsApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAllAdm01Endpoints_Return401()
    {
        using var client = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/accounts")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/accounts/507f1f77bcf86cd799439011")).StatusCode);

        using var patchReq = new HttpRequestMessage(HttpMethod.Patch, "/api/v1/admin/accounts/507f1f77bcf86cd799439011/status")
        {
            Content = JsonContent.Create(new UpdateAccountStatusRequest(Account.LockedStatus, "Test"))
        };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(patchReq)).StatusCode);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm01_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm01_tb")]
    [InlineData(Role.GuideRoleCode, "adm01_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm01_cus")]
    public async Task NonAdminRoles_ToAllAdm01Endpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        var accountId = _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        using (var listReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/admin/accounts", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(listReq)).StatusCode);
        }

        using (var detailReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/admin/accounts/{accountId}", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(detailReq)).StatusCode);
        }

        using (var patchReq = CreateAuthorizedRequest(HttpMethod.Patch, $"/api/v1/admin/accounts/{accountId}/status", token))
        {
            patchReq.Content = JsonContent.Create(new UpdateAccountStatusRequest(Account.LockedStatus, "No permission"));
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(patchReq)).StatusCode);
        }
    }

    [Fact]
    public async Task AdminAccountLifecycle_ListDetailLockRevokesActiveJwtUnlockRestoresAccess_AndAuditLoggedWithoutSecrets()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var adminUsername = $"adm01_admin_{suffix}";
        var customerUsername = $"adm01_cus_{suffix}";
        var adminId = _factory.SeedAccount(adminUsername, $"{adminUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var customerId = _factory.SeedAccount(customerUsername, $"{customerUsername}@dpv.local", "CustomerPass1", [Role.CustomerRoleCode]);
        _factory.SeedCustomerProfile(customerId, $"KH-{suffix}", "Khach Hang Demo", "0909000111");

        var adminToken = await LoginAndGetTokenAsync(client, adminUsername, "AdminPass1");
        var customerToken = await LoginAndGetTokenAsync(client, customerUsername, "CustomerPass1");

        // 1. List accounts with search & role filter — never exposes password_hash
        using (var listReq = CreateAuthorizedRequest(
                   HttpMethod.Get,
                   $"/api/v1/admin/accounts?search={customerUsername}&role=KHACH_HANG&status=HOAT_DONG&page=1&pageSize=10",
                   adminToken))
        {
            var listRes = await client.SendAsync(listReq);
            Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);

            var rawList = await listRes.Content.ReadAsStringAsync();
            Assert.DoesNotContain("passwordHash", rawList, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("password_hash", rawList, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("CustomerPass1", rawList, StringComparison.Ordinal);

            var paged = await listRes.Content.ReadFromJsonAsync<PagedAccountsResponse>();
            Assert.NotNull(paged);
            Assert.Equal(1, paged.TotalCount);
            Assert.Single(paged.Items);
            Assert.Equal(customerId, paged.Items[0].AccountId);
            Assert.Equal([Role.CustomerRoleCode], paged.Items[0].Roles);
            Assert.NotNull(paged.Items[0].DepartmentAssignments);
            Assert.Empty(paged.Items[0].DepartmentAssignments!);
        }

        // 2. Get detail with linked customer profile — never exposes password_hash
        using (var detailReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/admin/accounts/{customerId}", adminToken))
        {
            var detailRes = await client.SendAsync(detailReq);
            Assert.Equal(HttpStatusCode.OK, detailRes.StatusCode);

            var rawDetail = await detailRes.Content.ReadAsStringAsync();
            Assert.DoesNotContain("passwordHash", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("password_hash", rawDetail, StringComparison.OrdinalIgnoreCase);

            var detail = await detailRes.Content.ReadFromJsonAsync<AdminAccountDetailResponse>();
            Assert.NotNull(detail);
            Assert.Equal(customerUsername, detail.Username);
            Assert.NotNull(detail.CustomerProfile);
            Assert.Equal($"KH-{suffix}", detail.CustomerProfile.CustomerCode);
            Assert.Null(detail.StaffProfile);
        }

        // 3. Unknown ID returns 404 ACCOUNT_NOT_FOUND
        using (var missingReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/admin/accounts/507f1f77bcf86cd799439099", adminToken))
        {
            var missingRes = await client.SendAsync(missingReq);
            Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);
            var err = await missingRes.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("ACCOUNT_NOT_FOUND", err?.Code);
        }

        // 4. Self-lock returns 409 CANNOT_LOCK_SELF
        using (var selfLockReq = CreateAuthorizedRequest(HttpMethod.Patch, $"/api/v1/admin/accounts/{adminId}/status", adminToken))
        {
            selfLockReq.Content = JsonContent.Create(new UpdateAccountStatusRequest(Account.LockedStatus, "Self lock"));
            var selfLockRes = await client.SendAsync(selfLockReq);
            Assert.Equal(HttpStatusCode.Conflict, selfLockRes.StatusCode);
            var err = await selfLockRes.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("CANNOT_LOCK_SELF", err?.Code);
        }

        // 5. Lock customer -> 200 OK + Audit log recorded + Customer's existing JWT immediately rejected
        using (var lockReq = CreateAuthorizedRequest(HttpMethod.Patch, $"/api/v1/admin/accounts/{customerId}/status", adminToken))
        {
            lockReq.Content = JsonContent.Create(new UpdateAccountStatusRequest(Account.LockedStatus, "Tạm khóa kiểm tra gian lận"));
            var lockRes = await client.SendAsync(lockReq);
            Assert.Equal(HttpStatusCode.OK, lockRes.StatusCode);

            var lockedBody = await lockRes.Content.ReadFromJsonAsync<UpdateAccountStatusResponse>();
            Assert.NotNull(lockedBody);
            Assert.Equal(Account.ActiveStatus, lockedBody.PreviousStatus);
            Assert.Equal(Account.LockedStatus, lockedBody.Status);
            Assert.False(string.IsNullOrWhiteSpace(lockedBody.AuditLogId));

            var audit = _factory.GetAuditLogs().Single(a => a.Id == lockedBody.AuditLogId);
            Assert.Equal(SystemAuditLog.ActionLockAccount, audit.Action);
            Assert.Equal(adminId, audit.ActorAccountId);
            Assert.Equal(customerId, audit.RecordId);
            Assert.Equal("Tạm khóa kiểm tra gian lận", audit.NewData?["ly_do"]);
        }

        // Existing customer JWT is immediately blocked on /me and /workspaces/khach-hang
        using (var meReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/auth/me", customerToken))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(meReq)).StatusCode);
        }

        using (var wsReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/workspaces/khach-hang", customerToken))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(wsReq)).StatusCode);
        }

        // New login while administratively locked returns 403 ACCOUNT_NOT_ACTIVE
        var blockedLoginRes = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(customerUsername, "CustomerPass1"));
        Assert.Equal(HttpStatusCode.Forbidden, blockedLoginRes.StatusCode);
        var blockedErr = await blockedLoginRes.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal("ACCOUNT_NOT_ACTIVE", blockedErr?.Code);

        // 6. Unlock customer -> 200 OK + Audit log recorded + Login restored
        using (var unlockReq = CreateAuthorizedRequest(HttpMethod.Patch, $"/api/v1/admin/accounts/{customerId}/status", adminToken))
        {
            unlockReq.Content = JsonContent.Create(new UpdateAccountStatusRequest(Account.ActiveStatus, "Đã hoàn tất xác minh"));
            var unlockRes = await client.SendAsync(unlockReq);
            Assert.Equal(HttpStatusCode.OK, unlockRes.StatusCode);

            var unlockedBody = await unlockRes.Content.ReadFromJsonAsync<UpdateAccountStatusResponse>();
            Assert.NotNull(unlockedBody);
            Assert.Equal(Account.LockedStatus, unlockedBody.PreviousStatus);
            Assert.Equal(Account.ActiveStatus, unlockedBody.Status);
            Assert.Equal(0, unlockedBody.FailedLoginCount);
            Assert.Null(unlockedBody.LockedUntilUtc);
        }

        var restoredLoginRes = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(customerUsername, "CustomerPass1"));
        Assert.Equal(HttpStatusCode.OK, restoredLoginRes.StatusCode);
    }

    [Fact]
    public async Task InvalidQueryAndStatusPayload_Return400ValidationError()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminUsername = $"adm01_val_{suffix}";
        var targetId = _factory.SeedAccount($"adm01_tgt_{suffix}", $"adm01_tgt_{suffix}@dpv.local", "StrongPass1", [Role.CustomerRoleCode]);
        _factory.SeedAccount(adminUsername, $"{adminUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var adminToken = await LoginAndGetTokenAsync(client, adminUsername, "AdminPass1");

        using (var badQueryReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/admin/accounts?status=UNKNOWN&page=0", adminToken))
        {
            var res = await client.SendAsync(badQueryReq);
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            var err = await res.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("VALIDATION_ERROR", err?.Code);
        }

        using (var badPatchReq = CreateAuthorizedRequest(HttpMethod.Patch, $"/api/v1/admin/accounts/{targetId}/status", adminToken))
        {
            badPatchReq.Content = JsonContent.Create(new UpdateAccountStatusRequest("DELETED"));
            var res = await client.SendAsync(badPatchReq);
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            var err = await res.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("VALIDATION_ERROR", err?.Code);
        }
    }

    [Fact]
    public async Task PatchStatus_LockLastActiveAdmin_Returns409CannotLockLastAdmin_KeepsTargetActive_AndWritesNoAuditLog()
    {
        await using var isolatedFactory = new AdminAccountsApiFactory();
        using var client = isolatedFactory.CreateClient();

        var actorAdminId = isolatedFactory.SeedAccount("last_adm_actor", "last.adm.actor@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var targetAdminId = isolatedFactory.SeedAccount("last_adm_target", "last.adm.target@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        isolatedFactory.SeedAccountWithCustomState(
            "already_locked_adm",
            "locked.adm@dpv.local",
            "AdminPass1",
            [Role.AdminRoleCode],
            Account.LockedStatus);

        var actorToken = await LoginAndGetTokenAsync(client, "last_adm_actor", "AdminPass1");

        // Simulate concurrent lock of actorAdmin right after RequireAdminPolicy succeeds
        // and just before UpdateAccountStatusCommandHandler enters its transaction,
        // leaving targetAdmin as the sole active ADMIN in the system.
        isolatedFactory.SetBeforeNextTransactionHook(() =>
        {
            isolatedFactory.ForceAccountStatus(actorAdminId, Account.LockedStatus);
        });

        using var lockLastAdminReq = CreateAuthorizedRequest(
            HttpMethod.Patch,
            $"/api/v1/admin/accounts/{targetAdminId}/status",
            actorToken);
        lockLastAdminReq.Content = JsonContent.Create(
            new UpdateAccountStatusRequest(Account.LockedStatus, "Concurrent attempt to lock sole active admin"));

        var res = await client.SendAsync(lockLastAdminReq);

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(error);
        Assert.Equal("CANNOT_LOCK_LAST_ADMIN", error.Code);

        var targetAccount = isolatedFactory.GetAccountSnapshot(targetAdminId);
        Assert.NotNull(targetAccount);
        Assert.Equal(Account.ActiveStatus, targetAccount.Status);
        Assert.Empty(isolatedFactory.GetAuditLogs());
    }

    [Fact]
    public async Task PatchStatus_UnsupportedSourceStatusInDatabase_Returns409InvalidTransition_AndPreservesLockoutAndNoAudit()
    {
        await using var isolatedFactory = new AdminAccountsApiFactory();
        using var client = isolatedFactory.CreateClient();

        isolatedFactory.SeedAccount("adm_src_guard", "adm.src.guard@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var lockedUntil = DateTime.UtcNow.AddMinutes(10);
        var legacyAccountId = isolatedFactory.SeedAccountWithCustomState(
            "legacy_inactive",
            "legacy.inactive@dpv.local",
            "UserPass1",
            [Role.CustomerRoleCode],
            status: "NGUNG_HOAT_DONG",
            failedLoginCount: 4,
            lockedUntilUtc: lockedUntil);

        var adminToken = await LoginAndGetTokenAsync(client, "adm_src_guard", "AdminPass1");

        using var unlockReq = CreateAuthorizedRequest(
            HttpMethod.Patch,
            $"/api/v1/admin/accounts/{legacyAccountId}/status",
            adminToken);
        unlockReq.Content = JsonContent.Create(
            new UpdateAccountStatusRequest(Account.ActiveStatus, "Try activating unsupported source status"));

        var res = await client.SendAsync(unlockReq);

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(error);
        Assert.Equal("INVALID_ACCOUNT_STATUS_TRANSITION", error.Code);

        var snapshot = isolatedFactory.GetAccountSnapshot(legacyAccountId);
        Assert.NotNull(snapshot);
        Assert.Equal("NGUNG_HOAT_DONG", snapshot.Status);
        Assert.Equal(4, snapshot.FailedLoginCount);
        Assert.Equal(lockedUntil, snapshot.LockedUntilUtc);
        Assert.Empty(isolatedFactory.GetAuditLogs());
    }

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string path, string accessToken)
    {
        var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return req;
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        return login.AccessToken;
    }

    public sealed class AdminAccountsApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryAdminPersistence _store = new();

        public string SeedAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var accountId = _store.GenerateId();
            var account = Account.CreateSeededAccount(
                accountId,
                username,
                email.Trim().ToLowerInvariant(),
                hasher.Hash(plainPassword),
                utcNow);
            _store.SeedAccountWithRoles(account, roleCodes, utcNow);
            return accountId;
        }

        public string SeedAccountWithCustomState(
            string username,
            string email,
            string plainPassword,
            IReadOnlyList<string> roleCodes,
            string status,
            int failedLoginCount = 0,
            DateTime? lockedUntilUtc = null)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var accountId = _store.GenerateId();
            var account = new Account(
                id: accountId,
                username: username,
                email: email.Trim().ToLowerInvariant(),
                passwordHash: hasher.Hash(plainPassword),
                status: status,
                isEmailVerified: true,
                phoneNumber: null,
                failedLoginCount: failedLoginCount,
                lockedUntilUtc: lockedUntilUtc,
                lastLoginAtUtc: null,
                createdAtUtc: utcNow,
                updatedAtUtc: utcNow);
            _store.SeedAccountWithRoles(account, roleCodes, utcNow);
            return accountId;
        }

        public void SetBeforeNextTransactionHook(Action hook) => _store.SetBeforeNextTransactionHook(hook);

        public void ForceAccountStatus(string accountId, string status) => _store.ForceAccountStatus(accountId, status);

        public Account? GetAccountSnapshot(string accountId) => _store.GetAccountSnapshot(accountId);

        public void SeedCustomerProfile(string accountId, string customerCode, string fullName, string phoneNumber)
        {
            _store.SeedCustomerProfile(accountId, customerCode, fullName, phoneNumber);
        }

        public IReadOnlyList<SystemAuditLog> GetAuditLogs() => _store.GetAuditLogs();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("MongoDb:ConnectionString", "mongodb://127.0.0.1:27017/?replicaSet=rs0");
            builder.UseSetting("MongoDb:DatabaseName", "dpv_tour_dulich");
            builder.UseSetting("Jwt:SecretKey", "integration-test-only-signing-key-32-bytes-min!");
            builder.UseSetting("Jwt:Issuer", "dpv-tour-backend-test");
            builder.UseSetting("Jwt:Audience", "dpv-tour-clients-test");
            builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            builder.UseSetting("Otp:SecretKey", "integration-test-only-otp-hmac-key-32-bytes-min!");
            builder.UseSetting("Smtp:Host", "127.0.0.1");
            builder.UseSetting("Smtp:Port", "1025");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<IAdminAccountRepository>();
                services.RemoveAll<ISystemAuditLogRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IAdminAccountRepository>(_store);
                services.AddSingleton<ISystemAuditLogRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryAdminPersistence :
        IAccountRepository,
        IRoleRepository,
        IAdminAccountRepository,
        ISystemAuditLogRepository,
        ITransactionUnitOfWork
    {
        private readonly object _lock = new();
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Role> _rolesByCode = new(StringComparer.Ordinal)
        {
            [Role.AdminRoleCode] = new Role("507f1f77bcf86cd799439001", Role.AdminRoleCode, "Quản trị viên"),
            [Role.ManagerRoleCode] = new Role("507f1f77bcf86cd799439002", Role.ManagerRoleCode, "Quản lý tổng"),
            [Role.DepartmentHeadRoleCode] = new Role("507f1f77bcf86cd799439003", Role.DepartmentHeadRoleCode, "Trưởng ban"),
            [Role.GuideRoleCode] = new Role("507f1f77bcf86cd799439004", Role.GuideRoleCode, "Hướng dẫn viên"),
            [Role.CustomerRoleCode] = new Role("507f1f77bcf86cd799439005", Role.CustomerRoleCode, "Khách hàng")
        };
        private readonly List<AccountRoleAssignment> _assignments = [];
        private readonly Dictionary<string, LinkedCustomerProfileSummaryDto> _customerProfiles = new(StringComparer.Ordinal);
        private readonly List<SystemAuditLog> _auditLogs = [];
        private Action? _beforeNextTransactionHook;

        public string GenerateId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        public void SetBeforeNextTransactionHook(Action hook)
        {
            lock (_lock) _beforeNextTransactionHook = hook;
        }

        public void ForceAccountStatus(string accountId, string status)
        {
            lock (_lock)
            {
                if (_accounts.TryGetValue(accountId, out var existing))
                {
                    existing.ApplyAdministrativeStatus(status, DateTime.UtcNow);
                }
            }
        }

        public Account? GetAccountSnapshot(string accountId)
        {
            lock (_lock) return _accounts.TryGetValue(accountId, out var acc) ? acc : null;
        }

        public void SeedAccountWithRoles(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts[account.Id] = account;
                foreach (var roleCode in roleCodes)
                {
                    var role = _rolesByCode[roleCode];
                    _assignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), account.Id, role.Id, utcNow));
                }
            }
        }

        public void SeedCustomerProfile(string accountId, string customerCode, string fullName, string phoneNumber)
        {
            lock (_lock)
            {
                _customerProfiles[accountId] = new LinkedCustomerProfileSummaryDto(
                    CustomerProfileId: GenerateId(),
                    CustomerCode: customerCode,
                    FullName: fullName,
                    PhoneNumber: phoneNumber,
                    Nationality: "VN",
                    CreatedAtUtc: DateTime.UtcNow);
            }
        }

        public IReadOnlyList<SystemAuditLog> GetAuditLogs()
        {
            lock (_lock) return _auditLogs.ToList();
        }

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.TryGetValue(accountId, out var acc) ? acc : null);
        }

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail));
        }

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Username == username));
        }

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.Any(a => a.Email == normalizedEmail));
        }

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.Any(a => a.Username == username));
        }

        public Task CreateAsync(Account account, CancellationToken ct = default)
        {
            lock (_lock) _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default)
        {
            lock (_lock) _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_rolesByCode.TryGetValue(roleCode, out var role) ? role : null);
        }

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            lock (_lock) _assignments.Add(assignment);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                return Task.FromResult(GetActiveRoleCodesUnsafe(accountId, utcNow));
            }
        }

        public Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(
            AdminAccountQueryCriteria criteria,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var query = _accounts.Values.AsEnumerable();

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
                    query = query.Where(a => GetActiveRoleCodesUnsafe(a.Id, criteria.UtcNow)
                        .Contains(criteria.RoleCode, StringComparer.Ordinal));
                }

                var ordered = query.OrderByDescending(a => a.CreatedAtUtc).ThenByDescending(a => a.Id, StringComparer.Ordinal).ToList();
                var items = ordered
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
                            Roles: GetActiveRoleCodesUnsafe(a.Id, criteria.UtcNow),
                            IsTemporarilyLocked: tempLocked,
                            LockedUntilUtc: tempLocked ? a.LockedUntilUtc : null,
                            LastLoginAtUtc: a.LastLoginAtUtc,
                            CreatedAtUtc: a.CreatedAtUtc,
                            UpdatedAtUtc: a.UpdatedAtUtc);
                    })
                    .ToList();

                return Task.FromResult(new PagedResult<AdminAccountSummaryDto>(
                    Items: items,
                    TotalCount: ordered.Count,
                    Page: criteria.Page,
                    PageSize: criteria.PageSize));
            }
        }

        public Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_accounts.TryGetValue(accountId, out var account))
                {
                    return Task.FromResult<AdminAccountDetailDto?>(null);
                }

                var rolesById = _rolesByCode.Values.ToDictionary(r => r.Id);
                var activeRoles = _assignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a => rolesById.TryGetValue(a.RoleId, out var role)
                        ? new AdminAccountRoleDto(role.Code, role.Name, a.AssignedAtUtc, a.EndedAtUtc)
                        : null)
                    .Where(r => r is not null)
                    .Select(r => r!)
                    .OrderBy(r => r.RoleCode, StringComparer.Ordinal)
                    .ToList();

                _customerProfiles.TryGetValue(accountId, out var customerProfile);
                var tempLocked = account.IsLocked(utcNow);

                return Task.FromResult<AdminAccountDetailDto?>(new AdminAccountDetailDto(
                    AccountId: account.Id,
                    Username: account.Username,
                    Email: account.Email,
                    Status: account.Status,
                    EmailVerified: account.IsEmailVerified,
                    PhoneNumber: account.PhoneNumber,
                    FailedLoginCount: account.FailedLoginCount,
                    IsTemporarilyLocked: tempLocked,
                    LockedUntilUtc: tempLocked ? account.LockedUntilUtc : null,
                    LastLoginAtUtc: account.LastLoginAtUtc,
                    CreatedAtUtc: account.CreatedAtUtc,
                    UpdatedAtUtc: account.UpdatedAtUtc,
                    ActiveRoles: activeRoles,
                    StaffProfile: null,
                    CustomerProfile: customerProfile));
            }
        }

        public Task<long> CountActiveAccountsWithRoleAsync(string roleCode, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var count = _accounts.Values.LongCount(a =>
                    a.IsActive() &&
                    GetActiveRoleCodesUnsafe(a.Id, utcNow).Contains(roleCode, StringComparer.Ordinal));
                return Task.FromResult(count);
            }
        }

        public Task UpdateAdministrativeStatusAsync(Account account, CancellationToken ct = default)
        {
            lock (_lock) _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default)
        {
            lock (_lock) _auditLogs.Add(auditLog);
            return Task.CompletedTask;
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default)
        {
            Action? hook;
            lock (_lock)
            {
                hook = _beforeNextTransactionHook;
                _beforeNextTransactionHook = null;
            }

            hook?.Invoke();
            return operation(ct);
        }

        private IReadOnlyList<string> GetActiveRoleCodesUnsafe(string accountId, DateTime utcNow)
        {
            var roleIds = _assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a => a.RoleId)
                .ToHashSet(StringComparer.Ordinal);

            return _rolesByCode.Values
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => r.Code)
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToList();
        }
    }
}

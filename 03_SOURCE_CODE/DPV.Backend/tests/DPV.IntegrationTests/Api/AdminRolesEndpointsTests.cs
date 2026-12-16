using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Contracts.RolesAndPermissions.Requests;
using DPV_BACKEND.Contracts.RolesAndPermissions.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class AdminRolesEndpointsTests : IClassFixture<AdminRolesEndpointsTests.AdminRolesApiFactory>
{
    private readonly AdminRolesApiFactory _factory;

    public AdminRolesEndpointsTests(AdminRolesApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAllAdm02Endpoints_Return401()
    {
        using var client = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/roles")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/accounts/507f1f77bcf86cd799439011/roles")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/admin/accounts/507f1f77bcf86cd799439011/roles", new AssignAccountRoleRequest(Role.GuideRoleCode))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/admin/accounts/507f1f77bcf86cd799439011/roles/HDV/revoke", new RevokeAccountRoleRequest("Test"))).StatusCode);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm02_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm02_tb")]
    [InlineData(Role.GuideRoleCode, "adm02_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm02_cus")]
    public async Task NonAdminRoles_ToAllAdm02Endpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        var accountId = _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/roles", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, $"/api/v1/admin/accounts/{accountId}/roles", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Post, $"/api/v1/admin/accounts/{accountId}/roles", token, new AssignAccountRoleRequest(Role.GuideRoleCode))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Post, $"/api/v1/admin/accounts/{accountId}/roles/{roleCode}/revoke", token, new RevokeAccountRoleRequest("No access"))).StatusCode);
    }

    [Fact]
    public async Task AdminRoleLifecycle_AssignRevokeReactivate_AndLiveRevocationImmediatelyBlocksStaleAdminJwt()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var adminAUsername = $"adm02_admin_a_{suffix}";
        var adminBUsername = $"adm02_admin_b_{suffix}";
        _factory.SeedAccount(adminAUsername, $"{adminAUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var adminBId = _factory.SeedAccount(adminBUsername, $"{adminBUsername}@dpv.local", "AdminPass2", [Role.AdminRoleCode, Role.ManagerRoleCode]);

        var tokenA = await LoginAndGetTokenAsync(client, adminAUsername, "AdminPass1");
        var tokenB = await LoginAndGetTokenAsync(client, adminBUsername, "AdminPass2");

        // 1. Catalog returns 5 official roles without leaking password hashes
        var catalogRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/roles", tokenA);
        Assert.Equal(HttpStatusCode.OK, catalogRes.StatusCode);
        var rawCatalog = await catalogRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", rawCatalog, StringComparison.OrdinalIgnoreCase);
        var catalog = await catalogRes.Content.ReadFromJsonAsync<AdminRoleCatalogResponse>();
        Assert.NotNull(catalog);
        Assert.Equal(5, catalog.Items.Count);

        // 2. Admin B initially has access to /api/v1/admin/roles
        Assert.Equal(HttpStatusCode.OK, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/roles", tokenB)).StatusCode);

        // 3. Admin A revokes ADMIN from Admin B (Admin B keeps QUAN_LY_TONG)
        var revokeRes = await SendAsync(
            client,
            HttpMethod.Post,
            $"/api/v1/admin/accounts/{adminBId}/roles/ADMIN/revoke",
            tokenA,
            new RevokeAccountRoleRequest("Chuyển công tác"));
        Assert.Equal(HttpStatusCode.OK, revokeRes.StatusCode);
        var revokeBody = await revokeRes.Content.ReadFromJsonAsync<RevokeAccountRoleResponse>();
        Assert.NotNull(revokeBody);
        Assert.Equal(Role.AdminRoleCode, revokeBody.RevokedRoleCode);
        Assert.Equal([Role.ManagerRoleCode], revokeBody.RemainingActiveRoles);
        Assert.False(string.IsNullOrWhiteSpace(revokeBody.RoleHistoryId));
        Assert.False(string.IsNullOrWhiteSpace(revokeBody.AuditLogId));

        // 4. Live revocation: Admin B's unexpired JWT is IMMEDIATELY rejected with 403 Forbidden
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/roles", tokenB)).StatusCode);

        // 5. Re-assign ADMIN back to Admin B -> reactivates cleanly (no duplicate key error)
        var reassignRes = await SendAsync(
            client,
            HttpMethod.Post,
            $"/api/v1/admin/accounts/{adminBId}/roles",
            tokenA,
            new AssignAccountRoleRequest(Role.AdminRoleCode, "Cấp lại quyền quản trị"));
        Assert.Equal(HttpStatusCode.OK, reassignRes.StatusCode);
        var reassignBody = await reassignRes.Content.ReadFromJsonAsync<AssignAccountRoleResponse>();
        Assert.NotNull(reassignBody);
        Assert.True(reassignBody.Reactivated);
        Assert.Contains(Role.AdminRoleCode, reassignBody.ActiveRoles);

        // 6. Account roles endpoint returns active roles + history without secrets
        var detailRes = await SendAsync(client, HttpMethod.Get, $"/api/v1/admin/accounts/{adminBId}/roles", tokenA);
        Assert.Equal(HttpStatusCode.OK, detailRes.StatusCode);
        var rawDetail = await detailRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", rawDetail, StringComparison.OrdinalIgnoreCase);
        var detail = await detailRes.Content.ReadFromJsonAsync<AccountRoleAssignmentsResponse>();
        Assert.NotNull(detail);
        Assert.Equal(2, detail.ActiveRoles.Count);
        Assert.Equal(2, detail.RoleHistory.Count);
        Assert.Equal(AdminAuditActions.AssignRole, detail.RoleHistory[0].Action);
        Assert.Equal(AdminAuditActions.RevokeRole, detail.RoleHistory[1].Action);
    }

    [Fact]
    public async Task RevokeOwnAdminRole_Returns409ProblemDetails()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminId = _factory.SeedAccount($"adm02_self_{suffix}", $"self_{suffix}@dpv.local", "AdminPass1", [Role.AdminRoleCode, Role.ManagerRoleCode]);
        var token = await LoginAndGetTokenAsync(client, $"adm02_self_{suffix}", "AdminPass1");

        var res = await SendAsync(
            client,
            HttpMethod.Post,
            $"/api/v1/admin/accounts/{adminId}/roles/ADMIN/revoke",
            token,
            new RevokeAccountRoleRequest("Self revoke test"));

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
        var err = await res.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(err);
        Assert.Equal("CANNOT_REVOKE_OWN_ADMIN_ROLE", err.Code);
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(payload);
        return payload.AccessToken;
    }

    private static async Task<HttpResponseMessage> SendAsync(
        HttpClient client,
        HttpMethod method,
        string path,
        string token,
        object? body = null)
    {
        using var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
        {
            req.Content = JsonContent.Create(body);
        }
        return await client.SendAsync(req);
    }

    public sealed class AdminRolesApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryAdminRolesStore _store = new();

        public string SeedAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes, string status = Account.ActiveStatus)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var id = _store.GenerateId();
            var account = new Account(id, username, email.ToLowerInvariant(), hasher.Hash(plainPassword), status, true, null, 0, null, null, utcNow, utcNow);
            _store.SeedAccount(account, roleCodes, utcNow);
            return id;
        }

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
                services.RemoveAll<IAdminRoleManagementRepository>();
                services.RemoveAll<ISystemAuditLogRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IAdminAccountRepository>(_store);
                services.AddSingleton<IAdminRoleManagementRepository>(_store);
                services.AddSingleton<ISystemAuditLogRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryAdminRolesStore :
        IAccountRepository,
        IRoleRepository,
        IAdminAccountRepository,
        IAdminRoleManagementRepository,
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
        private readonly List<RoleHistoryEntry> _histories = [];
        private readonly List<SystemAuditLog> _auditLogs = [];

        public string GenerateId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateRoleHistoryId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        public void SeedAccount(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts[account.Id] = account;
                foreach (var code in roleCodes)
                {
                    var role = _rolesByCode[code];
                    _assignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), account.Id, role.Id, utcNow));
                }
            }
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken ct = default) =>
            operation(ct);

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_accounts.TryGetValue(accountId, out var a) ? a : null); }
        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail)); }
        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Username == username)); }
        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_accounts.Values.Any(a => a.Email == normalizedEmail)); }
        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_accounts.Values.Any(a => a.Username == username)); }
        public Task CreateAsync(Account account, CancellationToken ct = default) { lock (_lock) _accounts[account.Id] = account; return Task.CompletedTask; }
        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) { lock (_lock) _accounts[account.Id] = account; return Task.CompletedTask; }
        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) { lock (_lock) return Task.FromResult(_rolesByCode.TryGetValue(roleCode, out var r) ? r : null); }
        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default) { lock (_lock) _assignments.Add(assignment); return Task.CompletedTask; }

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var roleById = _rolesByCode.Values.ToDictionary(r => r.Id);
                IReadOnlyList<string> list = _assignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a => roleById[a.RoleId].Code)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(c => c, StringComparer.Ordinal)
                    .ToList();
                return Task.FromResult(list);
            }
        }

        public Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(AdminAccountQueryCriteria criteria, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default) => throw new NotSupportedException();

        public Task<long> CountActiveAccountsWithRoleAsync(string roleCode, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_rolesByCode.TryGetValue(roleCode, out var role)) return Task.FromResult(0L);
                var ids = _assignments.Where(a => a.RoleId == role.Id && a.IsEffective(utcNow)).Select(a => a.AccountId).Distinct();
                return Task.FromResult((long)ids.Count(id => _accounts.TryGetValue(id, out var acc) && acc.IsActive()));
            }
        }

        public Task UpdateAdministrativeStatusAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public Task<IReadOnlyList<AdminRoleCatalogItemDto>> GetRoleCatalogAsync(DateTime utcNow, bool includePermissions, CancellationToken ct = default)
        {
            lock (_lock)
            {
                IReadOnlyList<AdminRoleCatalogItemDto> items = _rolesByCode.Values
                    .Select(r =>
                    {
                        var ids = _assignments.Where(a => a.RoleId == r.Id && a.IsEffective(utcNow)).Select(a => a.AccountId).Distinct().ToList();
                        var active = ids.Count(id => _accounts.TryGetValue(id, out var acc) && acc.IsActive());
                        return new AdminRoleCatalogItemDto(r.Id, r.Code, r.Name, r.Description, active, ids.Count, Array.Empty<AdminPermissionItemDto>());
                    })
                    .ToList();
                return Task.FromResult(items);
            }
        }

        public Task<AccountRoleAssignmentsDto?> GetAccountRoleAssignmentsAsync(string accountId, DateTime utcNow, int historyLimit, CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_accounts.TryGetValue(accountId, out var acc)) return Task.FromResult<AccountRoleAssignmentsDto?>(null);
                var roleById = _rolesByCode.Values.ToDictionary(r => r.Id);
                var active = _assignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a =>
                    {
                        var r = roleById[a.RoleId];
                        var byName = a.AssignedByAccountId is not null && _accounts.TryGetValue(a.AssignedByAccountId, out var actor) ? actor.Username : null;
                        return new AccountActiveRoleItemDto(a.Id, r.Id, r.Code, r.Name, a.AssignedAtUtc, a.EndedAtUtc, a.AssignedByAccountId, byName, a.Reason);
                    })
                    .ToList();
                var hist = _histories
                    .Where(h => h.AccountId == accountId)
                    .OrderByDescending(h => h.CreatedAtUtc)
                    .ThenByDescending(h => h.Id, StringComparer.Ordinal)
                    .Take(historyLimit)
                    .Select(h =>
                    {
                        var r = roleById[h.RoleId];
                        var byName = h.PerformedByAccountId is not null && _accounts.TryGetValue(h.PerformedByAccountId, out var actor) ? actor.Username : null;
                        return new AccountRoleHistoryItemDto(h.Id, r.Id, r.Code, r.Name, h.Action, h.StartedAtUtc, h.EndedAtUtc, h.PerformedByAccountId, byName, h.Reason, h.CreatedAtUtc);
                    })
                    .ToList();
                return Task.FromResult<AccountRoleAssignmentsDto?>(new AccountRoleAssignmentsDto(acc.Id, acc.Username, acc.Email, acc.Status, active, hist));
            }
        }

        public Task<AccountRoleAssignment?> GetAssignmentAsync(string accountId, string roleId, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_assignments.FirstOrDefault(a => a.AccountId == accountId && a.RoleId == roleId));
        }

        public Task<IReadOnlyList<AccountRoleAssignment>> GetEffectiveAssignmentsByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult<IReadOnlyList<AccountRoleAssignment>>(_assignments.Where(a => a.AccountId == accountId && a.IsEffective(utcNow)).ToList());
        }

        public Task CreateAssignmentAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (_assignments.Any(a => a.AccountId == assignment.AccountId && a.RoleId == assignment.RoleId))
                {
                    throw new ConflictAppException("ROLE_ALREADY_ASSIGNED", "Duplicate");
                }
                _assignments.Add(assignment);
                return Task.CompletedTask;
            }
        }

        public Task ReactivateAssignmentAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _assignments.FindIndex(a => a.Id == assignment.Id);
                if (idx >= 0) _assignments[idx] = assignment;
                return Task.CompletedTask;
            }
        }

        public Task EndAssignmentAsync(string assignmentId, DateTime endedAtUtc, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _assignments.FindIndex(a => a.Id == assignmentId);
                if (idx >= 0)
                {
                    var old = _assignments[idx];
                    _assignments[idx] = new AccountRoleAssignment(old.Id, old.AccountId, old.RoleId, old.AssignedAtUtc, endedAtUtc, old.AssignedByAccountId, old.Reason);
                }
                return Task.CompletedTask;
            }
        }

        public Task CreateRoleHistoryAsync(RoleHistoryEntry historyEntry, CancellationToken ct = default) { lock (_lock) _histories.Add(historyEntry); return Task.CompletedTask; }
        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default) { lock (_lock) _auditLogs.Add(auditLog); return Task.CompletedTask; }
    }
}

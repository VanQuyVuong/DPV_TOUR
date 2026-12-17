using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Contracts.Reports.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class AdminAuditLogsEndpointsTests : IClassFixture<AdminAuditLogsEndpointsTests.AdminAuditLogsApiFactory>
{
    private readonly AdminAuditLogsApiFactory _factory;

    public AdminAuditLogsEndpointsTests(AdminAuditLogsApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAllAdm03Endpoints_Return401()
    {
        using var client = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/audit-logs")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/audit-logs/507f1f77bcf86cd799439011")).StatusCode);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm03_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm03_tb")]
    [InlineData(Role.GuideRoleCode, "adm03_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm03_cus")]
    public async Task NonAdminRoles_ToAllAdm03Endpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/audit-logs", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/audit-logs/507f1f77bcf86cd799439011", token)).StatusCode);
    }

    [Fact]
    public async Task AdminAuditLogLookup_ListDetailSanitizesSecrets_AndMutatingMethodsReturn405()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminUsername = $"adm03_admin_{suffix}";
        var adminId = _factory.SeedAccount(adminUsername, $"{adminUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var logId = _factory.SeedAuditLog(
            actorId: adminId,
            action: AdminAuditActions.AssignRole,
            resourceType: "TAI_KHOAN",
            oldData: new Dictionary<string, string?> { ["password_hash"] = "DO_NOT_LEAK", ["vai_tro"] = "HDV" },
            newData: new Dictionary<string, string?> { ["vai_tro"] = "TRUONG_BAN", ["refresh_token"] = "TOKEN_LEAK", ["otp_secret"] = "OTP_LEAK" });

        var token = await LoginAndGetTokenAsync(client, adminUsername, "AdminPass1");

        // 1. Paged list filtered by action
        var listRes = await SendAsync(client, HttpMethod.Get, $"/api/v1/admin/audit-logs?action=ASSIGN_ROLE&actorAccountId={adminId}&page=1&pageSize=10", token);
        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);
        var paged = await listRes.Content.ReadFromJsonAsync<PagedAuditLogsResponse>();
        Assert.NotNull(paged);
        Assert.Equal(1, paged.TotalCount);
        Assert.Equal(logId, paged.Items[0].AuditLogId);
        Assert.Equal(adminUsername, paged.Items[0].ActorUsername);

        // 2. Detail strips sensitive keys completely
        var detailRes = await SendAsync(client, HttpMethod.Get, $"/api/v1/admin/audit-logs/{logId}", token);
        Assert.Equal(HttpStatusCode.OK, detailRes.StatusCode);
        var rawDetail = await detailRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("DO_NOT_LEAK", rawDetail, StringComparison.Ordinal);
        Assert.DoesNotContain("TOKEN_LEAK", rawDetail, StringComparison.Ordinal);
        Assert.DoesNotContain("OTP_LEAK", rawDetail, StringComparison.Ordinal);
        Assert.DoesNotContain("password_hash", rawDetail, StringComparison.OrdinalIgnoreCase);

        var detail = await detailRes.Content.ReadFromJsonAsync<AdminAuditLogDetailResponse>();
        Assert.NotNull(detail);
        Assert.Equal("TRUONG_BAN", detail.NewData?["vai_tro"]);

        // 3. Append-only enforcement: PUT/PATCH/DELETE must return 405 Method Not Allowed
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await SendAsync(client, HttpMethod.Put, $"/api/v1/admin/audit-logs/{logId}", token, new { })).StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await SendAsync(client, HttpMethod.Patch, $"/api/v1/admin/audit-logs/{logId}", token, new { })).StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await SendAsync(client, HttpMethod.Delete, $"/api/v1/admin/audit-logs/{logId}", token)).StatusCode);

        // 4. Not found returns 404 ProblemDetails
        var missingRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/audit-logs/507f1f77bcf86cd799439099", token);
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);
        var err = await missingRes.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(err);
        Assert.Equal("AUDIT_LOG_NOT_FOUND", err.Code);
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(payload);
        return payload.AccessToken;
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path, string token, object? body = null)
    {
        using var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) req.Content = JsonContent.Create(body);
        return await client.SendAsync(req);
    }

    public sealed class AdminAuditLogsApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryAuditStore _store = new();

        public string SeedAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var id = _store.GenerateId();
            var account = new Account(id, username, email.ToLowerInvariant(), hasher.Hash(plainPassword), Account.ActiveStatus, true, null, 0, null, null, utcNow, utcNow);
            _store.SeedAccount(account, roleCodes, utcNow);
            return id;
        }

        public string SeedAuditLog(
            string actorId,
            string action,
            string resourceType,
            IReadOnlyDictionary<string, string?>? oldData,
            IReadOnlyDictionary<string, string?>? newData)
        {
            return _store.SeedAuditLog(actorId, action, resourceType, oldData, newData);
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
                services.RemoveAll<IAdminAuditLogQueryRepository>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IAdminAuditLogQueryRepository>(_store);
            });
        }
    }

    private sealed class InMemoryAuditStore : IAccountRepository, IRoleRepository, IAdminAuditLogQueryRepository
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
        private readonly List<SystemAuditLog> _logs = [];

        public string GenerateId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        public void SeedAccount(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts[account.Id] = account;
                foreach (var code in roleCodes)
                {
                    _assignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), account.Id, _rolesByCode[code].Id, utcNow));
                }
            }
        }

        public string SeedAuditLog(
            string actorId,
            string action,
            string resourceType,
            IReadOnlyDictionary<string, string?>? oldData,
            IReadOnlyDictionary<string, string?>? newData)
        {
            lock (_lock)
            {
                var id = GenerateId();
                _logs.Add(new SystemAuditLog(
                    id: id,
                    actorAccountId: actorId,
                    action: action,
                    tableName: resourceType,
                    recordId: actorId,
                    oldData: oldData,
                    newData: newData,
                    ipAddress: "127.0.0.1",
                    createdAtUtc: DateTime.UtcNow,
                    resourceType: resourceType,
                    resourceId: actorId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: "corr-1"));
                return id;
            }
        }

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
                    .ToList();
                return Task.FromResult(list);
            }
        }

        public Task<PagedResult<AdminAuditLogSummaryDto>> GetPagedAuditLogsAsync(AdminAuditLogQueryCriteria criteria, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var query = _logs.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(criteria.Action)) query = query.Where(l => l.Action == criteria.Action);
                if (!string.IsNullOrWhiteSpace(criteria.ActorAccountId)) query = query.Where(l => l.ActorAccountId == criteria.ActorAccountId);
                var ordered = query.OrderByDescending(l => l.CreatedAtUtc).ThenByDescending(l => l.Id, StringComparer.Ordinal).ToList();
                var items = ordered
                    .Skip((criteria.Page - 1) * criteria.PageSize)
                    .Take(criteria.PageSize)
                    .Select(l =>
                    {
                        var actor = l.ActorAccountId is not null && _accounts.TryGetValue(l.ActorAccountId, out var a) ? a : null;
                        return new AdminAuditLogSummaryDto(
                            l.Id, l.ActorAccountId, actor?.Username, actor?.Email,
                            l.Action, l.TableName, l.RecordId, l.ResourceType, l.ResourceId,
                            l.Result, l.IpAddress, l.CorrelationId, l.CreatedAtUtc,
                            HasChanges: l.OldData is { Count: > 0 } || l.NewData is { Count: > 0 });
                    })
                    .ToList();
                return Task.FromResult(new PagedResult<AdminAuditLogSummaryDto>(items, ordered.Count, criteria.Page, criteria.PageSize));
            }
        }

        public Task<AdminAuditLogDetailDto?> GetAuditLogDetailByIdAsync(string auditLogId, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var l = _logs.FirstOrDefault(x => x.Id == auditLogId);
                if (l is null) return Task.FromResult<AdminAuditLogDetailDto?>(null);
                var actor = l.ActorAccountId is not null && _accounts.TryGetValue(l.ActorAccountId, out var a) ? a : null;
                return Task.FromResult<AdminAuditLogDetailDto?>(new AdminAuditLogDetailDto(
                    l.Id, l.ActorAccountId, actor?.Username, actor?.Email,
                    l.Action, l.TableName, l.RecordId, l.ResourceType, l.ResourceId,
                    l.Result, l.IpAddress, l.CorrelationId, l.CreatedAtUtc,
                    l.OldData, l.NewData));
            }
        }
    }
}

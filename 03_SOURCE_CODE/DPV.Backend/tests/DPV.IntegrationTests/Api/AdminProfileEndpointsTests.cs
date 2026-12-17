using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Contracts.Users.Requests;
using DPV_BACKEND.Contracts.Users.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class AdminProfileEndpointsTests : IClassFixture<AdminProfileEndpointsTests.AdminProfileApiFactory>
{
    private readonly AdminProfileApiFactory _factory;

    public AdminProfileEndpointsTests(AdminProfileApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAdm04Endpoints_Return401()
    {
        using var client = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/profile/me")).StatusCode);
        using var patch = new HttpRequestMessage(HttpMethod.Patch, "/api/v1/admin/profile/me")
        {
            Content = JsonContent.Create(new UpdateAdminSelfProfileRequest(PhoneNumber: "0909123456"))
        };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(patch)).StatusCode);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm04_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm04_tb")]
    [InlineData(Role.GuideRoleCode, "adm04_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm04_cus")]
    public async Task NonAdminRoles_ToAdm04Endpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/profile/me", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Patch, "/api/v1/admin/profile/me", token, new UpdateAdminSelfProfileRequest(PhoneNumber: "0909123456"))).StatusCode);
    }

    [Fact]
    public async Task AdminSelfProfile_GetAndPatch_UsesJwtIdentityOnly_DoesNotLeakSecrets_AndPrivilegedWebPostIsNotExposed()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminUsername = $"adm04_admin_{suffix}";
        var adminId = _factory.SeedAccount(adminUsername, $"{adminUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var token = await LoginAndGetTokenAsync(client, adminUsername, "AdminPass1");

        // 1. GET /me returns own profile smoothly even when staffProfile is null
        var getRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/profile/me", token);
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);
        var rawGet = await getRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("password", rawGet, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("AdminPass1", rawGet, StringComparison.Ordinal);

        var profile = await getRes.Content.ReadFromJsonAsync<AdminSelfProfileResponse>();
        Assert.NotNull(profile);
        Assert.Equal(adminId, profile.Account.AccountId);
        Assert.Equal(adminUsername, profile.Account.Username);
        Assert.Null(profile.StaffProfile);
        Assert.False(profile.PrivilegedPolicy.WebPrivilegedCreationEnabled);

        // 2. PATCH /me updates phone number and records UPDATE_ADMIN_PROFILE audit
        var patchRes = await SendAsync(
            client,
            HttpMethod.Patch,
            "/api/v1/admin/profile/me",
            token,
            new UpdateAdminSelfProfileRequest(PhoneNumber: "0988777666"));
        Assert.Equal(HttpStatusCode.OK, patchRes.StatusCode);

        var updated = await patchRes.Content.ReadFromJsonAsync<UpdateAdminSelfProfileResponse>();
        Assert.NotNull(updated);
        Assert.Equal("0988777666", updated.Profile.Account.PhoneNumber);
        Assert.False(string.IsNullOrWhiteSpace(updated.AuditLogId));

        // 3. Privileged account creation endpoint must NOT be exposed (matches GET {accountId} only -> 405)
        var privilegedRes = await SendAsync(client, HttpMethod.Post, "/api/v1/admin/accounts/privileged", token, new { username = "evil" });
        Assert.Equal(HttpStatusCode.MethodNotAllowed, privilegedRes.StatusCode);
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

    public sealed class AdminProfileApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryProfileStore _store = new();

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
                services.RemoveAll<IAdminProfileRepository>();
                services.RemoveAll<ISystemAuditLogRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IAdminProfileRepository>(_store);
                services.AddSingleton<ISystemAuditLogRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryProfileStore :
        IAccountRepository,
        IRoleRepository,
        IAdminProfileRepository,
        ISystemAuditLogRepository,
        ITransactionUnitOfWork
    {
        private readonly object _lock = new();
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string?> _phones = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Role> _rolesByCode = new(StringComparer.Ordinal)
        {
            [Role.AdminRoleCode] = new Role("507f1f77bcf86cd799439001", Role.AdminRoleCode, "Quản trị viên"),
            [Role.ManagerRoleCode] = new Role("507f1f77bcf86cd799439002", Role.ManagerRoleCode, "Quản lý tổng"),
            [Role.DepartmentHeadRoleCode] = new Role("507f1f77bcf86cd799439003", Role.DepartmentHeadRoleCode, "Trưởng ban"),
            [Role.GuideRoleCode] = new Role("507f1f77bcf86cd799439004", Role.GuideRoleCode, "Hướng dẫn viên"),
            [Role.CustomerRoleCode] = new Role("507f1f77bcf86cd799439005", Role.CustomerRoleCode, "Khách hàng")
        };
        private readonly List<AccountRoleAssignment> _assignments = [];
        private readonly List<SystemAuditLog> _auditLogs = [];

        public string GenerateId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        public void SeedAccount(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts[account.Id] = account;
                _phones[account.Id] = account.PhoneNumber;
                foreach (var code in roleCodes)
                {
                    _assignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), account.Id, _rolesByCode[code].Id, utcNow));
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
                    .ToList();
                return Task.FromResult(list);
            }
        }

        public Task<AdminSelfProfileDto?> GetAdminSelfProfileAsync(string accountId, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_accounts.TryGetValue(accountId, out var acc)) return Task.FromResult<AdminSelfProfileDto?>(null);
                var roleById = _rolesByCode.Values.ToDictionary(r => r.Id);
                var activeRoles = _assignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a =>
                    {
                        var r = roleById[a.RoleId];
                        return new AdminAccountRoleDto(r.Code, r.Name, a.AssignedAtUtc, a.EndedAtUtc);
                    })
                    .ToList();

                return Task.FromResult<AdminSelfProfileDto?>(new AdminSelfProfileDto(
                    Account: new AdminSelfAccountDto(acc.Id, acc.Username, acc.Email, acc.Status, acc.IsEmailVerified, _phones.GetValueOrDefault(acc.Id), acc.FailedLoginCount, acc.LastLoginAtUtc, acc.CreatedAtUtc, acc.UpdatedAtUtc),
                    ActiveRoles: activeRoles,
                    StaffProfile: null,
                    PrivilegedPolicy: new PrivilegedProvisioningPolicyDto(
                        PublicSignupAllowedRoles: [Role.CustomerRoleCode],
                        PrivilegedBootstrapMethod: "BACKEND_CLI_SEED_ADMIN",
                        WebPrivilegedCreationEnabled: false,
                        BootstrapCommandHint: "dotnet run -- --seed-admin",
                        ActiveAdminCount: 1,
                        InternalRoleCounts: [new InternalRoleCountDto(Role.AdminRoleCode, "Quản trị viên", 1)])));
            }
        }

        public Task UpdateAccountContactAsync(string accountId, string? phoneNumber, DateTime updatedAtUtc, CancellationToken ct = default)
        {
            lock (_lock) _phones[accountId] = phoneNumber;
            return Task.CompletedTask;
        }

        public Task UpdateLinkedStaffProfileAsync(string staffProfileId, string fullName, DateTime? birthDateUtc, string? gender, string? phoneNumber, string? address, string? note, CancellationToken ct = default) =>
            Task.CompletedTask;

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default) { lock (_lock) _auditLogs.Add(auditLog); return Task.CompletedTask; }
    }
}

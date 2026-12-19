using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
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

public sealed class AdminDashboardEndpointsTests : IClassFixture<AdminDashboardEndpointsTests.AdminDashboardApiFactory>
{
    private readonly AdminDashboardApiFactory _factory;

    public AdminDashboardEndpointsTests(AdminDashboardApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAdm05Endpoints_Return401()
    {
        using var client = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/catalogs/tour-types")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/tours")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/admin/tours/507f1f77bcf86cd799439011")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/admin/tours", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PutAsJsonAsync("/api/v1/admin/tours/507f1f77bcf86cd799439011", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.DeleteAsync("/api/v1/admin/tours/507f1f77bcf86cd799439011")).StatusCode);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm06_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm06_tb")]
    [InlineData(Role.GuideRoleCode, "adm06_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm06_cus")]
    public async Task NonAdminRoles_ToAdm06Tours_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");
        Assert.Equal(HttpStatusCode.Forbidden,
            (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/tours", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/tours/507f1f77bcf86cd799439011", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await SendAsync(client, HttpMethod.Post, "/api/v1/admin/tours", token, new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await SendAsync(client, HttpMethod.Put, "/api/v1/admin/tours/507f1f77bcf86cd799439011", token, new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await SendAsync(client, HttpMethod.Delete, "/api/v1/admin/tours/507f1f77bcf86cd799439011", token)).StatusCode);
    }

    [Fact]
    public async Task AdminTours_ReturnsFilteredPagedResult()
    {
        using var client = _factory.CreateClient();
        var username = $"adm06_admin_{Guid.NewGuid():N}";
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [Role.AdminRoleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        var response = await SendAsync(client, HttpMethod.Get,
            "/api/v1/admin/tours?search=H%E1%BB%99i%20An&status=CONG_KHAI&page=1&pageSize=10", token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<PublicTourDto>>();
        Assert.NotNull(result);
        var tour = Assert.Single(result.Items);
        Assert.Equal("Hội An", tour.Name);
        Assert.Equal(TourStatus.CongKhai, tour.Status);
    }

    [Theory]
    [InlineData(Role.ManagerRoleCode, "adm05_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "adm05_tb")]
    [InlineData(Role.GuideRoleCode, "adm05_hdv")]
    [InlineData(Role.CustomerRoleCode, "adm05_cus")]
    public async Task NonAdminRoles_ToAdm05Endpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");

        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/dashboard", token)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(client, HttpMethod.Get, "/api/v1/admin/catalogs/tour-types", token)).StatusCode);
    }

    [Fact]
    public async Task AdminDashboardAndCatalogs_ReturnsRealMetricsWithoutRevenue_AndCatalogsAreStrictlyReadOnly()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminUsername = $"adm05_admin_{suffix}";
        _factory.SeedAccount(adminUsername, $"{adminUsername}@dpv.local", "AdminPass1", [Role.AdminRoleCode]);
        var token = await LoginAndGetTokenAsync(client, adminUsername, "AdminPass1");

        // 1. Dashboard endpoint returns live summary with zero financial/revenue fields
        var dashRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/dashboard", token);
        Assert.Equal(HttpStatusCode.OK, dashRes.StatusCode);
        var rawDash = await dashRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("revenue", rawDash, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("thanh_toan", rawDash, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("hoan_tien", rawDash, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password", rawDash, StringComparison.OrdinalIgnoreCase);

        var dash = await dashRes.Content.ReadFromJsonAsync<AdminDashboardSummaryResponse>();
        Assert.NotNull(dash);
        Assert.Equal(6, dash.OrganizationAndCatalogs.TourTypesTotal);
        Assert.Equal(3, dash.OrganizationAndCatalogs.DepartmentsTotal);

        // 2. Catalog endpoint works for valid catalogType
        var catRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/catalogs/tour-types?page=1&pageSize=10", token);
        Assert.Equal(HttpStatusCode.OK, catRes.StatusCode);
        var cat = await catRes.Content.ReadFromJsonAsync<PagedAdminCatalogResponse>();
        Assert.NotNull(cat);
        Assert.Equal("tour-types", cat.CatalogType);
        Assert.Equal("LOAI_TOUR", cat.CollectionName);

        // 3. Invalid catalogType returns 400 VALIDATION_ERROR
        var badCatRes = await SendAsync(client, HttpMethod.Get, "/api/v1/admin/catalogs/payments", token);
        Assert.Equal(HttpStatusCode.BadRequest, badCatRes.StatusCode);
        var err = await badCatRes.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(err);
        Assert.Equal("VALIDATION_ERROR", err.Code);

        // 4. Catalog endpoint is strictly read-only -> POST/PUT/DELETE return 405 Method Not Allowed
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await SendAsync(client, HttpMethod.Post, "/api/v1/admin/catalogs/tour-types", token, new { })).StatusCode);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await SendAsync(client, HttpMethod.Delete, "/api/v1/admin/catalogs/tour-types", token)).StatusCode);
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

    public sealed class AdminDashboardApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryDashboardStore _store = new();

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
                services.RemoveAll<IAdminDashboardRepository>();
                services.RemoveAll<ITourRepository>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IAdminDashboardRepository>(_store);
                services.AddSingleton<ITourRepository>(new FakeAdminTourRepository());
            });
        }
    }

    private sealed class FakeAdminTourRepository : ITourRepository
    {
        private readonly Tour[] _tours =
        [
            new() { Id = "507f1f77bcf86cd799439111", Code = "TOUR-HA", Name = "Hội An", Status = TourStatus.CongKhai, Days = 2, Nights = 1, AdultPrice = 1_000_000m },
            new() { Id = "507f1f77bcf86cd799439112", Code = "TOUR-HL", Name = "Hạ Long", Status = TourStatus.Nhap, Days = 3, Nights = 2, AdultPrice = 2_000_000m }
        ];

        public Task<PagedResult<Tour>> GetAdminToursAsync(string? search, string? status, int page, int pageSize, CancellationToken ct)
        {
            var found = _tours.Where(t => (string.IsNullOrWhiteSpace(search) || t.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || t.Code.Contains(search, StringComparison.OrdinalIgnoreCase)) &&
                                          (string.IsNullOrWhiteSpace(status) || t.Status == status)).ToArray();
            var items = found.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
            return Task.FromResult(new PagedResult<Tour>(items, found.Length, page, pageSize));
        }

        public Task<PagedResult<Tour>> GetPublicToursAsync(PublicTourFilter filter, CancellationToken ct) =>
            Task.FromResult(new PagedResult<Tour>([], 0, filter.Page, filter.PageSize));
        public Task<Tour?> GetPublicTourByIdAsync(string id, CancellationToken ct) => Task.FromResult<Tour?>(null);
        public Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(IReadOnlyCollection<string> ids, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Tour>>([]);
    }

    private sealed class InMemoryDashboardStore : IAccountRepository, IRoleRepository, IAdminDashboardRepository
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

        public Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync(DateTime utcNow, int recentAuditLimit, CancellationToken ct = default) =>
            Task.FromResult(new AdminDashboardSummaryDto(
                GeneratedAtUtc: utcNow,
                Accounts: new AdminDashboardAccountMetricsDto(
                    Total: 1,
                    Active: 1,
                    Locked: 0,
                    TemporarilyLocked: 0,
                    ByRole: [new AdminDashboardRoleBreakdownDto(Role.AdminRoleCode, "Quản trị viên", 1, 1)]),
                OrganizationAndCatalogs: new AdminDashboardCatalogMetricsDto(
                    DepartmentsTotal: 3,
                    DepartmentsActive: 3,
                    TourTypesTotal: 6,
                    TourTypesActive: 6,
                    CountriesTotal: 1,
                    ProvincesTotal: 5,
                    PlacesTotal: 5,
                    LanguagesTotal: 5),
                Operations: new AdminDashboardOperationMetricsDto(
                    ToursTotal: 0,
                    ToursByStatus: new Dictionary<string, long>(),
                    DeparturesTotal: 0,
                    DeparturesByStatus: new Dictionary<string, long>(),
                    BookingsTotal: 0,
                    BookingsByStatus: new Dictionary<string, long>()),
                TotalAuditLogs: 0,
                RecentAuditLogs: Array.Empty<AdminAuditLogSummaryDto>()));

        public Task<PagedResult<AdminCatalogItemDto>> GetCatalogAsync(AdminCatalogQueryCriteria criteria, CancellationToken ct = default)
        {
            IReadOnlyList<AdminCatalogItemDto> items =
            [
                new AdminCatalogItemDto(
                    Id: "507f1f77bcf86cd799439011",
                    Code: "THAM_QUAN",
                    Name: "Tham quan",
                    Status: "HOAT_DONG",
                    Description: "Tour tham quan",
                    Category: null,
                    ParentId: null,
                    ParentName: null,
                    Address: null,
                    CreatedAtUtc: DateTime.UtcNow,
                    UpdatedAtUtc: DateTime.UtcNow)
            ];
            return Task.FromResult(new PagedResult<AdminCatalogItemDto>(items, 1, criteria.Page, criteria.PageSize));
        }
    }
}

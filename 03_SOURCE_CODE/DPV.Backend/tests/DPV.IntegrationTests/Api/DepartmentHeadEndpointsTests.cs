using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Departments.Responses;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Contracts.Tours.Requests;
using DPV_BACKEND.Contracts.Tours.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class DepartmentHeadEndpointsTests : IClassFixture<DepartmentHeadEndpointsTests.DepartmentHeadApiFactory>
{
    private readonly DepartmentHeadApiFactory _factory;

    public DepartmentHeadEndpointsTests(DepartmentHeadApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAllDepartmentHeadEndpoints_Return401()
    {
        using var client = _factory.CreateClient();
        const string validId = "507f1f77bcf86cd799439011";

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/department-head/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/department-head/tours/review-queue")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/department-head/tours")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"/api/v1/department-head/tours/{validId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync($"/api/v1/department-head/tours/{validId}/approve", null)).StatusCode);
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync($"/api/v1/department-head/tours/{validId}/request-changes", new RequestTourChangesRequest("Valid reason 123"))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/department-head/departures")).StatusCode);
    }

    [Theory]
    [InlineData(Role.AdminRoleCode, "tb_deny_adm")]
    [InlineData(Role.ManagerRoleCode, "tb_deny_mgr")]
    [InlineData(Role.GuideRoleCode, "tb_deny_hdv")]
    [InlineData(Role.CustomerRoleCode, "tb_deny_cus")]
    public async Task NonTruongBanRoles_ToAllDepartmentHeadEndpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, username, "StrongPass1");
        const string validId = "507f1f77bcf86cd799439011";

        foreach (var path in new[]
        {
            "/api/v1/department-head/dashboard",
            "/api/v1/department-head/tours/review-queue",
            "/api/v1/department-head/tours",
            $"/api/v1/department-head/tours/{validId}",
            "/api/v1/department-head/departures"
        })
        {
            using var req = CreateAuthorizedRequest(HttpMethod.Get, path, token);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req)).StatusCode);
        }

        using (var approveReq = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{validId}/approve", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(approveReq)).StatusCode);
        }

        using (var rejectReq = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{validId}/request-changes", token))
        {
            rejectReq.Content = JsonContent.Create(new RequestTourChangesRequest("Valid reason 123"));
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(rejectReq)).StatusCode);
        }
    }

    [Fact]
    public async Task CrossDepartmentAccess_AndUnassignedScope_AreRejectedByBackend()
    {
        await using var factory = new DepartmentHeadApiFactory();
        using var client = factory.CreateClient();

        var deptA = factory.SeedDepartment("BAN_A", "Ban Noi Dia");
        var deptB = factory.SeedDepartment("BAN_B", "Ban Quoc Te");

        var tbAId = factory.SeedAccount("tb_a", "tb.a@dpv.local", "StrongPass1", [Role.DepartmentHeadRoleCode]);
        factory.AssignDepartmentHead(tbAId, "staff-tb-a", "Truong Ban A", deptA);

        factory.SeedAccount("tb_unassigned", "tb.none@dpv.local", "StrongPass1", [Role.DepartmentHeadRoleCode]);

        var tourAId = factory.SeedTour("TOUR-A1", "Tour Da Nang", deptA, TourReviewRules.TourPendingReviewStatus, "staff-mgr-1");
        var tourBId = factory.SeedTour("TOUR-B1", "Tour Tokyo", deptB, TourReviewRules.TourPendingReviewStatus, "staff-mgr-2");
        factory.SeedDeparture(tourAId, "DOT-A1", 20, 5, 2, 5);
        factory.SeedDeparture(tourBId, "DOT-B1", 30, 10, 3, 10);

        var tokenA = await LoginAndGetTokenAsync(client, "tb_a", "StrongPass1");
        var tokenUnassigned = await LoginAndGetTokenAsync(client, "tb_unassigned", "StrongPass1");

        // Unassigned TRUONG_BAN -> 403 DEPARTMENT_SCOPE_NOT_ASSIGNED
        using (var req = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/department-head/dashboard", tokenUnassigned))
        {
            var res = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
            var err = await res.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("DEPARTMENT_SCOPE_NOT_ASSIGNED", err?.Code);
        }

        // TB_A reading/approving/rejecting Dept B tour -> 404 TOUR_NOT_FOUND
        using (var detailB = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/department-head/tours/{tourBId}", tokenA))
        {
            Assert.Equal(HttpStatusCode.NotFound, (await client.SendAsync(detailB)).StatusCode);
        }

        using (var approveB = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tourBId}/approve", tokenA))
        {
            Assert.Equal(HttpStatusCode.NotFound, (await client.SendAsync(approveB)).StatusCode);
        }

        using (var rejectB = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tourBId}/request-changes", tokenA))
        {
            rejectB.Content = JsonContent.Create(new RequestTourChangesRequest("Valid reason for testing"));
            Assert.Equal(HttpStatusCode.NotFound, (await client.SendAsync(rejectB)).StatusCode);
        }

        Assert.Equal(TourReviewRules.TourPendingReviewStatus, factory.GetTourStatus(tourBId));

        // Lists only return Dept A items
        using (var queueReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/department-head/tours/review-queue", tokenA))
        {
            var queueRes = await client.SendAsync(queueReq);
            Assert.Equal(HttpStatusCode.OK, queueRes.StatusCode);
            var queue = await queueRes.Content.ReadFromJsonAsync<PagedDepartmentToursResponse>();
            Assert.NotNull(queue);
            var item = Assert.Single(queue.Items);
            Assert.Equal(tourAId, item.TourId);
        }

        using (var depReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/department-head/departures", tokenA))
        {
            var depRes = await client.SendAsync(depReq);
            Assert.Equal(HttpStatusCode.OK, depRes.StatusCode);
            var deps = await depRes.Content.ReadFromJsonAsync<PagedDepartmentDeparturesResponse>();
            Assert.NotNull(deps);
            var dep = Assert.Single(deps.Items);
            Assert.Equal("DOT-A1", dep.Code);
            Assert.Equal(2, dep.BookingCount);
            Assert.Equal(5, dep.GuestCount);
        }
    }

    [Fact]
    public async Task ReviewLifecycle_ApproveAndRequestChanges_EnforceTransitionsValidationAuditAndMidSessionLock()
    {
        await using var factory = new DepartmentHeadApiFactory();
        using var client = factory.CreateClient();

        var deptA = factory.SeedDepartment("BAN_A", "Ban Noi Dia");
        var tbId = factory.SeedAccount("tb_flow", "tb.flow@dpv.local", "StrongPass1", [Role.DepartmentHeadRoleCode]);
        factory.AssignDepartmentHead(tbId, "staff-tb-flow", "Truong Ban Flow", deptA);

        var tour1 = factory.SeedTour("TOUR-101", "Tour Phu Quoc", deptA, TourReviewRules.TourPendingReviewStatus, "staff-mgr");
        var tour2 = factory.SeedTour("TOUR-102", "Tour Ha Long", deptA, TourReviewRules.TourPendingReviewStatus, "staff-mgr");

        var token = await LoginAndGetTokenAsync(client, "tb_flow", "StrongPass1");

        // 1. Approve tour1 -> 200 OK
        using (var approveReq = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tour1}/approve", token))
        {
            var res = await client.SendAsync(approveReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.Content.ReadFromJsonAsync<TourReviewActionResponse>();
            Assert.NotNull(body);
            Assert.Equal(TourReviewRules.TourApprovedStatus, body.Status);
            Assert.False(string.IsNullOrWhiteSpace(body.AuditLogId));
        }

        // 2. Second approve -> 409 INVALID_TOUR_STATUS_TRANSITION
        using (var secondApprove = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tour1}/approve", token))
        {
            var res = await client.SendAsync(secondApprove);
            Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
            var err = await res.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("INVALID_TOUR_STATUS_TRANSITION", err?.Code);
        }

        // 3. Request changes without valid reason -> 400 VALIDATION_ERROR
        using (var badReject = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tour2}/request-changes", token))
        {
            badReject.Content = JsonContent.Create(new RequestTourChangesRequest("short"));
            var res = await client.SendAsync(badReject);
            Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
            var err = await res.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("VALIDATION_ERROR", err?.Code);
        }

        // 4. Request changes with valid reason -> 200 OK + TU_CHOI + Audit
        using (var rejectReq = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/department-head/tours/{tour2}/request-changes", token))
        {
            rejectReq.Content = JsonContent.Create(new RequestTourChangesRequest("Can bo sung thong tin gia tre em va diem don."));
            var res = await client.SendAsync(rejectReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.Content.ReadFromJsonAsync<TourReviewActionResponse>();
            Assert.NotNull(body);
            Assert.Equal(TourReviewRules.TourRejectedStatus, body.Status);
            Assert.Equal("Can bo sung thong tin gia tre em va diem don.", body.Reason);
        }

        Assert.Equal(2, factory.GetAuditLogs().Count);

        // 5. Mid-session account lock -> still-valid JWT rejected with 403
        factory.ForceAccountStatus(tbId, Account.LockedStatus);
        using (var afterLock = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/department-head/dashboard", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(afterLock)).StatusCode);
        }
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

    public sealed class DepartmentHeadApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryDepartmentHeadPersistence _store = new();

        public string SeedAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var accountId = _store.GenerateObjectId();
            var account = Account.CreateSeededAccount(
                accountId,
                username,
                email.Trim().ToLowerInvariant(),
                hasher.Hash(plainPassword),
                utcNow);
            _store.SeedAccount(account, roleCodes, utcNow);
            return accountId;
        }

        public void ForceAccountStatus(string accountId, string status) => _store.ForceAccountStatus(accountId, status);

        public string SeedDepartment(string code, string name) => _store.SeedDepartment(code, name);

        public void AssignDepartmentHead(string accountId, string staffId, string staffName, string departmentId) =>
            _store.AssignDepartmentHead(accountId, staffId, staffName, departmentId);

        public string SeedTour(string code, string name, string departmentId, string status, string creatorStaffId) =>
            _store.SeedTour(code, name, departmentId, status, creatorStaffId);

        public void SeedDeparture(string tourId, string code, int capacity, int booked, long bookingCount, long guestCount) =>
            _store.SeedDeparture(tourId, code, capacity, booked, bookingCount, guestCount);

        public string? GetTourStatus(string tourId) => _store.GetTourStatus(tourId);

        public IReadOnlyList<SystemAuditLog> GetAuditLogs() => _store.AuditLogs;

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

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<ISystemAuditLogRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();
                services.RemoveAll<IDepartmentHeadScopeRepository>();
                services.RemoveAll<ITourReviewRepository>();
                services.RemoveAll<IDepartmentDepartureReadRepository>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<ISystemAuditLogRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
                services.AddSingleton<IDepartmentHeadScopeRepository>(_store);
                services.AddSingleton<ITourReviewRepository>(_store);
                services.AddSingleton<IDepartmentDepartureReadRepository>(_store);
            });
        }
    }

    private sealed class InMemoryDepartmentHeadPersistence :
        IAccountRepository,
        IRoleRepository,
        ISystemAuditLogRepository,
        ITransactionUnitOfWork,
        IDepartmentHeadScopeRepository,
        ITourReviewRepository,
        IDepartmentDepartureReadRepository
    {
        private int _seq;
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _rolesByAccount = new(StringComparer.Ordinal);
        private readonly Dictionary<string, AssignedDepartmentDto> _departments = new(StringComparer.Ordinal);
        private readonly Dictionary<string, (string StaffId, string StaffName, List<string> DeptIds)> _scopes = new(StringComparer.Ordinal);
        private readonly Dictionary<string, TourItem> _tours = new(StringComparer.Ordinal);
        private readonly List<DepartureItem> _departures = [];
        public List<SystemAuditLog> AuditLogs { get; } = [];

        private sealed class TourItem
        {
            public string Id { get; init; } = string.Empty;
            public string Code { get; init; } = string.Empty;
            public string Name { get; init; } = string.Empty;
            public string DepartmentId { get; init; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string CreatorStaffId { get; init; } = string.Empty;
            public string? ReviewerName { get; set; }
            public DateTime? ReviewedAtUtc { get; set; }
            public string? RejectionReason { get; set; }
        }

        private sealed class DepartureItem
        {
            public string Id { get; init; } = string.Empty;
            public string TourId { get; init; } = string.Empty;
            public string Code { get; init; } = string.Empty;
            public int Capacity { get; init; }
            public int Booked { get; init; }
            public long BookingCount { get; init; }
            public long GuestCount { get; init; }
        }

        public string GenerateObjectId()
        {
            var n = Interlocked.Increment(ref _seq);
            return $"507f1f77bcf86cd7{n:x8}";
        }

        public void SeedAccount(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            _accounts[account.Id] = account;
            _rolesByAccount[account.Id] = roleCodes.ToList();
        }

        public void ForceAccountStatus(string accountId, string status)
        {
            var acc = _accounts[accountId];
            _accounts[accountId] = new Account(
                acc.Id, acc.Username, acc.Email, acc.PasswordHash, status,
                acc.IsEmailVerified, acc.PhoneNumber, acc.FailedLoginCount,
                acc.LockedUntilUtc, acc.LastLoginAtUtc, acc.CreatedAtUtc, DateTime.UtcNow);
        }

        public string SeedDepartment(string code, string name)
        {
            var id = GenerateObjectId();
            _departments[id] = new AssignedDepartmentDto(id, code, name);
            return id;
        }

        public void AssignDepartmentHead(string accountId, string staffId, string staffName, string departmentId)
        {
            if (!_scopes.TryGetValue(accountId, out var entry))
            {
                entry = (staffId, staffName, new List<string>());
                _scopes[accountId] = entry;
            }
            entry.DeptIds.Add(departmentId);
        }

        public string SeedTour(string code, string name, string departmentId, string status, string creatorStaffId)
        {
            var id = GenerateObjectId();
            _tours[id] = new TourItem
            {
                Id = id,
                Code = code,
                Name = name,
                DepartmentId = departmentId,
                Status = status,
                CreatorStaffId = creatorStaffId
            };
            return id;
        }

        public void SeedDeparture(string tourId, string code, int capacity, int booked, long bookingCount, long guestCount)
        {
            _departures.Add(new DepartureItem
            {
                Id = GenerateObjectId(),
                TourId = tourId,
                Code = code,
                Capacity = capacity,
                Booked = booked,
                BookingCount = bookingCount,
                GuestCount = guestCount
            });
        }

        public string? GetTourStatus(string tourId) => _tours.GetValueOrDefault(tourId)?.Status;

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.GetValueOrDefault(accountId));

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail));

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Username == username));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.Any(a => a.Email == normalizedEmail));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.Any(a => a.Username == username));

        public Task CreateAsync(Account account, CancellationToken cancellationToken = default)
        {
            _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken cancellationToken = default)
        {
            _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken cancellationToken = default) =>
            Task.FromResult<Role?>(new Role($"role-{roleCode}", roleCode, roleCode, null));

        public string GenerateAssignmentId() => GenerateObjectId();

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
            string accountId, DateTime utcNow, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>(_rolesByAccount.GetValueOrDefault(accountId) ?? []);

        public string GenerateId() => GenerateObjectId();

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default)
        {
            AuditLogs.Add(auditLog);
            return Task.CompletedTask;
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken = default) =>
            operation(cancellationToken);

        public Task<DepartmentHeadScopeDto?> GetActiveScopeByAccountIdAsync(
            string accountId, DateTime utcNow, CancellationToken cancellationToken = default)
        {
            if (!_scopes.TryGetValue(accountId, out var entry))
                return Task.FromResult<DepartmentHeadScopeDto?>(null);

            var depts = entry.DeptIds.Select(id => _departments[id]).ToList();
            return Task.FromResult<DepartmentHeadScopeDto?>(
                new DepartmentHeadScopeDto(accountId, entry.StaffId, entry.StaffName, depts));
        }

        public Task<DepartmentHeadDashboardDataDto> GetDashboardDataAsync(
            IReadOnlyList<string> departmentIds, DateTime utcNow, CancellationToken cancellationToken = default)
        {
            var scoped = _tours.Values.Where(t => departmentIds.Contains(t.DepartmentId)).ToList();
            var counts = TourReviewRules.AllTourStatuses.ToDictionary(s => s, s => (long)scoped.Count(t => t.Status == s));
            return Task.FromResult(new DepartmentHeadDashboardDataDto(
                counts, counts[TourReviewRules.TourPendingReviewStatus],
                Array.Empty<TourReviewSummaryDto>(), Array.Empty<DepartmentDepartureSummaryDto>(), 0, 0));
        }

        public Task<PagedResult<TourReviewSummaryDto>> GetPagedToursAsync(
            DepartmentTourQueryCriteria criteria, CancellationToken cancellationToken = default)
        {
            var matched = _tours.Values
                .Where(t => criteria.DepartmentIds.Contains(t.DepartmentId) && criteria.AllowedStatuses.Contains(t.Status))
                .Select(t => new TourReviewSummaryDto(
                    t.Id, t.Code, t.Name, t.DepartmentId, _departments[t.DepartmentId].Name,
                    "Tham quan", 3, 2, 1500000m, "Manager", DateTime.UtcNow, t.Status, 0))
                .ToList();
            return Task.FromResult(new PagedResult<TourReviewSummaryDto>(matched, matched.Count, criteria.Page, criteria.PageSize));
        }

        public Task<TourReviewDetailDto?> GetTourDetailInScopeAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId))
                return Task.FromResult<TourReviewDetailDto?>(null);

            return Task.FromResult<TourReviewDetailDto?>(new TourReviewDetailDto(
                t.Id, t.Code, t.Name, "Short", "Full", 3, 2, 1500000m, null, null, 2, 20,
                t.DepartmentId, _departments[t.DepartmentId].Name, "type-1", "Tham quan", t.Status,
                t.CreatorStaffId, "Manager", DateTime.UtcNow,
                new TourLastReviewDto(t.ReviewerName, t.ReviewedAtUtc, t.RejectionReason),
                Array.Empty<TourPlaceDetailDto>(), Array.Empty<TourDepartureBriefDto>(),
                Array.Empty<TourReviewHistoryItemDto>(), TourReviewRules.GetAllowedReviewActions(t.Status)));
        }

        public Task<TourReviewDetailDto?> GetAdminTourDetailAsync(
            string tourId, CancellationToken cancellationToken = default)
        {
            var tour = _tours.GetValueOrDefault(tourId);
            return tour is null
                ? Task.FromResult<TourReviewDetailDto?>(null)
                : GetTourDetailInScopeAsync(tourId, [tour.DepartmentId], cancellationToken);
        }

        public Task<bool> TryUpdateAdminTourReviewStatusAsync(
            string tourId, string expectedCurrentStatus, string targetStatus, string? reviewerStaffProfileId,
            DateTime reviewedAtUtc, string? rejectionReason, CancellationToken cancellationToken = default)
        {
            var tour = _tours.GetValueOrDefault(tourId);
            return tour is null
                ? Task.FromResult(false)
                : TryUpdateTourReviewStatusAsync(tourId, [tour.DepartmentId], expectedCurrentStatus,
                    targetStatus, reviewerStaffProfileId ?? "", reviewedAtUtc, rejectionReason, cancellationToken);
        }

        public Task<TourReviewActionTargetDto?> GetTourForReviewActionAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId))
                return Task.FromResult<TourReviewActionTargetDto?>(null);
            return Task.FromResult<TourReviewActionTargetDto?>(
                new TourReviewActionTargetDto(t.Id, t.Code, t.Name, t.DepartmentId, t.Status, t.CreatorStaffId));
        }

        public Task<bool> TryUpdateTourReviewStatusAsync(
            string tourId, IReadOnlyList<string> departmentIds, string expectedCurrentStatus,
            string targetStatus, string reviewerStaffProfileId, DateTime reviewedAtUtc,
            string? rejectionReason, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId) || t.Status != expectedCurrentStatus)
                return Task.FromResult(false);

            t.Status = targetStatus;
            t.ReviewedAtUtc = reviewedAtUtc;
            t.RejectionReason = rejectionReason;
            return Task.FromResult(true);
        }

        public Task<bool> IsTourInScopeAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            return Task.FromResult(t is not null && departmentIds.Contains(t.DepartmentId));
        }

        public Task<PagedResult<DepartmentDepartureSummaryDto>> GetPagedDeparturesAsync(
            DepartmentDepartureQueryCriteria criteria, CancellationToken cancellationToken = default)
        {
            var tourIdsInScope = _tours.Values
                .Where(t => criteria.DepartmentIds.Contains(t.DepartmentId))
                .ToDictionary(t => t.Id);

            var matched = _departures
                .Where(d => tourIdsInScope.ContainsKey(d.TourId))
                .Select(d =>
                {
                    var tour = tourIdsInScope[d.TourId];
                    return new DepartmentDepartureSummaryDto(
                        d.Id, d.Code, tour.Id, tour.Code, tour.Name,
                        DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(8),
                        d.Capacity, d.Booked, Math.Max(0, d.Capacity - d.Booked),
                        "MO_DANG_KY", d.BookingCount, d.GuestCount);
                })
                .ToList();

            return Task.FromResult(new PagedResult<DepartmentDepartureSummaryDto>(
                matched, matched.Count, criteria.Page, criteria.PageSize));
        }
    }
}

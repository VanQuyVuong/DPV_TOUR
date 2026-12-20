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
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class ManagerEndpointsTests : IClassFixture<ManagerEndpointsTests.ManagerApiFactory>
{
    private readonly ManagerApiFactory _factory;

    public ManagerEndpointsTests(ManagerApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToManagerEndpoints_Return401()
    {
        using var client = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/manager/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/manager/departments")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/manager/tours")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/manager/departures")).StatusCode);
    }

    [Theory]
    [InlineData(Role.AdminRoleCode, "mgr_deny_adm")]
    [InlineData(Role.DepartmentHeadRoleCode, "mgr_deny_tb")]
    [InlineData(Role.GuideRoleCode, "mgr_deny_hdv")]
    [InlineData(Role.CustomerRoleCode, "mgr_deny_cus")]
    public async Task NonManagerRoles_ToManagerEndpoints_Return403(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount(username, $"{username}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAsync(client, username, "StrongPass1");

        foreach (var path in new[]
        {
            "/api/v1/manager/dashboard",
            "/api/v1/manager/lookups",
            "/api/v1/manager/departments",
            "/api/v1/manager/tours",
            "/api/v1/manager/departures"
        })
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, path);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req)).StatusCode);
        }
    }

    [Fact]
    public async Task ManagerRole_CanAccessDashboard_Departments_Tours_Departures()
    {
        using var client = _factory.CreateClient();
        _factory.SeedAccount("mgr_ok", "mgr_ok@dpv.local", "StrongPass1", [Role.ManagerRoleCode]);
        var token = await LoginAsync(client, "mgr_ok", "StrongPass1");

        foreach (var path in new[]
        {
            "/api/v1/manager/dashboard",
            "/api/v1/manager/lookups",
            "/api/v1/manager/departments",
            "/api/v1/manager/tours",
            "/api/v1/manager/departures"
        })
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, path);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(req)).StatusCode);
        }
    }

    private static async Task<string> LoginAsync(HttpClient client, string username, string password)
    {
        var res = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.AccessToken;
    }

    public sealed class ManagerApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryAuthStore _authStore = new();

        public void SeedAccount(string username, string email, string password, IReadOnlyList<string> roles)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            _authStore.AddAccount(username, email, hasher.Hash(password), roles);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("MongoDb:ConnectionString", "mongodb://127.0.0.1:27017/?replicaSet=rs0");
            builder.UseSetting("MongoDb:DatabaseName", "dpv_test_manager_http");
            builder.UseSetting("Jwt:SecretKey", "integration-test-jwt-secret-key-min-32-chars!!");
            builder.UseSetting("Otp:SecretKey", "integration-test-otp-secret-key-min-32-chars!!");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<ISystemAuditLogRepository>();
                services.RemoveAll<IManagerStaffResolver>();
                services.RemoveAll<IManagerLookupRepository>();
                services.RemoveAll<IManagerDepartmentRepository>();
                services.RemoveAll<IManagerTourRepository>();
                services.RemoveAll<IManagerDepartureRepository>();

                services.AddSingleton<IAccountRepository>(_authStore);
                services.AddSingleton<IRoleRepository>(_authStore);
                services.AddSingleton<ISystemAuditLogRepository>(new NoOpAuditRepo());
                services.AddSingleton<IManagerStaffResolver>(new StubStaffResolver());
                services.AddSingleton<IManagerLookupRepository>(new StubLookupRepo());
                services.AddSingleton<IManagerDepartmentRepository>(new StubDepartmentRepo());
                services.AddSingleton<IManagerTourRepository>(new StubTourRepo());
                services.AddSingleton<IManagerDepartureRepository>(new StubDepartureRepo());
            });
        }
    }

    private sealed class NoOpAuditRepo : ISystemAuditLogRepository
    {
        public string GenerateId() => "audit-1";
        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class StubStaffResolver : IManagerStaffResolver
    {
        public Task<ManagerStaffContextDto?> GetActiveStaffByAccountIdAsync(string accountId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerStaffContextDto?>(new ManagerStaffContextDto(accountId, "staff-1", "Manager", "NS-01"));
    }

    private sealed class StubLookupRepo : IManagerLookupRepository
    {
        public Task<ManagerLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerLookupsDto([], [], [], [], []));

        public Task<ManagerDashboardDto> GetDashboardAsync(DateTime utcNow, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDashboardDto(
                1, 1, ManagerRules.OfficialTourStatuses.ToDictionary(s => s, _ => 0L),
                0, 0, 0, 0, [], [], null, false));
    }

    private sealed class StubDepartmentRepo : IManagerDepartmentRepository
    {
        public Task<PagedResult<ManagerDepartmentSummaryDto>> GetPagedAsync(ManagerDepartmentQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerDepartmentSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerDepartmentDetailDto?> GetDetailAsync(string departmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartmentDetailDto?>(null);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) => Task.FromResult(false);
        public Task<bool> ExistsActiveByIdAsync(string departmentId, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<ManagerDepartmentSummaryDto> CreateAsync(CreateManagerDepartmentRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerDepartmentSummaryDto?> UpdateAsync(string departmentId, UpdateManagerDepartmentRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerDepartmentSummaryDto?> UpdateStatusAsync(string departmentId, string targetStatus, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerDepartmentAssignmentResult> AssignStaffAsync(AssignDepartmentStaffRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerDepartmentAssignmentDto?> EndAssignmentAsync(string departmentId, string assignmentId, DateTime endedAtUtc, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }

    private sealed class StubTourRepo : IManagerTourRepository
    {
        public Task<PagedResult<ManagerTourSummaryDto>> GetPagedAsync(ManagerTourQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerTourSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerTourDetailDto?> GetDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerTourDetailDto?>(null);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) => Task.FromResult(false);
        public Task<bool> TourTypeExistsAsync(string tourTypeId, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> AllPlacesExistAsync(IReadOnlyList<string> placeIds, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<ManagerTourSnapshotDto?> GetSnapshotAsync(string tourId, CancellationToken cancellationToken = default) => Task.FromResult<ManagerTourSnapshotDto?>(null);
        public Task<string> CreateAsync(CreateManagerTourRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> UpdateAsync(string tourId, UpdateManagerTourRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> TryTransitionStatusAsync(
            string tourId,
            string expectedStatus,
            string targetStatus,
            bool clearRejectionReason,
            CancellationToken cancellationToken = default,
            string? rejectionReason = null,
            DateTime? reviewedAtUtc = null) => throw new NotImplementedException();
    }

    private sealed class StubDepartureRepo : IManagerDepartureRepository
    {
        public Task<PagedResult<ManagerDepartureSummaryDto>> GetPagedAsync(ManagerDepartureQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerDepartureSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerDepartureDetailDto?> GetDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartureDetailDto?>(null);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) => Task.FromResult(false);
        public Task<ManagerDepartureSnapshotDto?> GetSnapshotAsync(string departureId, CancellationToken cancellationToken = default) => Task.FromResult<ManagerDepartureSnapshotDto?>(null);
        public Task<string> CreateAsync(CreateManagerDepartureRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> UpdateAsync(string departureId, UpdateManagerDepartureRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> TryTransitionStatusAsync(string departureId, string expectedStatus, string targetStatus, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> ReplaceItineraryAsync(string departureId, IReadOnlyList<ManagerItineraryItemInput> items, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerGuideAssignmentResult> AssignGuideAsync(AssignDepartureGuideRecord record, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<ManagerDepartureGuideAssignmentDto?> CancelGuideAssignmentAsync(string departureId, string assignmentId, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }

    private sealed class InMemoryAuthStore : IAccountRepository, IRoleRepository
    {
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _rolesByAccount = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Role> _roles = Role.OfficialRoleCodes
            .ToDictionary(c => c, c => new Role($"role-{c}", c, c), StringComparer.Ordinal);

        public void AddAccount(string username, string email, string passwordHash, IReadOnlyList<string> roles)
        {
            var id = $"acc-{_accounts.Count + 1}";
            var account = Account.CreateSeededAccount(id, username, email.Trim().ToLowerInvariant(), passwordHash, DateTime.UtcNow);
            _accounts[id] = account;
            _rolesByAccount[id] = roles.ToList();
        }

        public string GenerateId() => $"id-{Guid.NewGuid():N}";
        public string GenerateAssignmentId() => $"asg-{Guid.NewGuid():N}";
        public Task<Account?> GetByIdAsync(string accountId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.GetValueOrDefault(accountId));
        public Task<Account?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.FirstOrDefault(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)));
        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.FirstOrDefault(a => string.Equals(a.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)));
        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.Any(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)));
        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
            Task.FromResult(_accounts.Values.Any(a => string.Equals(a.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)));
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
            Task.FromResult(_roles.GetValueOrDefault(roleCode));
        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>(_rolesByAccount.GetValueOrDefault(accountId) ?? []);
        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Guides.Responses;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class GuidesEndpointsTests : IClassFixture<GuidesEndpointsTests.GuidesApiFactory>
{
    private readonly GuidesApiFactory _factory;

    public GuidesEndpointsTests(GuidesApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequests_ToAllHdvEndpoints_Return401()
    {
        using var client = _factory.CreateClient();
        const string depId = "676000000000000000000101";

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/guides/me/departures")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"/api/v1/departures/{depId}/guide-detail")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"/api/v1/departures/{depId}/passengers")).StatusCode);
    }

    [Theory]
    [InlineData(Role.AdminRoleCode, "hdv_test_admin")]
    [InlineData(Role.ManagerRoleCode, "hdv_test_mgr")]
    [InlineData(Role.DepartmentHeadRoleCode, "hdv_test_tb")]
    [InlineData(Role.CustomerRoleCode, "hdv_test_cus")]
    public async Task NonHdvRoles_ToAllHdvEndpoints_Return403Forbidden(string roleCode, string username)
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var uniqueUser = $"{username}_{suffix}";
        _factory.SeedAccount(uniqueUser, $"{uniqueUser}@dpv.local", "StrongPass1", [roleCode]);
        var token = await LoginAndGetTokenAsync(client, uniqueUser, "StrongPass1");
        const string depId = "676000000000000000000101";

        using (var req1 = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/guides/me/departures", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req1)).StatusCode);
        }

        using (var req2 = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depId}/guide-detail", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req2)).StatusCode);
        }

        using (var req3 = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depId}/passengers", token))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req3)).StatusCode);
        }
    }

    [Fact]
    public async Task HdvEndpoints_EnforceLiveAccountStatusAndAntiSpoofingAndCrossGuideDenial()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var guideAUser = $"hdv_a_{suffix}";
        var guideBUser = $"hdv_b_{suffix}";
        var guideNoProfileUser = $"hdv_np_{suffix}";

        var accAId = _factory.SeedAccount(guideAUser, $"{guideAUser}@dpv.local", "GuidePass1", [Role.GuideRoleCode]);
        var accBId = _factory.SeedAccount(guideBUser, $"{guideBUser}@dpv.local", "GuidePass1", [Role.GuideRoleCode]);
        _factory.SeedAccount(guideNoProfileUser, $"{guideNoProfileUser}@dpv.local", "GuidePass1", [Role.GuideRoleCode]);

        var staffAId = _factory.SeedGuideProfile(accAId, $"NS-A-{suffix}", "Nguyen Tuan Anh");
        var staffBId = _factory.SeedGuideProfile(accBId, $"NS-B-{suffix}", "Le Thu Thao");

        var depAId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        var depBId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        var depRevokedId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        var depHiddenCancelledId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        var depMissingId = MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        _factory.SeedDeparture(depAId, $"DOT-A-{suffix}", GuideScheduleRules.DepartureStatusInProgress, "Ha Long 3N2D", staffAId, GuideScheduleRules.AssignmentStatusConfirmed);
        _factory.SeedDeparture(depBId, $"DOT-B-{suffix}", GuideScheduleRules.DepartureStatusOpen, "Da Lat 4N3D", staffBId, GuideScheduleRules.AssignmentStatusAssigned);
        _factory.SeedDeparture(depRevokedId, $"DOT-REV-{suffix}", GuideScheduleRules.DepartureStatusOpen, "Phu Quoc", staffAId, GuideScheduleRules.AssignmentStatusCancelled);
        _factory.SeedDeparture(depHiddenCancelledId, $"DOT-CAN-{suffix}", GuideScheduleRules.DepartureStatusCancelled, "Sapa", staffAId, GuideScheduleRules.AssignmentStatusConfirmed);

        _factory.SeedPassenger(depAId, "BK-2026-001", "Tran Anh Tuan", "NGUOI_LON", "NAM", "VN", true, "0912456789", "079095001234", "An chay truong");
        _factory.SeedPassenger(depAId, "BK-2026-001", "Pham Thu Trang", "NGUOI_LON", "NU", "VN", false, "0988777666", "079096009876", "Di ung hai san");
        _factory.SeedPassenger(depBId, "BK-2026-999", "Khach Doan Khac", "NGUOI_LON", "NAM", "VN", true, "0900111222", "079090005555", null);

        var tokenA = await LoginAndGetTokenAsync(client, guideAUser, "GuidePass1");
        var tokenNoProfile = await LoginAndGetTokenAsync(client, guideNoProfileUser, "GuidePass1");

        // 1. Account without HO_SO_NHAN_SU: HDV-01 returns 200 empty + hasStaffProfile=false; HDV-02/03 return 403
        using (var npListReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/guides/me/departures", tokenNoProfile))
        {
            var res = await client.SendAsync(npListReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.Content.ReadFromJsonAsync<PagedGuideDeparturesResponse>();
            Assert.NotNull(body);
            Assert.False(body.HasStaffProfile);
            Assert.Null(body.GuideProfile);
            Assert.Empty(body.Items);
        }

        using (var npDetailReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depAId}/guide-detail", tokenNoProfile))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(npDetailReq)).StatusCode);
        }

        using (var npPaxReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depAId}/passengers", tokenNoProfile))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(npPaxReq)).StatusCode);
        }

        // 2. HDV-01 with client spoofing params (?guideId=staffBId&staffId=staffBId&accountId=accBId) must ignore client IDs
        using (var spoofReq = CreateAuthorizedRequest(
                   HttpMethod.Get,
                   $"/api/v1/guides/me/departures?scope=ALL&guideId={staffBId}&staffId={staffBId}&accountId={accBId}",
                   tokenA))
        {
            var res = await client.SendAsync(spoofReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var body = await res.Content.ReadFromJsonAsync<PagedGuideDeparturesResponse>();
            Assert.NotNull(body);
            Assert.True(body.HasStaffProfile);
            Assert.Equal(staffAId, body.GuideProfile?.StaffProfileId);
            Assert.Single(body.Items);
            Assert.Equal(depAId, body.Items[0].DepartureId);
        }

        // 3. HDV-02 & HDV-03: cross-guide denial (403), revoked assignment (403), cancelled departure (403), missing (404), malformed (400)
        foreach (var deniedId in new[] { depBId, depRevokedId, depHiddenCancelledId })
        {
            using var dReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{deniedId}/guide-detail", tokenA);
            var dRes = await client.SendAsync(dReq);
            Assert.Equal(HttpStatusCode.Forbidden, dRes.StatusCode);
            var dErr = await dRes.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("GUIDE_DEPARTURE_ACCESS_DENIED", dErr?.Code);

            using var pReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{deniedId}/passengers", tokenA);
            var pRes = await client.SendAsync(pReq);
            Assert.Equal(HttpStatusCode.Forbidden, pRes.StatusCode);
            var pErr = await pRes.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("GUIDE_DEPARTURE_ACCESS_DENIED", pErr?.Code);
        }

        using (var missingReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depMissingId}/guide-detail", tokenA))
        {
            var missingRes = await client.SendAsync(missingReq);
            Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);
            var missingErr = await missingRes.Content.ReadFromJsonAsync<ApiError>();
            Assert.Equal("DEPARTURE_NOT_FOUND", missingErr?.Code);
        }

        using (var badIdReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/departures/invalid-id/passengers", tokenA))
        {
            Assert.Equal(HttpStatusCode.BadRequest, (await client.SendAsync(badIdReq)).StatusCode);
        }

        // 4. HDV-02 & HDV-03 success + raw JSON privacy verification
        using (var okDetailReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depAId}/guide-detail", tokenA))
        {
            var okDetailRes = await client.SendAsync(okDetailReq);
            Assert.Equal(HttpStatusCode.OK, okDetailRes.StatusCode);
            var rawDetail = await okDetailRes.Content.ReadAsStringAsync();

            Assert.DoesNotContain("passwordHash", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("password_hash", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("giaNguoiLon", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("gia_nguoi_lon", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("tongTien", rawDetail, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("paymentStatus", rawDetail, StringComparison.OrdinalIgnoreCase);
        }

        using (var okPaxReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/departures/{depAId}/passengers", tokenA))
        {
            var okPaxRes = await client.SendAsync(okPaxReq);
            Assert.Equal(HttpStatusCode.OK, okPaxRes.StatusCode);
            var rawPax = await okPaxRes.Content.ReadAsStringAsync();

            // Must NOT leak plaintext IDs, non-contact phone, financial fields, or auth secrets
            Assert.DoesNotContain("079095001234", rawPax, StringComparison.Ordinal);
            Assert.DoesNotContain("079096009876", rawPax, StringComparison.Ordinal);
            Assert.DoesNotContain("0988777666", rawPax, StringComparison.Ordinal);
            Assert.DoesNotContain("passwordHash", rawPax, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("tongTien", rawPax, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("paymentStatus", rawPax, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("currency", rawPax, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Khach Doan Khac", rawPax, StringComparison.Ordinal);

            // Must preserve masked doc numbers and contact person phone
            Assert.Contains("****1234", rawPax, StringComparison.Ordinal);
            Assert.Contains("****9876", rawPax, StringComparison.Ordinal);
            Assert.Contains("0912456789", rawPax, StringComparison.Ordinal);

            var parsed = await okPaxRes.Content.ReadFromJsonAsync<PagedGuidePassengersResponse>();
            Assert.NotNull(parsed);
            Assert.Equal(2, parsed.TotalCount);
            Assert.Equal(2, parsed.Departure.TotalPassengers);
        }

        // 5. Live revocation: locking HDV A immediately invalidates existing JWT on all HDV endpoints
        _factory.ForceAccountStatus(accAId, Account.LockedStatus);

        using (var revokedReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/guides/me/departures", tokenA))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(revokedReq)).StatusCode);
        }
    }

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string path, string token)
    {
        var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var res = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        return body.AccessToken;
    }

    public sealed class GuidesApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryGuideApiStore _store = new();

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

        public string SeedGuideProfile(string accountId, string staffCode, string fullName) =>
            _store.SeedGuideProfile(accountId, staffCode, fullName);

        public void SeedDeparture(
            string departureId,
            string departureCode,
            string departureStatus,
            string tourName,
            string assignedStaffId,
            string assignmentStatus) =>
            _store.SeedDeparture(departureId, departureCode, departureStatus, tourName, assignedStaffId, assignmentStatus);

        public void SeedPassenger(
            string departureId,
            string bookingCode,
            string fullName,
            string passengerType,
            string? gender,
            string? nationality,
            bool isContactPerson,
            string? contactPhone,
            string? rawDocumentNumber,
            string? specialNote) =>
            _store.SeedPassenger(
                departureId, bookingCode, fullName, passengerType, gender,
                nationality, isContactPerson, contactPhone, rawDocumentNumber, specialNote);

        public void ForceAccountStatus(string accountId, string status) => _store.ForceAccountStatus(accountId, status);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("MongoDb:ConnectionString", "mongodb://127.0.0.1:27017/?replicaSet=rs0");
            builder.UseSetting("MongoDb:DatabaseName", "dpv_tour_dulich_test_hdv");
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
                services.RemoveAll<IGuideScheduleRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IGuideScheduleRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryGuideApiStore :
        IAccountRepository,
        IRoleRepository,
        IGuideScheduleRepository,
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
        private readonly List<AccountRoleAssignment> _roleAssignments = [];
        private readonly Dictionary<string, GuideStaffProfileSummaryDto> _guideProfilesByAccountId = new(StringComparer.Ordinal);
        private readonly Dictionary<string, (string StaffId, GuideAssignedDepartureItemDto Item)> _departures = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<GuidePassengerItemDto>> _passengers = new(StringComparer.Ordinal);

        public string GenerateId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        public void SeedAccountWithRoles(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts[account.Id] = account;
                foreach (var roleCode in roleCodes)
                {
                    var role = _rolesByCode[roleCode];
                    _roleAssignments.Add(new AccountRoleAssignment(GenerateAssignmentId(), account.Id, role.Id, utcNow));
                }
            }
        }

        public void ForceAccountStatus(string accountId, string status)
        {
            lock (_lock)
            {
                if (_accounts.TryGetValue(accountId, out var acc))
                {
                    acc.ApplyAdministrativeStatus(status, DateTime.UtcNow);
                }
            }
        }

        public string SeedGuideProfile(string accountId, string staffCode, string fullName)
        {
            lock (_lock)
            {
                var staffId = GenerateId();
                _guideProfilesByAccountId[accountId] = new GuideStaffProfileSummaryDto(staffId, staffCode, fullName, "DANG_LAM_VIEC");
                return staffId;
            }
        }

        public void SeedDeparture(
            string departureId,
            string departureCode,
            string departureStatus,
            string tourName,
            string assignedStaffId,
            string assignmentStatus)
        {
            lock (_lock)
            {
                var start = DateTime.UtcNow.AddDays(1);
                _departures[departureId] = (assignedStaffId, new GuideAssignedDepartureItemDto(
                    DepartureId: departureId,
                    DepartureCode: departureCode,
                    TourId: GenerateId(),
                    TourCode: "TOUR-TEST",
                    TourName: tourName,
                    TourTypeName: "Tham quan",
                    DepartmentName: "Ban Noi Dia",
                    DurationDays: 3,
                    DurationNights: 2,
                    StartDateUtc: start,
                    EndDateUtc: start.AddDays(2),
                    DepartureStatus: departureStatus,
                    MaxCapacity: 24,
                    BookedCount: 12,
                    AssignmentId: GenerateId(),
                    GuideRole: GuideScheduleRules.GuideRoleMain,
                    AssignmentStatus: assignmentStatus,
                    AssignedAtUtc: start.AddDays(-5),
                    AssignmentNote: "Ghi chu phan cong"));
            }
        }

        public void SeedPassenger(
            string departureId,
            string bookingCode,
            string fullName,
            string passengerType,
            string? gender,
            string? nationality,
            bool isContactPerson,
            string? contactPhone,
            string? rawDocumentNumber,
            string? specialNote)
        {
            lock (_lock)
            {
                if (!_passengers.TryGetValue(departureId, out var list))
                {
                    list = [];
                    _passengers[departureId] = list;
                }

                list.Add(new GuidePassengerItemDto(
                    PassengerId: GenerateId(),
                    BookingCode: bookingCode,
                    FullName: fullName,
                    PassengerType: passengerType,
                    Gender: gender,
                    Nationality: nationality,
                    IsContactPerson: isContactPerson,
                    ContactPhone: isContactPerson ? contactPhone : null,
                    MaskedDocumentNumber: GuideScheduleRules.MaskDocumentNumber(rawDocumentNumber),
                    SpecialNote: specialNote));
            }
        }

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.TryGetValue(accountId, out var a) ? a : null);
        }
        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Email == normalizedEmail));
        }
        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Values.FirstOrDefault(a => a.Username == username));
        }
        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) => Task.FromResult(false);
        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) => Task.FromResult(false);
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
            lock (_lock) return Task.FromResult(_rolesByCode.TryGetValue(roleCode, out var r) ? r : null);
        }
        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            lock (_lock) _roleAssignments.Add(assignment);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var rolesById = _rolesByCode.Values.ToDictionary(r => r.Id);
                var result = _roleAssignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a => rolesById[a.RoleId].Code)
                    .Distinct(StringComparer.Ordinal)
                    .OrderBy(c => c, StringComparer.Ordinal)
                    .ToList();
                return Task.FromResult<IReadOnlyList<string>>(result);
            }
        }

        public Task<GuideStaffProfileSummaryDto?> GetGuideProfileByAccountIdAsync(string accountId, CancellationToken ct = default)
        {
            lock (_lock)
            {
                return Task.FromResult(_guideProfilesByAccountId.TryGetValue(accountId, out var profile) ? profile : null);
            }
        }

        public Task<PagedResult<GuideAssignedDepartureItemDto>> GetAssignedDeparturesAsync(
            GuideScheduleQueryCriteria criteria,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var matched = _departures.Values
                    .Where(x => x.StaffId == criteria.StaffProfileId)
                    .Select(x => x.Item)
                    .Where(d => GuideScheduleRules.IsActiveAssignmentStatus(d.AssignmentStatus))
                    .Where(d => criteria.AllowedDepartureStatuses.Contains(d.DepartureStatus, StringComparer.Ordinal))
                    .OrderBy(d => d.StartDateUtc)
                    .ToList();

                var paged = matched.Skip((criteria.Page - 1) * criteria.PageSize).Take(criteria.PageSize).ToList();
                return Task.FromResult(new PagedResult<GuideAssignedDepartureItemDto>(paged, matched.Count, criteria.Page, criteria.PageSize));
            }
        }

        public Task<GuideDepartureDetailLookupResult> GetAssignedDepartureDetailAsync(
            string departureId,
            string staffProfileId,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_departures.TryGetValue(departureId, out var entry))
                {
                    return Task.FromResult(new GuideDepartureDetailLookupResult(false, false, null));
                }

                if (entry.StaffId != staffProfileId ||
                    !GuideScheduleRules.IsActiveAssignmentStatus(entry.Item.AssignmentStatus) ||
                    !GuideScheduleRules.IsVisibleDepartureStatus(entry.Item.DepartureStatus))
                {
                    return Task.FromResult(new GuideDepartureDetailLookupResult(true, false, null));
                }

                var d = entry.Item;
                var detail = new GuideDepartureDetailDto(
                    DepartureId: d.DepartureId,
                    DepartureCode: d.DepartureCode,
                    DepartureStatus: d.DepartureStatus,
                    StartDateUtc: d.StartDateUtc,
                    EndDateUtc: d.EndDateUtc,
                    MaxCapacity: d.MaxCapacity,
                    BookedCount: d.BookedCount,
                    TourId: d.TourId,
                    TourCode: d.TourCode,
                    TourName: d.TourName,
                    TourTypeName: d.TourTypeName,
                    ShortDescription: "Mo ta ngan",
                    Description: "Mo ta chi tiet",
                    DurationDays: d.DurationDays,
                    DurationNights: d.DurationNights,
                    DepartmentName: d.DepartmentName,
                    MyAssignment: new GuideMyAssignmentDto(d.AssignmentId, d.GuideRole, d.AssignmentStatus, d.AssignedAtUtc, d.AssignmentNote),
                    CoGuides: [],
                    DepartmentContacts: [],
                    Itinerary: [],
                    TourPlaces: [],
                    OperationalNotes: []);

                return Task.FromResult(new GuideDepartureDetailLookupResult(true, true, detail));
            }
        }

        public Task<GuideDeparturePassengersLookupResult> GetAssignedDeparturePassengersAsync(
            GuidePassengerQueryCriteria criteria,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (!_departures.TryGetValue(criteria.DepartureId, out var entry))
                {
                    return Task.FromResult(new GuideDeparturePassengersLookupResult(false, false, null));
                }

                if (entry.StaffId != criteria.StaffProfileId ||
                    !GuideScheduleRules.IsActiveAssignmentStatus(entry.Item.AssignmentStatus) ||
                    !GuideScheduleRules.IsVisibleDepartureStatus(entry.Item.DepartureStatus))
                {
                    return Task.FromResult(new GuideDeparturePassengersLookupResult(true, false, null));
                }

                var all = _passengers.TryGetValue(criteria.DepartureId, out var list) ? list : [];
                var header = new GuideDeparturePassengersHeaderDto(
                    entry.Item.DepartureId, entry.Item.DepartureCode, entry.Item.TourName,
                    entry.Item.StartDateUtc, entry.Item.EndDateUtc,
                    all.Select(p => p.BookingCode).Distinct().Count(), all.Count);

                return Task.FromResult(new GuideDeparturePassengersLookupResult(
                    true,
                    true,
                    new GuideDeparturePassengersDto(
                        header,
                        new PagedResult<GuidePassengerItemDto>(all, all.Count, criteria.Page, criteria.PageSize))));
            }
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken ct = default) =>
            operation(ct);
    }
}

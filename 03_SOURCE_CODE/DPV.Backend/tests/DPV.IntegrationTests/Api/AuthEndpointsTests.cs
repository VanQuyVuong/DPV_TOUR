using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using DPV_BACKEND;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DPV.IntegrationTests.Api;

public sealed class AuthEndpointsTests : IClassFixture<AuthEndpointsTests.AuthApiFactory>
{
    private readonly AuthApiFactory _factory;

    public AuthEndpointsTests(AuthApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task DirectRegisterEndpoint_IsRemoved_Returns404()
    {
        using var client = _factory.CreateClient();

        var res = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RequestRegisterOtpRequest("bypass_user", "bypass@dpv.vn", "StrongPass1"));

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task OtpRegistration_Verify_Login_Me_And_RoleWorkspaces_EndToEnd()
    {
        using var client = _factory.CreateClient();

        // 1. Request OTP
        var reqRes = await client.PostAsJsonAsync(
            "/api/v1/auth/register/request-otp",
            new RequestRegisterOtpRequest("demo_customer", "Demo.Customer@DPV.vn", "StrongPass1"));

        Assert.Equal(HttpStatusCode.Accepted, reqRes.StatusCode);
        var reqBody = await reqRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("StrongPass1", reqBody, StringComparison.Ordinal);
        Assert.DoesNotContain("passwordHash", reqBody, StringComparison.OrdinalIgnoreCase);

        Assert.True(_factory.EmailCapture.TryGetLatestOtp("demo.customer@dpv.vn", out var otpCode));
        Assert.Equal(6, otpCode.Length);
        Assert.DoesNotContain(otpCode, reqBody, StringComparison.Ordinal);

        // 2. Verify OTP -> 201 Created, verified email, NO accessToken issued
        var verifyRes = await client.PostAsJsonAsync(
            "/api/v1/auth/register/verify-otp",
            new VerifyRegisterOtpRequest("demo.customer@dpv.vn", otpCode));

        Assert.Equal(HttpStatusCode.Created, verifyRes.StatusCode);
        var verifyRaw = await verifyRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("accessToken", verifyRaw, StringComparison.OrdinalIgnoreCase);

        var verified = await verifyRes.Content.ReadFromJsonAsync<VerifyRegisterOtpResponse>();
        Assert.NotNull(verified);
        Assert.Equal("demo_customer", verified.Username);
        Assert.Equal("demo.customer@dpv.vn", verified.Email);
        Assert.True(verified.EmailVerified);
        Assert.Equal(Account.ActiveStatus, verified.Status);
        Assert.Equal([Role.CustomerRoleCode], verified.Roles);

        // 3. Login manually with username (ten_dang_nhap) + password
        var loginRes = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("demo_customer", "StrongPass1"));
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        Assert.Equal("Bearer", login.TokenType);
        Assert.Equal(900, login.ExpiresInSeconds);
        Assert.False(string.IsNullOrWhiteSpace(login.AccessToken));

        // 4. Anonymous /me and workspaces return 401
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/workspaces/admin")).StatusCode);

        // 5. Authenticated /me returns verified customer
        using (var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me"))
        {
            meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            var meRes = await client.SendAsync(meReq);
            Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

            var me = await meRes.Content.ReadFromJsonAsync<CurrentUserResponse>();
            Assert.NotNull(me);
            Assert.Equal(verified.AccountId, me.AccountId);
            Assert.Equal("demo_customer", me.Username);
            Assert.True(me.EmailVerified);
            Assert.Equal([Role.CustomerRoleCode], me.Roles);
            Assert.NotNull(me.LastLoginAtUtc);
        }

        // 6. Server-side Role Authorization: KHACH_HANG can access /workspaces/khach-hang -> 200
        using (var okWsReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/workspaces/khach-hang"))
        {
            okWsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            var wsRes = await client.SendAsync(okWsReq);
            Assert.Equal(HttpStatusCode.OK, wsRes.StatusCode);

            var ws = await wsRes.Content.ReadFromJsonAsync<RoleWorkspaceAccessResponse>();
            Assert.NotNull(ws);
            Assert.Equal(Role.CustomerRoleCode, ws.RoleCode);
            Assert.Equal("demo_customer", ws.Username);
        }

        // 7. Server-side Role Authorization: KHACH_HANG tampering URL to other 4 roles -> ALL 403 Forbidden
        foreach (var forbiddenPath in new[]
        {
            "/api/v1/workspaces/admin",
            "/api/v1/workspaces/quan-ly-tong",
            "/api/v1/workspaces/truong-ban",
            "/api/v1/workspaces/hdv"
        })
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, forbiddenPath);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            var res = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        }
    }

    [Fact]
    public async Task MultiRoleStaffAccount_CanAccessAssignedWorkspaces_AndBlockedFromUnassignedWorkspaces()
    {
        using var client = _factory.CreateClient();

        _factory.SeedInternalAccount("staff_dual", "staff.dual@dpv.vn", "StaffPass1", [Role.AdminRoleCode, Role.DepartmentHeadRoleCode]);

        var loginRes = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("staff_dual", "StaffPass1"));
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);

        using (var adminReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/workspaces/admin"))
        {
            adminReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(adminReq)).StatusCode);
        }

        using (var deptReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/workspaces/truong-ban"))
        {
            deptReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(deptReq)).StatusCode);
        }

        using (var hdvReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/workspaces/hdv"))
        {
            hdvReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(hdvReq)).StatusCode);
        }
    }

    [Fact]
    public async Task Login_InvalidPassword_Returns401_AndGlobalExceptionMiddlewareFormatsProblemJson()
    {
        using var client = _factory.CreateClient();
        _factory.SeedInternalAccount("wrongpwd_user", "wrongpwd@dpv.vn", "StrongPass1", [Role.CustomerRoleCode]);

        var res = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("wrongpwd_user", "WrongPass9"));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(error);
        Assert.Equal("INVALID_CREDENTIALS", error.Code);
        Assert.False(string.IsNullOrWhiteSpace(error.TraceId));
    }

    [Fact]
    public async Task OtpRateLimiter_BlocksSixthRequestPerHour_With429AndRetryAfter()
    {
        await using var strictFactory = new AuthApiFactory(otpIpLimitPerHour: 5, otpEmailLimitPerHour: 5);
        using var client = strictFactory.CreateClient();

        for (var i = 1; i <= 5; i++)
        {
            var res = await client.PostAsJsonAsync(
                "/api/v1/auth/register/request-otp",
                new RequestRegisterOtpRequest($"rl_user_{i}", $"rl_user_{i}@dpv.vn", "StrongPass1"));
            Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        }

        var blocked = await client.PostAsJsonAsync(
            "/api/v1/auth/register/request-otp",
            new RequestRegisterOtpRequest("rl_user_6", "rl_user_6@dpv.vn", "StrongPass1"));

        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
        Assert.True(blocked.Headers.Contains("Retry-After"));
        var err = await blocked.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(err);
        Assert.Equal("OTP_RATE_LIMIT_EXCEEDED", err.Code);
    }

    [Fact]
    public async Task OpenApiAndScalar_ExposeOtpAndWorkspaceEndpointsWithBearerSecurityScheme()
    {
        using var client = _factory.CreateClient();

        var openApiRes = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, openApiRes.StatusCode);

        var json = await openApiRes.Content.ReadAsStringAsync();
        Assert.Contains("/api/v1/auth/register/request-otp", json, StringComparison.Ordinal);
        Assert.Contains("/api/v1/auth/register/verify-otp", json, StringComparison.Ordinal);
        Assert.Contains("/api/v1/auth/register/resend-otp", json, StringComparison.Ordinal);
        Assert.Contains("/api/v1/auth/login", json, StringComparison.Ordinal);
        Assert.Contains("/api/v1/auth/me", json, StringComparison.Ordinal);
        Assert.Contains("/api/v1/workspaces/admin", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"/api/v1/auth/register\"", json, StringComparison.Ordinal);
        Assert.Contains("Bearer", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AllFiveDemoRoles_SeededViaHandler_LoginAndAccessOnlyTheirOwnWorkspace()
    {
        using var client = _factory.CreateClient();

        var roleMatrix = new (string Username, string Email, string RoleCode, string AllowedPath)[]
        {
            ("seed_admin", "seed.admin@dpv-tour.local", Role.AdminRoleCode, "/api/v1/workspaces/admin"),
            ("seed_quanly", "seed.quanly@dpv-tour.local", Role.ManagerRoleCode, "/api/v1/workspaces/quan-ly-tong"),
            ("seed_truongban", "seed.truongban@dpv-tour.local", Role.DepartmentHeadRoleCode, "/api/v1/workspaces/truong-ban"),
            ("seed_hdv", "seed.hdv@dpv-tour.local", Role.GuideRoleCode, "/api/v1/workspaces/hdv"),
            ("seed_khachhang", "seed.khachhang@dpv-tour.local", Role.CustomerRoleCode, "/api/v1/workspaces/khach-hang")
        };

        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DPV.Application.Features.Identity.Commands.SeedAccountCommandHandler>();
            foreach (var (username, email, roleCode, _) in roleMatrix)
            {
                var seeded = await seeder.HandleAsync(new DPV.Application.Features.Identity.Commands.SeedAccountCommand(
                    username, email, "DemoRolePass1", [roleCode], "Integration test role seed"));
                Assert.True(seeded.Created);
            }
        }

        foreach (var (username, _, roleCode, allowedPath) in roleMatrix)
        {
            var loginRes = await client.PostAsJsonAsync(
                "/api/v1/auth/login",
                new LoginRequest(username, "DemoRolePass1"));
            Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
            var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
            Assert.NotNull(login);

            foreach (var (_, _, _, targetPath) in roleMatrix)
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, targetPath);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
                var wsRes = await client.SendAsync(req);

                if (targetPath == allowedPath)
                {
                    Assert.Equal(HttpStatusCode.OK, wsRes.StatusCode);
                    var ws = await wsRes.Content.ReadFromJsonAsync<RoleWorkspaceAccessResponse>();
                    Assert.NotNull(ws);
                    Assert.Equal(roleCode, ws.RoleCode);
                    Assert.Equal(username, ws.Username);
                }
                else
                {
                    Assert.Equal(HttpStatusCode.Forbidden, wsRes.StatusCode);
                }
            }
        }
    }

    public sealed class AuthApiFactory : WebApplicationFactory<Program>
    {
        private readonly int _otpIpLimitPerHour;
        private readonly int _otpEmailLimitPerHour;
        private readonly InMemoryPersistence _store = new();
        public CapturingEmailService EmailCapture { get; } = new();

        public AuthApiFactory() : this(100, 100)
        {
        }

        internal AuthApiFactory(int otpIpLimitPerHour, int otpEmailLimitPerHour)
        {
            _otpIpLimitPerHour = otpIpLimitPerHour;
            _otpEmailLimitPerHour = otpEmailLimitPerHour;
        }

        public void SeedInternalAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var accountId = _store.GenerateId();
            var account = Account.CreateVerifiedCustomerRegistration(
                accountId,
                username,
                email.Trim().ToLowerInvariant(),
                hasher.Hash(plainPassword),
                utcNow);
            _store.SeedAccountWithRoles(account, roleCodes, utcNow);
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
            builder.UseSetting("RateLimiting:OtpIpPermitLimitPerHour", _otpIpLimitPerHour.ToString());
            builder.UseSetting("RateLimiting:OtpEmailPermitLimitPerHour", _otpEmailLimitPerHour.ToString());

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<IPendingRegistrationRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();
                services.RemoveAll<IEmailService>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<IPendingRegistrationRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
                services.AddSingleton<IEmailService>(EmailCapture);
            });
        }
    }

    public sealed class CapturingEmailService : IEmailService
    {
        private readonly ConcurrentDictionary<string, string> _latestOtps = new(StringComparer.OrdinalIgnoreCase);

        public Task SendRegistrationOtpEmailAsync(
            string recipientEmail,
            string username,
            string otpCode,
            int otpExpiryMinutes,
            CancellationToken cancellationToken = default)
        {
            _latestOtps[recipientEmail] = otpCode;
            return Task.CompletedTask;
        }

        public bool TryGetLatestOtp(string email, out string otpCode) =>
            _latestOtps.TryGetValue(email, out otpCode!);
    }

    private sealed class InMemoryPersistence :
        IAccountRepository,
        IRoleRepository,
        IPendingRegistrationRepository,
        ITransactionUnitOfWork
    {
        private int _seq = 1;
        private readonly Dictionary<string, Role> _rolesByCode = new(StringComparer.Ordinal)
        {
            [Role.AdminRoleCode] = new("676000000000000000000001", Role.AdminRoleCode, "Quản trị viên"),
            [Role.ManagerRoleCode] = new("676000000000000000000002", Role.ManagerRoleCode, "Quản lý tổng"),
            [Role.DepartmentHeadRoleCode] = new("676000000000000000000003", Role.DepartmentHeadRoleCode, "Trưởng ban"),
            [Role.GuideRoleCode] = new("676000000000000000000004", Role.GuideRoleCode, "Hướng dẫn viên"),
            [Role.CustomerRoleCode] = new("676000000000000000000005", Role.CustomerRoleCode, "Khách hàng")
        };

        private readonly List<Account> _accounts = [];
        private readonly List<AccountRoleAssignment> _assignments = [];
        private readonly List<PendingRegistration> _pending = [];
        private readonly object _lock = new();

        public string GenerateId() => $"67600000000000000001{Interlocked.Increment(ref _seq):D4}";
        public string GenerateAssignmentId() => $"67600000000000000002{Interlocked.Increment(ref _seq):D4}";
        string IPendingRegistrationRepository.GenerateId() => $"67600000000000000003{Interlocked.Increment(ref _seq):D4}";

        public void SeedAccountWithRoles(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            lock (_lock)
            {
                _accounts.Add(account);
                foreach (var code in roleCodes)
                {
                    var role = _rolesByCode[code];
                    _assignments.Add(new AccountRoleAssignment(
                        GenerateAssignmentId(), account.Id, role.Id, utcNow));
                }
            }
        }

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.FirstOrDefault(a => a.Id == accountId));
        }

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.FirstOrDefault(a => a.Email == normalizedEmail));
        }

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.FirstOrDefault(a => a.Username == username));
        }

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Any(a => a.Email == normalizedEmail));
        }

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        {
            lock (_lock) return Task.FromResult(_accounts.Any(a => a.Username == username));
        }

        public Task CreateAsync(Account account, CancellationToken ct = default)
        {
            lock (_lock) _accounts.Add(account);
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) =>
            Task.FromResult(_rolesByCode.TryGetValue(roleCode, out var role) ? role : null);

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
                var roleIds = _assignments
                    .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                    .Select(a => a.RoleId)
                    .ToHashSet(StringComparer.Ordinal);

                IReadOnlyList<string> roles = _rolesByCode.Values
                    .Where(r => roleIds.Contains(r.Id))
                    .Select(r => r.Code)
                    .OrderBy(c => c, StringComparer.Ordinal)
                    .ToList();

                return Task.FromResult(roles);
            }
        }

        Task<PendingRegistration?> IPendingRegistrationRepository.GetByEmailAsync(string normalizedEmail, CancellationToken ct)
        {
            lock (_lock) return Task.FromResult(_pending.FirstOrDefault(p => p.Email == normalizedEmail));
        }

        public Task<bool> TryCreateAsync(PendingRegistration pendingRegistration, CancellationToken ct = default)
        {
            lock (_lock)
            {
                if (_pending.Any(p => p.Email == pendingRegistration.Email))
                {
                    return Task.FromResult(false);
                }

                _pending.Add(pendingRegistration);
                return Task.FromResult(true);
            }
        }

        public Task MarkInitialSendSucceededAsync(
            string pendingId,
            DateTime resendAvailableAtUtc,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p => p.Id == pendingId && p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);
                if (idx >= 0)
                {
                    var p = _pending[idx];
                    _pending[idx] = new PendingRegistration(
                        p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                        p.FailedAttempts, 1, resendAvailableAtUtc, PendingRegistration.DeliveryStatusSent,
                        null, null, null, p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
                }
            }

            return Task.CompletedTask;
        }

        public Task DeleteByIdAsync(string pendingId, CancellationToken ct = default)
        {
            lock (_lock) _pending.RemoveAll(p => p.Id == pendingId);
            return Task.CompletedTask;
        }

        public Task<bool> DeleteIfExpiredByEmailAsync(string normalizedEmail, DateTime utcNow, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var removed = _pending.RemoveAll(p => p.Email == normalizedEmail && p.ExpiresAtUtc <= utcNow);
                return Task.FromResult(removed > 0);
            }
        }

        public Task<PendingRegistration?> TryBeginResendAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime expectedUpdatedAtUtc,
            string newOtpHash,
            DateTime newOtpExpiresAtUtc,
            string? backupOtpHash,
            DateTime? backupOtpExpiresAtUtc,
            int? backupFailedAttempts,
            int maxSendsPerHour,
            DateTime utcNow,
            DateTime staleLockCutoffUtc,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p =>
                    p.Id == pendingId &&
                    p.OtpHash == expectedOtpHash &&
                    p.ExpiresAtUtc > utcNow &&
                    p.ResendAvailableAtUtc <= utcNow &&
                    p.SendCount < maxSendsPerHour &&
                    (p.DeliveryStatus != PendingRegistration.DeliveryStatusSending || p.UpdatedAtUtc <= staleLockCutoffUtc));

                if (idx < 0) return Task.FromResult<PendingRegistration?>(null);

                var p = _pending[idx];
                var updated = new PendingRegistration(
                    p.Id, p.Username, p.Email, p.PasswordHash, newOtpHash, newOtpExpiresAtUtc,
                    0, p.SendCount, p.ResendAvailableAtUtc, PendingRegistration.DeliveryStatusSending,
                    backupOtpHash, backupOtpExpiresAtUtc, backupFailedAttempts,
                    p.CreatedAtUtc, utcNow, p.ExpiresAtUtc);
                _pending[idx] = updated;
                return Task.FromResult<PendingRegistration?>(updated);
            }
        }

        public Task CompleteResendSuccessAsync(
            string pendingId,
            string expectedNewOtpHash,
            DateTime resendAvailableAtUtc,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p =>
                    p.Id == pendingId &&
                    p.OtpHash == expectedNewOtpHash &&
                    p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);

                if (idx >= 0)
                {
                    var p = _pending[idx];
                    _pending[idx] = new PendingRegistration(
                        p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                        p.FailedAttempts, p.SendCount + 1, resendAvailableAtUtc, PendingRegistration.DeliveryStatusSent,
                        null, null, null, p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
                }
            }

            return Task.CompletedTask;
        }

        public Task RollbackResendFailureAsync(
            string pendingId,
            string expectedNewOtpHash,
            string? restoredOtpHash,
            DateTime? restoredOtpExpiresAtUtc,
            int? restoredFailedAttempts,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p =>
                    p.Id == pendingId &&
                    p.OtpHash == expectedNewOtpHash &&
                    p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);

                if (idx >= 0)
                {
                    var p = _pending[idx];
                    var hasRestore = !string.IsNullOrWhiteSpace(restoredOtpHash) && restoredOtpExpiresAtUtc.HasValue;
                    _pending[idx] = new PendingRegistration(
                        p.Id, p.Username, p.Email, p.PasswordHash,
                        hasRestore ? restoredOtpHash! : p.OtpHash,
                        hasRestore ? restoredOtpExpiresAtUtc!.Value : updatedAtUtc.AddSeconds(-1),
                        hasRestore ? (restoredFailedAttempts ?? 0) : p.FailedAttempts,
                        p.SendCount, p.ResendAvailableAtUtc, PendingRegistration.DeliveryStatusFailed,
                        null, null, null, p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
                }
            }

            return Task.CompletedTask;
        }

        public Task<int> IncrementFailedAttemptsAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p => p.Id == pendingId && p.OtpHash == expectedOtpHash);
                if (idx < 0) return Task.FromResult(0);

                var p = _pending[idx];
                var next = p.FailedAttempts + 1;
                _pending[idx] = new PendingRegistration(
                    p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                    next, p.SendCount, p.ResendAvailableAtUtc, p.DeliveryStatus,
                    p.PreviousOtpHash, p.PreviousOtpExpiresAtUtc, p.PreviousFailedAttempts,
                    p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
                return Task.FromResult(next);
            }
        }

        public Task<PendingRegistration?> FindOneAndDeleteForVerificationAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime utcNow,
            int maxFailedAttempts,
            CancellationToken ct = default)
        {
            lock (_lock)
            {
                var idx = _pending.FindIndex(p =>
                    p.Id == pendingId &&
                    p.OtpHash == expectedOtpHash &&
                    p.ExpiresAtUtc > utcNow &&
                    p.OtpExpiresAtUtc > utcNow &&
                    p.FailedAttempts < maxFailedAttempts);

                if (idx < 0) return Task.FromResult<PendingRegistration?>(null);

                var found = _pending[idx];
                _pending.RemoveAt(idx);
                return Task.FromResult<PendingRegistration?>(found);
            }
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default) => operation(ct);
    }
}

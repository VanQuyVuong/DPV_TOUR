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
using Microsoft.Extensions.Configuration;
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
    public async Task Register_Login_And_Me_EndToEnd_WorksWithRealJwtAndMicrosoftPasswordHasher()
    {
        using var client = _factory.CreateClient();

        // 1. Register
        var registerRes = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterRequest("demo_customer", "Demo.Customer@DPV.vn", "StrongPass1"));

        Assert.Equal(HttpStatusCode.Created, registerRes.StatusCode);
        var registerBody = await registerRes.Content.ReadAsStringAsync();
        Assert.DoesNotContain("passwordHash", registerBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("StrongPass1", registerBody, StringComparison.Ordinal);

        var registered = await registerRes.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(registered);
        Assert.Equal("demo.customer@dpv.vn", registered.Email);
        Assert.Equal([Role.CustomerRoleCode], registered.Roles);
        Assert.False(registered.EmailVerified);

        // 2. Duplicate email rejected with 409
        var dupRes = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterRequest("another_user", "demo.customer@dpv.vn", "StrongPass1"));
        Assert.Equal(HttpStatusCode.Conflict, dupRes.StatusCode);

        // 3. Login with username (ten_dang_nhap) + password via real MicrosoftPasswordHasher & JwtTokenService
        var loginRes = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("demo_customer", "StrongPass1"));
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        Assert.Equal("Bearer", login.TokenType);
        Assert.Equal(900, login.ExpiresInSeconds);
        Assert.False(string.IsNullOrWhiteSpace(login.AccessToken));

        // 4. Anonymous /me returns 401
        var anonRes = await client.GetAsync("/api/v1/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, anonRes.StatusCode);

        // 5. Authenticated /me returns current user
        using var authedReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        authedReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        var meRes = await client.SendAsync(authedReq);
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

        var me = await meRes.Content.ReadFromJsonAsync<CurrentUserResponse>();
        Assert.NotNull(me);
        Assert.Equal(registered.AccountId, me.AccountId);
        Assert.Equal("demo_customer", me.Username);
        Assert.Equal([Role.CustomerRoleCode], me.Roles);
        Assert.NotNull(me.LastLoginAtUtc);
    }

    [Fact]
    public async Task Login_InvalidPassword_Returns401_AndGlobalExceptionMiddlewareFormatsProblemJson()
    {
        using var client = _factory.CreateClient();

        await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterRequest("wrongpwd_user", "wrongpwd@dpv.vn", "StrongPass1"));

        var res = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("wrongpwd_user", "WrongPass9"));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        var error = await res.Content.ReadFromJsonAsync<ApiError>();
        Assert.NotNull(error);
        Assert.Equal("INVALID_CREDENTIALS", error.Code);
        Assert.False(string.IsNullOrWhiteSpace(error.TraceId));
    }

    public sealed class AuthApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryPersistence _store = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("MongoDb:ConnectionString", "mongodb://127.0.0.1:27017/?replicaSet=rs0");
            builder.UseSetting("MongoDb:DatabaseName", "dpv_tour_dulich");
            builder.UseSetting("Jwt:SecretKey", "integration-test-only-signing-key-32-bytes-min!");
            builder.UseSetting("Jwt:Issuer", "dpv-tour-backend-test");
            builder.UseSetting("Jwt:Audience", "dpv-tour-clients-test");
            builder.UseSetting("Jwt:AccessTokenMinutes", "15");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryPersistence : IAccountRepository, IRoleRepository, ITransactionUnitOfWork
    {
        private int _seq = 1;
        private readonly Role _customerRole = new("676000000000000000000001", Role.CustomerRoleCode, "Khách hàng");
        private readonly List<Account> _accounts = [];
        private readonly List<AccountRoleAssignment> _assignments = [];

        public string GenerateId() => $"67600000000000000001{_seq++:D4}";
        public string GenerateAssignmentId() => $"67600000000000000002{_seq++:D4}";

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(_accounts.FirstOrDefault(a => a.Id == accountId));

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(_accounts.FirstOrDefault(a => a.Email == normalizedEmail));

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(_accounts.FirstOrDefault(a => a.Username == username));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(_accounts.Any(a => a.Email == normalizedEmail));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(_accounts.Any(a => a.Username == username));

        public Task CreateAsync(Account account, CancellationToken ct = default)
        {
            _accounts.Add(account);
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) =>
            Task.FromResult<Role?>(roleCode == _customerRole.Code ? _customerRole : null);

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            _assignments.Add(assignment);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            IReadOnlyList<string> roles = _assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a => a.RoleId == _customerRole.Id ? _customerRole.Code : string.Empty)
                .Where(c => !string.IsNullOrEmpty(c))
                .ToList();
            return Task.FromResult(roles);
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default) => operation(ct);
    }
}

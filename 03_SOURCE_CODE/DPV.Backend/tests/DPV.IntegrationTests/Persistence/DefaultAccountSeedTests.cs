using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using DPV.Infrastructure.Security;
using DPV_BACKEND;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Validates 04_DATABASE/seed/02_seed_default_accounts.js:
/// 1. Always runs offline structural verification: checks exactly 4 internal default accounts
///    (demo_admin, demo_quanly, demo_truongban, demo_hdv), verifies demo_khachhang is NOT seeded,
///    and checks all 4 password_hash values are uniquely salted ASP.NET Core Identity V3 hashes.
/// 2. When DPV_VERIFY_SEED_DB_URI, DPV_VERIFY_SEED_DB_NAME (isolated test DB, never dpv_tour_dulich),
///    and DPV_VERIFY_SEED_PASSWORD are set in env, runs full real end-to-end verification against live MongoDB:
///    - Exact counts (4 TAI_KHOAN, 4 TAI_KHOAN_VAI_TRO) and demo_khachhang absence
///    - MicrosoftPasswordHasher.Verify for all 4 hashes
///    - Real HTTP /api/v1/auth/login + /api/v1/auth/me + 4x5 /api/v1/workspaces/* authorization matrix
///    - Repeat seed execution idempotency (no duplicate accounts or role assignments)
///    - Changed password preservation across subsequent seed re-runs (verified via HTTP login)
/// </summary>
public sealed partial class DefaultAccountSeedTests
{
    private static readonly (string Username, string Email, string RoleCode, string WorkspacePath)[] ExpectedInternalDefaults =
    [
        ("demo_admin", "demo.admin@dpv-tour.local", Role.AdminRoleCode, "/api/v1/workspaces/admin"),
        ("demo_quanly", "demo.quanly@dpv-tour.local", Role.ManagerRoleCode, "/api/v1/workspaces/quan-ly-tong"),
        ("demo_truongban", "demo.truongban@dpv-tour.local", Role.DepartmentHeadRoleCode, "/api/v1/workspaces/truong-ban"),
        ("demo_hdv", "demo.hdv@dpv-tour.local", Role.GuideRoleCode, "/api/v1/workspaces/hdv")
    ];

    private static readonly string[] AllFiveWorkspacePaths =
    [
        "/api/v1/workspaces/admin",
        "/api/v1/workspaces/quan-ly-tong",
        "/api/v1/workspaces/truong-ban",
        "/api/v1/workspaces/hdv",
        "/api/v1/workspaces/khach-hang"
    ];

    [Fact]
    public void SeedFile_ContainsExactlyFourInternalAccountsWithUniqueAspNetIdentityV3Hashes()
    {
        var repoRoot = FindRepoRoot();
        var seedPath = Path.Combine(repoRoot, "04_DATABASE", "seed", "02_seed_default_accounts.js");
        Assert.True(File.Exists(seedPath), $"Seed file not found at {seedPath}");

        var content = File.ReadAllText(seedPath);
        var hashes = new HashSet<string>(StringComparer.Ordinal);

        foreach (var (username, email, roleCode, _) in ExpectedInternalDefaults)
        {
            Assert.Contains($"ten_dang_nhap: '{username}'", content, StringComparison.Ordinal);
            Assert.Contains($"email: '{email}'", content, StringComparison.Ordinal);
            Assert.Contains($"role_code: '{roleCode}'", content, StringComparison.Ordinal);
        }

        // Customers must self-register via Email OTP; demo_khachhang must NOT be seeded.
        Assert.DoesNotContain("demo_khachhang", content, StringComparison.Ordinal);

        var matches = PasswordHashRegex().Matches(content);
        Assert.Equal(4, matches.Count);

        foreach (Match match in matches)
        {
            var hash = match.Groups[1].Value;
            Assert.True(hashes.Add(hash), "Each default account must have a uniquely salted password hash.");

            var decoded = Convert.FromBase64String(hash);
            // ASP.NET Core Identity PasswordHasher V3 format marker = 0x01, length >= 61 bytes.
            Assert.True(decoded.Length >= 61, "Unexpected PBKDF2-HMAC-SHA512 hash byte length.");
            Assert.Equal(0x01, decoded[0]);
        }
    }

    [Fact]
    public async Task LiveMongoDb_FourInternalDefaultAccounts_VerifyHashLoginMeAndRoleWorkspaceMatrix()
    {
        var mongoUri = Environment.GetEnvironmentVariable("DPV_VERIFY_SEED_DB_URI");
        var dbName = Environment.GetEnvironmentVariable("DPV_VERIFY_SEED_DB_NAME");
        var devPassword = Environment.GetEnvironmentVariable("DPV_VERIFY_SEED_PASSWORD");

        if (string.IsNullOrWhiteSpace(mongoUri) ||
            string.IsNullOrWhiteSpace(dbName) ||
            string.IsNullOrWhiteSpace(devPassword))
        {
            return;
        }

        // 1. Direct MongoDB + MicrosoftPasswordHasher verification
        var mongoClient = new MongoClient(mongoUri);
        var context = new MongoDbContext(mongoClient, new MongoDbOptions
        {
            ConnectionString = mongoUri,
            DatabaseName = dbName
        });

        var accountRepo = new AccountRepository(context);
        var roleRepo = new RoleRepository(context);
        var hasher = new MicrosoftPasswordHasher();

        // Safety guard: live seed tests (incl. password mutation) must ONLY target an isolated test DB.
        Assert.False(
            string.Equals(dbName, "dpv_tour_dulich", StringComparison.OrdinalIgnoreCase),
            "Live seed verification must run on an isolated test database, never on main 'dpv_tour_dulich'.");

        // Confirm exact document counts and that demo_khachhang was NOT created by the default seed.
        Assert.Equal(4, await context.TaiKhoan.CountDocumentsAsync(FilterDefinition<TaiKhoanDocument>.Empty));
        Assert.Equal(4, await context.TaiKhoanVaiTro.CountDocumentsAsync(FilterDefinition<TaiKhoanVaiTroDocument>.Empty));
        Assert.Null(await accountRepo.GetByUsernameAsync("demo_khachhang"));

        foreach (var (username, email, roleCode, _) in ExpectedInternalDefaults)
        {
            var account = await accountRepo.GetByUsernameAsync(username);
            Assert.NotNull(account);
            Assert.Equal(email, account.Email);
            Assert.Equal(Account.ActiveStatus, account.Status);
            Assert.True(account.IsEmailVerified);
            Assert.True(hasher.Verify(devPassword, account.PasswordHash), $"Hash verification failed for {username}");

            var activeRoles = await roleRepo.GetActiveRoleCodesByAccountIdAsync(account.Id, DateTime.UtcNow);
            Assert.Equal([roleCode], activeRoles);
        }

        // 2. Real HTTP API verification against live MongoDB (NO mocked repositories)
        await using var factory = new LiveMongoAuthApiFactory(mongoUri, dbName);
        using var client = factory.CreateClient();

        foreach (var (username, _, roleCode, allowedWorkspacePath) in ExpectedInternalDefaults)
        {
            var loginRes = await client.PostAsJsonAsync(
                "/api/v1/auth/login",
                new LoginRequest(username, devPassword));
            Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);

            var login = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();
            Assert.NotNull(login);
            Assert.False(string.IsNullOrWhiteSpace(login.AccessToken));
            Assert.Equal([roleCode], login.User.Roles);

            using (var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me"))
            {
                meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
                var meRes = await client.SendAsync(meReq);
                Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

                var me = await meRes.Content.ReadFromJsonAsync<CurrentUserResponse>();
                Assert.NotNull(me);
                Assert.Equal(username, me.Username);
                Assert.Equal([roleCode], me.Roles);
            }

            foreach (var targetPath in AllFiveWorkspacePaths)
            {
                using var wsReq = new HttpRequestMessage(HttpMethod.Get, targetPath);
                wsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
                var wsRes = await client.SendAsync(wsReq);

                if (targetPath == allowedWorkspacePath)
                {
                    Assert.Equal(HttpStatusCode.OK, wsRes.StatusCode);
                }
                else
                {
                    Assert.Equal(HttpStatusCode.Forbidden, wsRes.StatusCode);
                }
            }
        }

        // 3. Re-run 02_seed_default_accounts.js to verify idempotency (no duplicates, still no demo_khachhang)
        await RunDefaultAccountSeedScriptAsync(mongoUri, dbName);
        Assert.Equal(4, await context.TaiKhoan.CountDocumentsAsync(FilterDefinition<TaiKhoanDocument>.Empty));
        Assert.Equal(4, await context.TaiKhoanVaiTro.CountDocumentsAsync(FilterDefinition<TaiKhoanVaiTroDocument>.Empty));
        Assert.Null(await accountRepo.GetByUsernameAsync("demo_khachhang"));

        // 4. Mutate one account's password, re-run seed, and confirm the changed password is preserved
        var hdvBeforeMutation = await accountRepo.GetByUsernameAsync("demo_hdv");
        Assert.NotNull(hdvBeforeMutation);
        var originalHdvHash = hdvBeforeMutation.PasswordHash;

        const string rotatedPassword = "RotatedHdvPassword#2026!";
        var rotatedHash = hasher.Hash(rotatedPassword);
        try
        {
            var updateResult = await context.TaiKhoan.UpdateOneAsync(
                Builders<TaiKhoanDocument>.Filter.Eq(x => x.TenDangNhap, "demo_hdv"),
                Builders<TaiKhoanDocument>.Update.Set(x => x.PasswordHash, rotatedHash));
            Assert.Equal(1, updateResult.ModifiedCount);

            await RunDefaultAccountSeedScriptAsync(mongoUri, dbName);

            var hdvAfterReseed = await accountRepo.GetByUsernameAsync("demo_hdv");
            Assert.NotNull(hdvAfterReseed);
            Assert.Equal(rotatedHash, hdvAfterReseed.PasswordHash);
            Assert.Equal(4, await context.TaiKhoan.CountDocumentsAsync(FilterDefinition<TaiKhoanDocument>.Empty));
            Assert.Equal(4, await context.TaiKhoanVaiTro.CountDocumentsAsync(FilterDefinition<TaiKhoanVaiTroDocument>.Empty));

            var oldPassRes = await client.PostAsJsonAsync(
                "/api/v1/auth/login",
                new LoginRequest("demo_hdv", devPassword));
            Assert.Equal(HttpStatusCode.Unauthorized, oldPassRes.StatusCode);

            var newPassRes = await client.PostAsJsonAsync(
                "/api/v1/auth/login",
                new LoginRequest("demo_hdv", rotatedPassword));
            Assert.Equal(HttpStatusCode.OK, newPassRes.StatusCode);
        }
        finally
        {
            // Restore demo_hdv's original hash & failed-login counter so this test can be re-run cleanly.
            await context.TaiKhoan.UpdateOneAsync(
                Builders<TaiKhoanDocument>.Filter.Eq(x => x.TenDangNhap, "demo_hdv"),
                Builders<TaiKhoanDocument>.Update
                    .Set(x => x.PasswordHash, originalHdvHash)
                    .Set(x => x.SoLanDangNhapThatBai, 0)
                    .Set(x => x.KhoaDen, null));
        }
    }

    private static async Task RunDefaultAccountSeedScriptAsync(string mongoUri, string dbName)
    {
        var repoRoot = FindRepoRoot();
        var seedPath = Path.Combine(repoRoot, "04_DATABASE", "seed", "02_seed_default_accounts.js");

        var startInfo = new ProcessStartInfo
        {
            FileName = "mongosh",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("--quiet");
        startInfo.ArgumentList.Add(mongoUri);
        startInfo.ArgumentList.Add("--file");
        startInfo.ArgumentList.Add(seedPath);
        startInfo.Environment["DPV_MONGODB_DATABASE"] = dbName;

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start mongosh for seed idempotency test.");
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        var stdout = await stdoutTask;
        var stderr = await stderrTask;
        Assert.True(
            process.ExitCode == 0,
            $"mongosh exited with {process.ExitCode}.\nSTDOUT:\n{stdout}\nSTDERR:\n{stderr}");
    }

    private sealed class LiveMongoAuthApiFactory(string mongoUri, string dbName) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("MongoDb:ConnectionString", mongoUri);
            builder.UseSetting("MongoDb:DatabaseName", dbName);
            builder.UseSetting("Jwt:SecretKey", "live-mongo-seed-verification-jwt-key-32-bytes!");
            builder.UseSetting("Jwt:Issuer", "dpv-tour-backend-verify");
            builder.UseSetting("Jwt:Audience", "dpv-tour-clients-verify");
            builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            builder.UseSetting("Otp:SecretKey", "live-mongo-seed-verification-otp-key-32-bytes!");
            builder.UseSetting("Smtp:Host", "127.0.0.1");
            builder.UseSetting("Smtp:Port", "1025");
        }
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "04_DATABASE")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate repository root containing 04_DATABASE.");
    }

    [GeneratedRegex(@"password_hash:\s*'([A-Za-z0-9+/=]+)'", RegexOptions.CultureInvariant)]
    private static partial Regex PasswordHashRegex();
}

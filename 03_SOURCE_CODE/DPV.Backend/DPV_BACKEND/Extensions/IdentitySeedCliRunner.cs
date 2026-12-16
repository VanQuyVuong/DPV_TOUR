using DPV.Application.Features.Identity.Commands;
using DPV.Domain.Entities;

namespace DPV_BACKEND.Extensions;

/// <summary>
/// Executes opt-in Backend CLI seed commands (--seed-admin, --seed-demo-users) using
/// MicrosoftPasswordHasher and MongoDB Replica Set transactions.
/// Reads all credentials strictly from dotnet user-secrets / environment variables (never hardcoded in Git).
/// </summary>
public static class IdentitySeedCliRunner
{
    public const string SeedAdminArg = "--seed-admin";
    public const string SeedDemoUsersArg = "--seed-demo-users";

    public static bool HasSeedCommand(string[] args) =>
        args.Any(a =>
            string.Equals(a, SeedAdminArg, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(a, SeedDemoUsersArg, StringComparison.OrdinalIgnoreCase));

    public static async Task<int> RunAsync(
        WebApplication app,
        string[] args,
        CancellationToken cancellationToken = default)
    {
        var runAdmin = args.Any(a => string.Equals(a, SeedAdminArg, StringComparison.OrdinalIgnoreCase));
        var runDemoUsers = args.Any(a => string.Equals(a, SeedDemoUsersArg, StringComparison.OrdinalIgnoreCase));

        using var scope = app.Services.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<SeedAccountCommandHandler>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeedCli");

        try
        {
            if (runAdmin)
            {
                await RunSeedAdminAsync(handler, configuration, logger, cancellationToken);
            }

            if (runDemoUsers)
            {
                if (app.Environment.IsProduction())
                {
                    logger.LogError(
                        "Từ chối chạy --seed-demo-users trong môi trường Production để bảo vệ dữ liệu thật.");
                    return 1;
                }

                await RunSeedDemoUsersAsync(handler, configuration, logger, cancellationToken);
            }

            return 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thực thi Backend CLI seed thất bại: {Message}", ex.Message);
            return 1;
        }
    }

    private static async Task RunSeedAdminAsync(
        SeedAccountCommandHandler handler,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var username = configuration["Seed:Admin:Username"]?.Trim();
        var email = configuration["Seed:Admin:Email"]?.Trim();
        var password = configuration["Seed:Admin:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Thiếu cấu hình Seed ADMIN. Hãy thiết lập qua dotnet user-secrets hoặc biến môi trường: " +
                "'Seed:Admin:Username', 'Seed:Admin:Email', 'Seed:Admin:Password' (tối thiểu 8 ký tự gồm hoa/thường/số).");
        }

        var result = await handler.HandleAsync(
            new SeedAccountCommand(
                Username: username,
                Email: email,
                PlainPassword: password,
                RoleCodes: [Role.AdminRoleCode],
                Reason: "Bootstrap tài khoản ADMIN đầu tiên qua CLI --seed-admin"),
            cancellationToken);

        logger.LogInformation(
            "[--seed-admin] Created={Created} | AccountId={AccountId} | Username={Username} | Email={Email} | Roles={Roles} | {Message}",
            result.Created,
            result.AccountId,
            result.Username,
            result.Email,
            string.Join(",", result.Roles),
            result.Message);
    }

    private static async Task RunSeedDemoUsersAsync(
        SeedAccountCommandHandler handler,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var defaultPassword = configuration["Seed:DemoUsers:DefaultPassword"];
        var configuredAccounts = configuration.GetSection("Seed:DemoUsers:Accounts").Get<List<DemoUserSeedConfig>>();

        var accountsToSeed = configuredAccounts is { Count: > 0 }
            ? configuredAccounts
            : GetDefaultDemoAccounts();

        foreach (var item in accountsToSeed)
        {
            var effectivePassword = !string.IsNullOrWhiteSpace(item.Password)
                ? item.Password
                : defaultPassword;

            if (string.IsNullOrWhiteSpace(effectivePassword))
            {
                throw new InvalidOperationException(
                    "Thiếu mật khẩu cho tài khoản demo. Hãy thiết lập 'Seed:DemoUsers:DefaultPassword' " +
                    "(hoặc 'Seed:DemoUsers:Accounts:<i>:Password') qua dotnet user-secrets / biến môi trường.");
            }

            var roles = item.Roles is { Count: > 0 }
                ? item.Roles
                : throw new InvalidOperationException($"Tài khoản demo '{item.Username}' thiếu danh sách Roles.");

            var result = await handler.HandleAsync(
                new SeedAccountCommand(
                    Username: item.Username,
                    Email: item.Email,
                    PlainPassword: effectivePassword,
                    RoleCodes: roles,
                    Reason: "Optional demo role account seeded via CLI --seed-demo-users"),
                cancellationToken);

            logger.LogInformation(
                "[--seed-demo-users] Created={Created} | AccountId={AccountId} | Username={Username} | Email={Email} | Roles={Roles} | {Message}",
                result.Created,
                result.AccountId,
                result.Username,
                result.Email,
                string.Join(",", result.Roles),
                result.Message);
        }
    }

    private static List<DemoUserSeedConfig> GetDefaultDemoAccounts() =>
    [
        new() { Username = "demo_admin", Email = "demo.admin@dpv-tour.local", Roles = [Role.AdminRoleCode] },
        new() { Username = "demo_quanly", Email = "demo.quanly@dpv-tour.local", Roles = [Role.ManagerRoleCode] },
        new() { Username = "demo_truongban", Email = "demo.truongban@dpv-tour.local", Roles = [Role.DepartmentHeadRoleCode] },
        new() { Username = "demo_hdv", Email = "demo.hdv@dpv-tour.local", Roles = [Role.GuideRoleCode] },
        new() { Username = "demo_khachhang", Email = "demo.khachhang@dpv-tour.local", Roles = [Role.CustomerRoleCode] }
    ];

    private sealed class DemoUserSeedConfig
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public List<string> Roles { get; set; } = [];
    }
}

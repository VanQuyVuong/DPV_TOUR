using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.Commands;
using DPV.Application.Features.Identity.Queries;
using DPV.Domain.Entities;
using DPV.Infrastructure.Security;
using DPV_BACKEND.Common;
using DPV_BACKEND.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace DPV_BACKEND.Extensions;

public static class AuthServiceCollectionExtensions
{
    public const string RequireAdminPolicy = "RequireAdmin";
    public const string RequireQuanLyTongPolicy = "RequireQuanLyTong";
    public const string RequireTruongBanPolicy = "RequireTruongBan";
    public const string RequireHdvPolicy = "RequireHdv";
    public const string RequireKhachHangPolicy = "RequireKhachHang";
    public const string RequireManagerOrAdminPolicy = "RequireManagerOrAdmin";
    public const string RequireCustomerPolicy = "RequireCustomer";

    public const string FrontendCorsPolicy = "FrontendCorsPolicy";

    private static readonly JsonSerializerOptions ProblemJsonOptions = new(JsonSerializerDefaults.Web);

    public static IServiceCollection AddAuthServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();
        services.AddScoped<IAuthorizationHandler, ActiveRoleAuthorizationHandler>();

        // Register Identity use-case handlers (DPV.Application stays free of DI package dependencies).
        services.AddScoped<RequestRegisterOtpCommandHandler>();
        services.AddScoped<VerifyRegisterOtpCommandHandler>();
        services.AddScoped<ResendRegisterOtpCommandHandler>();
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<GetCurrentUserQueryHandler>();
        services.AddScoped<SeedAccountCommandHandler>();

        var jwtOptions = new JwtOptions();
        configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);

        var signingKeyBytes = Encoding.UTF8.GetBytes(jwtOptions.SecretKey);
        if (signingKeyBytes.Length < 32)
        {
            throw new InvalidOperationException("Cấu hình 'Jwt:SecretKey' phải có tối thiểu 32 byte (256-bit).");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                    NameClaimType = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub
                };
            });

        services.AddAuthorization(options =>
        {
            AddStrictRolePolicy(options, RequireAdminPolicy, Role.AdminRoleCode);
            AddStrictRolePolicy(options, RequireQuanLyTongPolicy, Role.ManagerRoleCode);
            AddStrictRolePolicy(options, RequireTruongBanPolicy, Role.DepartmentHeadRoleCode);
            AddStrictRolePolicy(options, RequireHdvPolicy, Role.GuideRoleCode);
            AddStrictRolePolicy(options, RequireKhachHangPolicy, Role.CustomerRoleCode);

            options.AddPolicy(RequireManagerOrAdminPolicy, policy =>
                policy.RequireRole(Role.ManagerRoleCode, Role.AdminRoleCode));
            AddStrictRolePolicy(options, RequireCustomerPolicy, Role.CustomerRoleCode);
        });

        ConfigureRateLimiting(services, configuration);
        ConfigureCors(services, configuration);

        return services;
    }

    private static void AddStrictRolePolicy(AuthorizationOptions options, string policyName, string roleCode)
    {
        options.AddPolicy(policyName, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireRole(roleCode);
            policy.AddRequirements(new ActiveRoleRequirement(roleCode));
        });
    }

    private static void ConfigureRateLimiting(IServiceCollection services, IConfiguration configuration)
    {
        var ipLimit = Math.Max(1, configuration.GetValue<int?>("RateLimiting:OtpIpPermitLimitPerHour") ?? 5);
        var emailLimit = Math.Max(1, configuration.GetValue<int?>("RateLimiting:OtpEmailPermitLimitPerHour") ?? 5);
        var windowMinutes = Math.Max(1, configuration.GetValue<int?>("RateLimiting:OtpWindowMinutes") ?? 60);
        var window = TimeSpan.FromMinutes(windowMinutes);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                var retryAfterSeconds = 60;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    retryAfterSeconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
                }

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
                context.HttpContext.Response.ContentType = "application/problem+json; charset=utf-8";

                var error = new ApiError(
                    Type: "about:blank",
                    Title: "Bạn đã vượt quá giới hạn số lần yêu cầu gửi OTP trong 1 giờ. Vui lòng thử lại sau.",
                    Status: StatusCodes.Status429TooManyRequests,
                    Code: "OTP_RATE_LIMIT_EXCEEDED",
                    TraceId: context.HttpContext.TraceIdentifier,
                    RetryAfterSeconds: retryAfterSeconds);

                await context.HttpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(error, ProblemJsonOptions),
                    cancellationToken);
            };

            // Enforces BOTH per-IP and per-normalized-email limits on OTP send routes.
            // Note: in-memory limiter resets on restart and is per-instance; migrate to Redis for multi-instance production.
            var ipLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                if (!IsOtpSendRequest(httpContext))
                {
                    return RateLimitPartition.GetNoLimiter("non-otp-ip");
                }

                var ipKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown-ip";
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"otp-ip:{ipKey}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = ipLimit,
                        Window = window,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            var emailLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                if (!IsOtpSendRequest(httpContext) ||
                    !httpContext.Items.TryGetValue(OtpEmailPartitionMiddleware.NormalizedEmailItemKey, out var value) ||
                    value is not string normalizedEmail ||
                    string.IsNullOrWhiteSpace(normalizedEmail))
                {
                    return RateLimitPartition.GetNoLimiter("non-otp-email");
                }

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: $"otp-email:{normalizedEmail}",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = emailLimit,
                        Window = window,
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.GlobalLimiter = PartitionedRateLimiter.CreateChained(ipLimiter, emailLimiter);
        });
    }

    private static bool IsOtpSendRequest(HttpContext context) =>
        HttpMethods.IsPost(context.Request.Method) &&
        (context.Request.Path.Equals("/api/v1/auth/register/request-otp", StringComparison.OrdinalIgnoreCase) ||
         context.Request.Path.Equals("/api/v1/auth/register/resend-otp", StringComparison.OrdinalIgnoreCase));

    private static void ConfigureCors(IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(FrontendCorsPolicy, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy
                        .WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                }
            });
        });
    }
}

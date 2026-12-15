using System.Text;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.Commands;
using DPV.Application.Features.Identity.Queries;
using DPV.Domain.Entities;
using DPV.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace DPV_BACKEND.Extensions;

public static class AuthServiceCollectionExtensions
{
    public const string RequireAdminPolicy = "RequireAdmin";
    public const string RequireManagerOrAdminPolicy = "RequireManagerOrAdmin";
    public const string RequireCustomerPolicy = "RequireCustomer";

    public static IServiceCollection AddAuthServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, HttpContextCurrentUserService>();

        // Register Identity use-case handlers (DPV.Application stays free of DI package dependencies).
        services.AddScoped<RegisterCommandHandler>();
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<GetCurrentUserQueryHandler>();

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
            options.AddPolicy(RequireAdminPolicy, policy =>
                policy.RequireRole(Role.AdminRoleCode));
            options.AddPolicy(RequireManagerOrAdminPolicy, policy =>
                policy.RequireRole(Role.ManagerRoleCode, Role.AdminRoleCode));
            options.AddPolicy(RequireCustomerPolicy, policy =>
                policy.RequireRole(Role.CustomerRoleCode));
        });

        return services;
    }
}

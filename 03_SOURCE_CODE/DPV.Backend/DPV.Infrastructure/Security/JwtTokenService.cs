using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace DPV.Infrastructure.Security;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly SymmetricSecurityKey _signingKey;

    public JwtTokenService(JwtOptions options, IDateTimeProvider dateTimeProvider)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));

        var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("Cấu hình 'Jwt:SecretKey' phải có tối thiểu 32 byte (256-bit).");
        }

        _signingKey = new SymmetricSecurityKey(keyBytes);
    }

    public AccessTokenResult GenerateAccessToken(Account account, IReadOnlyList<string> roleCodes)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(roleCodes);

        var utcNow = _dateTimeProvider.UtcNow;
        var lifetimeMinutes = _options.AccessTokenMinutes > 0 ? _options.AccessTokenMinutes : 15;
        var expiresAtUtc = utcNow.AddMinutes(lifetimeMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.Id),
            new(JwtRegisteredClaimNames.UniqueName, account.Username),
            new(JwtRegisteredClaimNames.Email, account.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new("email_verified", account.IsEmailVerified ? "true" : "false")
        };

        foreach (var roleCode in roleCodes)
        {
            if (!string.IsNullOrWhiteSpace(roleCode))
            {
                claims.Add(new Claim(ClaimTypes.Role, roleCode));
            }
        }

        var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: utcNow,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var serialized = new JwtSecurityTokenHandler().WriteToken(token);
        return new AccessTokenResult(
            AccessToken: serialized,
            ExpiresInSeconds: (int)TimeSpan.FromMinutes(lifetimeMinutes).TotalSeconds,
            ExpiresAtUtc: expiresAtUtc);
    }
}

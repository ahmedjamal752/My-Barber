using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyBarber.Core.Auth;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Creates HMAC-SHA256 bearer access tokens for registered users.</summary>
public sealed class JwtTokenIssuer(IOptions<JwtOptions> options) : IAuthTokenIssuer
{
    private readonly JwtOptions _options =
        options?.Value ?? throw new ArgumentNullException(nameof(options));

    /// <inheritdoc />
    public IssuedAccessToken CreateAccessToken(
        Guid userId,
        string email,
        string fullName,
        IReadOnlyCollection<string> roles)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(fullName);
        ArgumentNullException.ThrowIfNull(roles);

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(_options.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Name, fullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expires,
            signingCredentials: credentials);
        var value = new JwtSecurityTokenHandler().WriteToken(token);

        return new IssuedAccessToken(value, checked((int)(expires - now).TotalSeconds));
    }
}

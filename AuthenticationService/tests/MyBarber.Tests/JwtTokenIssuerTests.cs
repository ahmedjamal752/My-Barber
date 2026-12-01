using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyBarber.Core.Auth;
using MyBarber.Infrastructure.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyBarber.Tests;

[TestClass]
public sealed class JwtTokenIssuerTests
{
    [TestMethod]
    public void CreateAccessToken_ProducesSignedTokenWithConfiguredIdentityAndRole()
    {
        const string issuer = "MyBarber.Tests";
        const string audience = "MyBarber.Mobile";
        var signingKey = "test-signing-key-with-at-least-32-bytes";
        var userId = Guid.NewGuid();
        var tokenIssuer = new JwtTokenIssuer(Options.Create(new JwtOptions
        {
            Issuer = issuer,
            Audience = audience,
            SigningKey = signingKey,
            AccessTokenMinutes = 15
        }));

        var issuedToken = tokenIssuer.CreateAccessToken(
            userId,
            "person@example.com",
            "Example Person",
            [UserRoleNames.Client]);
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = ClaimTypes.Role
        };

        var principal = new JwtSecurityTokenHandler()
            .ValidateToken(issuedToken.Value, validationParameters, out _);

        Assert.AreEqual(userId.ToString(), principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.IsTrue(principal.IsInRole(UserRoleNames.Client));
        Assert.IsGreaterThan(0, issuedToken.ExpiresIn);
    }
}

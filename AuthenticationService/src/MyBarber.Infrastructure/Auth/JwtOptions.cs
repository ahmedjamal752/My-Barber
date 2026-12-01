using System.ComponentModel.DataAnnotations;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Contains the signing and validation settings for access tokens.</summary>
public sealed class JwtOptions
{
    /// <summary>Gets the configuration section name.</summary>
    public const string SectionName = "Jwt";

    /// <summary>Gets or sets the token issuer.</summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Gets or sets the expected token audience.</summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Gets or sets the secret signing key, supplied through secret configuration.</summary>
    [Required]
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the access-token lifetime in minutes.</summary>
    [Range(1, 60)]
    public int AccessTokenMinutes { get; set; } = 15;

    /// <summary>Gets or sets the refresh-token lifetime in days.</summary>
    [Range(1, 90)]
    public int RefreshTokenDays { get; set; } = 30;
}

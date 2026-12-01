namespace MyBarber.Infrastructure.Auth;

/// <summary>Stores a hashed, single-use refresh token associated with an account.</summary>
public sealed class RefreshTokenEntity
{
    /// <summary>Gets or sets the refresh-token record identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the owner account identifier.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the SHA-256 hash of the opaque token.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the creation timestamp.</summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>Gets or sets the expiry timestamp.</summary>
    public DateTimeOffset ExpiresAtUtc { get; set; }

    /// <summary>Gets or sets the revocation timestamp, if revoked.</summary>
    public DateTimeOffset? RevokedAtUtc { get; set; }

    /// <summary>Gets or sets the account that owns this refresh token.</summary>
    public AppUser User { get; set; } = null!;
}

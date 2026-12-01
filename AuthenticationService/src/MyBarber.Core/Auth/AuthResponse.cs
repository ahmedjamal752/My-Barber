namespace MyBarber.Core.Auth;

/// <summary>Represents a successfully authenticated user and their token pair.</summary>
public sealed class AuthResponse
{
    /// <summary>Initializes an authenticated session response.</summary>
    /// <param name="user">The public profile of the authenticated account.</param>
    /// <param name="accessToken">The signed access token.</param>
    /// <param name="refreshToken">The opaque refresh token.</param>
    /// <param name="expiresIn">The access-token lifetime in seconds.</param>
    public AuthResponse(AuthUserResponse user, string accessToken, string refreshToken, int expiresIn)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
        AccessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
        RefreshToken = refreshToken ?? throw new ArgumentNullException(nameof(refreshToken));
        ExpiresIn = expiresIn;
    }

    /// <summary>Gets the public profile of the registered account.</summary>
    public AuthUserResponse User { get; }

    /// <summary>Gets the signed bearer access token.</summary>
    public string AccessToken { get; }

    /// <summary>Gets the opaque refresh token, returned only at issuance and rotation.</summary>
    public string RefreshToken { get; }

    /// <summary>Gets the token type expected by authorization headers.</summary>
    public string TokenType => "Bearer";

    /// <summary>Gets the access-token lifetime in seconds.</summary>
    public int ExpiresIn { get; }
}

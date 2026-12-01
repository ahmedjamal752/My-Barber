namespace MyBarber.Core.Auth;

/// <summary>Contains a signed access token and its lifetime.</summary>
public sealed class IssuedAccessToken
{
    /// <summary>Initializes an issued access token.</summary>
    /// <param name="value">The compact signed token value.</param>
    /// <param name="expiresIn">The token lifetime in seconds.</param>
    public IssuedAccessToken(string value, int expiresIn)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
        ExpiresIn = expiresIn;
    }

    /// <summary>Gets the compact signed token value.</summary>
    public string Value { get; }

    /// <summary>Gets the token lifetime in seconds.</summary>
    public int ExpiresIn { get; }
}

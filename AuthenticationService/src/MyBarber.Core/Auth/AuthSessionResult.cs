namespace MyBarber.Core.Auth;

/// <summary>Represents the outcome of an operation that authenticates a user session.</summary>
public sealed class AuthSessionResult
{
    private AuthSessionResult(
        AuthSessionStatus status,
        AuthResponse? response,
        IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        Status = status;
        Response = response;
        FieldErrors = fieldErrors;
    }

    /// <summary>Gets the session outcome status.</summary>
    public AuthSessionStatus Status { get; }

    /// <summary>Gets the token pair and user profile when authentication succeeds.</summary>
    public AuthResponse? Response { get; }

    /// <summary>Gets validation errors when request fields are invalid.</summary>
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    /// <summary>Creates a successful session result.</summary>
    /// <param name="response">The authenticated session.</param>
    /// <returns>A successful result.</returns>
    public static AuthSessionResult Succeeded(AuthResponse response) =>
        new(AuthSessionStatus.Succeeded, response ?? throw new ArgumentNullException(nameof(response)),
            new Dictionary<string, string[]>());

    /// <summary>Creates a result for invalid credentials.</summary>
    /// <returns>An invalid-credentials result.</returns>
    public static AuthSessionResult InvalidCredentials() =>
        new(AuthSessionStatus.InvalidCredentials, null, new Dictionary<string, string[]>());

}

/// <summary>Defines the outcomes of a session-authentication operation.</summary>
public enum AuthSessionStatus
{
    /// <summary>The operation issued a valid session.</summary>
    Succeeded,

    /// <summary>The supplied login or refresh credentials were invalid.</summary>
    InvalidCredentials,

}

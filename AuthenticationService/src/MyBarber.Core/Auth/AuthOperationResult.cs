namespace MyBarber.Core.Auth;

/// <summary>Represents the outcome of a non-session authentication operation.</summary>
public sealed class AuthOperationResult
{
    private AuthOperationResult(
        AuthOperationStatus status,
        IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        Status = status;
        FieldErrors = fieldErrors;
    }

    /// <summary>Gets the operation status.</summary>
    public AuthOperationStatus Status { get; }

    /// <summary>Gets field-specific errors when the operation fails validation.</summary>
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    /// <summary>Creates a successful operation result.</summary>
    /// <returns>A successful result.</returns>
    public static AuthOperationResult Succeeded() =>
        new(AuthOperationStatus.Succeeded, new Dictionary<string, string[]>());

    /// <summary>Creates a result for an invalid or expired token.</summary>
    /// <returns>An invalid-token result.</returns>
    public static AuthOperationResult InvalidToken() =>
        new(AuthOperationStatus.InvalidToken, new Dictionary<string, string[]>());

    /// <summary>Creates a result containing field-specific validation errors.</summary>
    /// <param name="errors">The validation errors.</param>
    /// <returns>A validation-failed result.</returns>
    public static AuthOperationResult ValidationFailed(IReadOnlyDictionary<string, string[]> errors) =>
        new(AuthOperationStatus.ValidationFailed, errors ?? throw new ArgumentNullException(nameof(errors)));
}

/// <summary>Defines the outcomes of a non-session authentication operation.</summary>
public enum AuthOperationStatus
{
    /// <summary>The operation completed successfully.</summary>
    Succeeded,

    /// <summary>The supplied token was invalid or expired.</summary>
    InvalidToken,

    /// <summary>The operation failed input validation.</summary>
    ValidationFailed
}

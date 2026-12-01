namespace MyBarber.Core.Auth;

/// <summary>Represents the outcome of an account registration attempt.</summary>
public sealed class RegistrationResult
{
    private RegistrationResult(
        RegistrationStatus status,
        IReadOnlyDictionary<string, string[]> fieldErrors)
    {
        Status = status;
        FieldErrors = fieldErrors;
    }

    /// <summary>Gets the registration outcome status.</summary>
    public RegistrationStatus Status { get; }

    /// <summary>Gets field-specific validation errors, if registration failed validation.</summary>
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    /// <summary>Creates a successful registration result.</summary>
    /// <returns>A successful result.</returns>
    public static RegistrationResult Succeeded() =>
        new(RegistrationStatus.Succeeded, new Dictionary<string, string[]>());

    /// <summary>Creates a result indicating that the email is already registered.</summary>
    /// <returns>A duplicate-email result.</returns>
    public static RegistrationResult EmailAlreadyExists() =>
        new(RegistrationStatus.EmailAlreadyExists, new Dictionary<string, string[]>());

    /// <summary>Creates a result containing field-specific validation errors.</summary>
    /// <param name="fieldErrors">Validation errors grouped by request field.</param>
    /// <returns>A validation-failure result.</returns>
    public static RegistrationResult ValidationFailed(
        IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(RegistrationStatus.ValidationFailed,
            fieldErrors ?? throw new ArgumentNullException(nameof(fieldErrors)));
}

/// <summary>Identifies the outcome of a registration attempt.</summary>
public enum RegistrationStatus
{
    /// <summary>The account was created successfully.</summary>
    Succeeded,

    /// <summary>The email address is already associated with an account.</summary>
    EmailAlreadyExists,

    /// <summary>The submitted registration data did not satisfy validation rules.</summary>
    ValidationFailed
}

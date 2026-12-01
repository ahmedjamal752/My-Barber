using System.Globalization;
using System.Resources;

namespace MyBarber.Core.Resources;

/// <summary>Provides localized authentication and validation messages.</summary>
public static class AuthErrorMessages
{
    private static readonly ResourceManager ResourceManager =
        new("MyBarber.Core.Resources.ErrorMessages", typeof(AuthErrorMessages).Assembly);

    /// <summary>Gets a localized message for a required field.</summary>
    public static string RequiredField => Get(nameof(RequiredField));

    /// <summary>Gets a localized message for an invalid email address.</summary>
    public static string InvalidEmail => Get(nameof(InvalidEmail));

    /// <summary>Gets a localized message for an overlong full name.</summary>
    public static string FullNameTooLong => Get(nameof(FullNameTooLong));

    /// <summary>Gets a localized message for an overlong email address.</summary>
    public static string EmailTooLong => Get(nameof(EmailTooLong));

    /// <summary>Gets a localized message for an overlong phone number.</summary>
    public static string PhoneTooLong => Get(nameof(PhoneTooLong));

    /// <summary>Gets a localized message for a password outside the supported length.</summary>
    public static string PasswordLength => Get(nameof(PasswordLength));

    /// <summary>Gets a localized message for an already registered email address.</summary>
    public static string EmailAlreadyRegistered => Get(nameof(EmailAlreadyRegistered));

    /// <summary>Gets a localized message for a password that is too short.</summary>
    public static string PasswordTooShort => Get(nameof(PasswordTooShort));

    /// <summary>Gets a localized message for invalid registration details.</summary>
    public static string RegistrationFailed => Get(nameof(RegistrationFailed));

    /// <summary>Gets the message shown after successful registration.</summary>
    public static string RegistrationSucceeded => Get(nameof(RegistrationSucceeded));

    /// <summary>Gets the generic message shown after a password-reset request.</summary>
    public static string CheckYourInbox => Get(nameof(CheckYourInbox));

    /// <summary>Gets the generic message shown when login is not permitted.</summary>
    public static string LoginFailed => Get(nameof(LoginFailed));

    /// <summary>Gets the message shown after successful password reset.</summary>
    public static string PasswordReset => Get(nameof(PasswordReset));

    /// <summary>Gets the message shown after successful password change.</summary>
    public static string PasswordChanged => Get(nameof(PasswordChanged));

    /// <summary>Gets the message shown for an invalid authentication token.</summary>
    public static string InvalidToken => Get(nameof(InvalidToken));

    private static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Authentication resource '{key}' was not found.");
}

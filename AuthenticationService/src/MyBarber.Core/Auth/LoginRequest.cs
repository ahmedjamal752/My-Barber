using System.ComponentModel.DataAnnotations;
using MyBarber.Core.Resources;

namespace MyBarber.Core.Auth;

/// <summary>Contains the credentials accepted by the login endpoint.</summary>
public sealed class LoginRequest
{
    /// <summary>Gets or sets the account email address.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [EmailAddress(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.InvalidEmail))]
    [StringLength(256, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.EmailTooLong))]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the account password.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(128, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.PasswordLength))]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Contains an email address used for a password-reset request.</summary>
public sealed class EmailRequest
{
    /// <summary>Gets or sets the email address.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [EmailAddress(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.InvalidEmail))]
    [StringLength(256, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.EmailTooLong))]
    public string Email { get; set; } = string.Empty;
}

/// <summary>Contains credentials for completing a password reset.</summary>
public sealed class ResetPasswordRequest
{
    /// <summary>Gets or sets the account email address.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [EmailAddress(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.InvalidEmail))]
    [StringLength(256, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.EmailTooLong))]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the URL-safe, one-time reset token.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(4096)]
    public string Token { get; set; } = string.Empty;

    /// <summary>Gets or sets the new password.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(128, MinimumLength = 6, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.PasswordLength))]
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>Contains the current and replacement passwords for an authenticated account.</summary>
public sealed class ChangePasswordRequest
{
    /// <summary>Gets or sets the current password.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>Gets or sets the replacement password.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(128, MinimumLength = 6, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.PasswordLength))]
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>Contains the refresh token to rotate or revoke.</summary>
public sealed class RefreshTokenRequest
{
    /// <summary>Gets or sets the opaque refresh token.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(256)]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>Represents a generic API message without account-specific information.</summary>
public sealed class AuthMessageResponse(string message)
{
    /// <summary>Gets the message.</summary>
    public string Message { get; } = message ?? throw new ArgumentNullException(nameof(message));
}

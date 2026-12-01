using System.ComponentModel.DataAnnotations;
using MyBarber.Core.Resources;

namespace MyBarber.Core.Auth;

/// <summary>Contains the fields accepted when registering a client account.</summary>
public sealed class RegisterRequest
{
    /// <summary>Gets or sets the registrant's full name.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [NotEmptyOrWhitespace(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(100, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.FullNameTooLong))]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the registrant's email address.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [NotEmptyOrWhitespace(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [EmailAddress(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.InvalidEmail))]
    [StringLength(256, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.EmailTooLong))]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the registrant's phone number.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [NotEmptyOrWhitespace(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(32, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.PhoneTooLong))]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the password; it is never returned by the API.</summary>
    [Required(ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.RequiredField))]
    [StringLength(128, MinimumLength = 6, ErrorMessageResourceType = typeof(AuthErrorMessages), ErrorMessageResourceName = nameof(AuthErrorMessages.PasswordLength))]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Validates that a required string contains at least one non-whitespace character.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NotEmptyOrWhitespaceAttribute : ValidationAttribute
{
    /// <summary>Determines whether the supplied value contains non-whitespace characters.</summary>
    /// <param name="value">The value being validated.</param>
    /// <param name="validationContext">The current validation context.</param>
    /// <returns>A validation result indicating success or failure.</returns>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string text && !string.IsNullOrWhiteSpace(text))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
    }
}

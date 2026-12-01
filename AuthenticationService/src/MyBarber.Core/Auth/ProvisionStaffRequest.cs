using System.ComponentModel.DataAnnotations;
using MyBarber.Core.Resources;

namespace MyBarber.Core.Auth;

/// <summary>Contains operator-supplied data for one-time staff-account provisioning.</summary>
public sealed class ProvisionStaffRequest
{
    /// <summary>Gets or sets the staff member's display name.</summary>
    [Required]
    [NotEmptyOrWhitespace]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the staff member's email address.</summary>
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets the staff member's phone number.</summary>
    [Required]
    [NotEmptyOrWhitespace]
    [StringLength(32)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the initial password, which is hashed by ASP.NET Core Identity.</summary>
    [Required]
    [StringLength(128, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Gets or sets the server-approved staff role: admin or barber.</summary>
    [Required]
    [RegularExpression("(?i)^(admin|barber)$")]
    public string Role { get; set; } = string.Empty;
}

/// <summary>Creates staff accounts outside public registration.</summary>
public interface IStaffProvisioner
{
    /// <summary>Creates an admin or barber account for immediate use.</summary>
    /// <param name="request">The operator-supplied staff details.</param>
    /// <param name="cancellationToken">A token that can cancel the provisioning operation.</param>
    Task ProvisionAsync(ProvisionStaffRequest request, CancellationToken cancellationToken = default);
}

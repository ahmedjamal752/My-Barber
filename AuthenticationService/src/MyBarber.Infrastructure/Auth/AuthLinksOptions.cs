using System.ComponentModel.DataAnnotations;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Contains the frontend base URL used when generating one-time authentication links.</summary>
public sealed class AuthLinksOptions
{
    /// <summary>Gets the configuration section name.</summary>
    public const string SectionName = "AuthLinks";

    /// <summary>Gets or sets the Expo application base URL.</summary>
    [Required]
    [Url]
    public string BaseUrl { get; set; } = "http://localhost:19006";
}

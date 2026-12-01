using System.ComponentModel.DataAnnotations;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Contains SMTP settings used to deliver authentication emails.</summary>
public sealed class EmailOptions
{
    /// <summary>Gets the configuration section name.</summary>
    public const string SectionName = "Email";

    /// <summary>Gets or sets the SMTP host.</summary>
    [Required]
    public string Host { get; set; } = "localhost";

    /// <summary>Gets or sets the SMTP port.</summary>
    [Range(1, 65535)]
    public int Port { get; set; } = 1025;

    /// <summary>Gets or sets the sender address.</summary>
    [Required]
    [EmailAddress]
    public string FromAddress { get; set; } = "no-reply@mybarber.local";

    /// <summary>Gets or sets the sender display name.</summary>
    [Required]
    public string FromName { get; set; } = "My Barber";

    /// <summary>Gets or sets optional SMTP authentication user name.</summary>
    public string? UserName { get; set; }

    /// <summary>Gets or sets optional SMTP authentication password.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets whether to use TLS for the SMTP connection.</summary>
    public bool UseTls { get; set; }
}

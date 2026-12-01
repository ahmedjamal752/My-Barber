using Microsoft.AspNetCore.Identity;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Represents an application account persisted by ASP.NET Core Identity.</summary>
public sealed class AppUser : IdentityUser<Guid>
{
    /// <summary>Gets or sets the user's full name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Gets or sets the account creation time in UTC.</summary>
    public DateTimeOffset CreatedAtUtc { get; set; }
}

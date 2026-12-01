using Microsoft.AspNetCore.Identity;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Represents a server-managed authorization role.</summary>
public sealed class AppRole : IdentityRole<Guid>
{
    /// <summary>Initializes an application role.</summary>
    public AppRole()
    {
    }
}

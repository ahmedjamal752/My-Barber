namespace MyBarber.Core.Auth;

/// <summary>Contains user profile fields safe to return to an API client.</summary>
public sealed class AuthUserResponse
{
    /// <summary>Initializes a public user profile response.</summary>
    /// <param name="id">The user's stable identifier.</param>
    /// <param name="fullName">The user's display name.</param>
    /// <param name="email">The user's email address.</param>
    /// <param name="phone">The user's phone number, if provided.</param>
    /// <param name="role">The server-assigned account role.</param>
    public AuthUserResponse(Guid id, string fullName, string email, string? phone, string role)
    {
        Id = id;
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Phone = phone;
        Role = role ?? throw new ArgumentNullException(nameof(role));
    }

    /// <summary>Gets the user's stable identifier.</summary>
    public Guid Id { get; }

    /// <summary>Gets the user's full name.</summary>
    public string FullName { get; }

    /// <summary>Gets the user's email address.</summary>
    public string Email { get; }

    /// <summary>Gets the user's phone number, if provided.</summary>
    public string? Phone { get; }

    /// <summary>Gets the server-assigned account role.</summary>
    public string Role { get; }
}

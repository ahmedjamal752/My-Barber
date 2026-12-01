namespace MyBarber.Core.Auth;

/// <summary>Issues signed access tokens for authenticated users.</summary>
public interface IAuthTokenIssuer
{
    /// <summary>Creates a bearer access token for a user and their assigned roles.</summary>
    /// <param name="userId">The user's stable identifier.</param>
    /// <param name="email">The user's email address.</param>
    /// <param name="fullName">The user's display name.</param>
    /// <param name="roles">The roles assigned by the server.</param>
    /// <returns>The signed access token and its lifetime.</returns>
    IssuedAccessToken CreateAccessToken(
        Guid userId,
        string email,
        string fullName,
        IReadOnlyCollection<string> roles);
}

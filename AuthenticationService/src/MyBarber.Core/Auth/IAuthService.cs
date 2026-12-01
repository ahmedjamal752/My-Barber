namespace MyBarber.Core.Auth;

/// <summary>Provides authentication and password-management use cases.</summary>
public interface IAuthService : IRegistrationService
{
    /// <summary>Authenticates a user with an email address and password.</summary>
    /// <param name="request">The login credentials.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The authentication result.</returns>
    Task<AuthSessionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Sends a password-reset email without revealing whether the address is registered.</summary>
    /// <param name="email">The requested account email.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Resets a password using a one-time email token.</summary>
    /// <param name="request">The email, reset token, and new password.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The reset outcome.</returns>
    Task<AuthOperationResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Changes the password for an authenticated account and revokes its refresh tokens.</summary>
    /// <param name="userId">The authenticated account identifier.</param>
    /// <param name="request">The current and new passwords.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The password-change outcome.</returns>
    Task<AuthOperationResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>Rotates a refresh token and issues a new session token pair.</summary>
    /// <param name="refreshToken">The currently valid opaque refresh token.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The new session, or an invalid-credentials result.</returns>
    Task<AuthSessionResult> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>Revokes a refresh token. Repeating the request is safe.</summary>
    /// <param name="refreshToken">The opaque refresh token to revoke.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>Gets the public profile of an authenticated account.</summary>
    /// <param name="userId">The authenticated account identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The public profile, or null if the account no longer exists.</returns>
    Task<AuthUserResponse?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

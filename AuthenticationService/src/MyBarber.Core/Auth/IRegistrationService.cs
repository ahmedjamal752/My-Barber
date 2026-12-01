namespace MyBarber.Core.Auth;

/// <summary>Provides the client-account registration use case.</summary>
public interface IRegistrationService
{
    /// <summary>Creates a client account without starting an authenticated session.</summary>
    /// <param name="request">The validated registration details.</param>
    /// <param name="cancellationToken">A token that can cancel database operations.</param>
    /// <returns>The registration outcome.</returns>
    Task<RegistrationResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default);
}

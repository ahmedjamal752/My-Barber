namespace MyBarber.Core.Auth;

/// <summary>Handles registration commands through the authentication service.</summary>
public sealed class RegisterUserHandler(IRegistrationService registrationService)
    : CommandHandler<RegisterRequest, RegistrationResult>
{
    private readonly IRegistrationService _registrationService =
        registrationService ?? throw new ArgumentNullException(nameof(registrationService));

    /// <inheritdoc />
    public override Task<RegistrationResult> HandleAsync(
        RegisterRequest command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        return _registrationService.RegisterAsync(command, cancellationToken);
    }
}

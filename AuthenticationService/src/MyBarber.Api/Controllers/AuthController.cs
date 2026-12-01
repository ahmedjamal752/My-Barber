using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBarber.Core.Auth;
using MyBarber.Core.Resources;

namespace MyBarber.Api.Controllers;

/// <summary>Provides authentication and password-management endpoints.</summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    RegisterUserHandler registerUserHandler,
    IAuthService authService) : ControllerBase
{
    private readonly RegisterUserHandler _registerUserHandler =
        registerUserHandler ?? throw new ArgumentNullException(nameof(registerUserHandler));
    private readonly IAuthService _authService =
        authService ?? throw new ArgumentNullException(nameof(authService));

    /// <summary>Creates a client account that can sign in immediately.</summary>
    /// <param name="request">The new account's registration details.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>A created response, or a validation/conflict response.</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthMessageResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registerUserHandler.HandleAsync(request, cancellationToken);

        return result.Status switch
        {
            RegistrationStatus.Succeeded => StatusCode(
                StatusCodes.Status201Created,
                new AuthMessageResponse(AuthErrorMessages.RegistrationSucceeded)),
            RegistrationStatus.EmailAlreadyExists => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = AuthErrorMessages.EmailAlreadyRegistered
            }),
            RegistrationStatus.ValidationFailed => BadRequest(new ValidationProblemDetails(
                result.FieldErrors.ToDictionary(pair => pair.Key, pair => pair.Value))),
            _ => throw new InvalidOperationException("The registration result was not recognized.")
        };
    }

    /// <summary>Authenticates an account using its email address and password.</summary>
    /// <param name="request">The login credentials.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The user profile and access/refresh tokens.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        return result.Status switch
        {
            AuthSessionStatus.Succeeded => Ok(result.Response),
            AuthSessionStatus.InvalidCredentials => Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = AuthErrorMessages.LoginFailed
            }),
            _ => throw new InvalidOperationException("The login result was not recognized.")
        };
    }

    /// <summary>Requests a password-reset email without account enumeration.</summary>
    /// <param name="request">The email address associated with the account.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The same generic response for registered and unknown addresses.</returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(AuthMessageResponse), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] EmailRequest request,
        CancellationToken cancellationToken)
    {
        await _authService.RequestPasswordResetAsync(request.Email, cancellationToken);
        return Accepted(new AuthMessageResponse(AuthErrorMessages.CheckYourInbox));
    }

    /// <summary>Resets an account password using a one-time email token.</summary>
    /// <param name="request">The email, token, and new password.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>A success response or a validation/token error.</returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(AuthMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.ResetPasswordAsync(request, cancellationToken);
        return result.Status switch
        {
            AuthOperationStatus.Succeeded => Ok(new AuthMessageResponse(AuthErrorMessages.PasswordReset)),
            AuthOperationStatus.InvalidToken => BadRequest(InvalidTokenProblem()),
            AuthOperationStatus.ValidationFailed => BadRequest(new ValidationProblemDetails(
                result.FieldErrors.ToDictionary(pair => pair.Key, pair => pair.Value))),
            _ => throw new InvalidOperationException("The password-reset result was not recognized.")
        };
    }

    /// <summary>Changes the password for the authenticated account.</summary>
    /// <param name="request">The current and new passwords.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>No content after success, or a validation response.</returns>
    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetAuthenticatedUserId();
        var result = await _authService.ChangePasswordAsync(userId, request, cancellationToken);
        return result.Status switch
        {
            AuthOperationStatus.Succeeded => NoContent(),
            AuthOperationStatus.InvalidToken => Unauthorized(),
            AuthOperationStatus.ValidationFailed => BadRequest(new ValidationProblemDetails(
                result.FieldErrors.ToDictionary(pair => pair.Key, pair => pair.Value))),
            _ => throw new InvalidOperationException("The password-change result was not recognized.")
        };
    }

    /// <summary>Rotates a refresh token and issues a new access/refresh pair.</summary>
    /// <param name="request">The currently held refresh token.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The new session or an unauthorized response.</returns>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshAsync(request.RefreshToken, cancellationToken);
        return result.Status == AuthSessionStatus.Succeeded
            ? Ok(result.Response)
            : Unauthorized();
    }

    /// <summary>Revokes a refresh token. The request is safe to repeat and works after access-token expiry.</summary>
    /// <param name="request">The refresh token to revoke.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>No content.</returns>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        await _authService.LogoutAsync(request.RefreshToken, cancellationToken);
        return NoContent();
    }

    /// <summary>Gets the authenticated user's public profile.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The current user's profile.</returns>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var user = await _authService.GetCurrentUserAsync(GetAuthenticatedUserId(), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    private Guid GetAuthenticatedUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(userId, out var parsedUserId)
            ? parsedUserId
            : throw new InvalidOperationException("The authenticated user identifier claim is missing or invalid.");
    }

    private static ProblemDetails InvalidTokenProblem() => new()
    {
        Status = StatusCodes.Status400BadRequest,
        Title = AuthErrorMessages.InvalidToken
    };
}

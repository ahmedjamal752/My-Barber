using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyBarber.Core.Auth;
using MyBarber.Core.Resources;
using MyBarber.Infrastructure.Resources;
using MySqlConnector;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Implements Identity-backed registration, authentication, and account-security flows.</summary>
public sealed class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    RoleManager<AppRole> roleManager,
    AuthDbContext dbContext,
    IAuthTokenIssuer tokenIssuer,
    IEmailSender emailSender,
    IOptions<JwtOptions> jwtOptions,
    IOptions<AuthLinksOptions> authLinksOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly UserManager<AppUser> _userManager =
        userManager ?? throw new ArgumentNullException(nameof(userManager));
    private readonly SignInManager<AppUser> _signInManager =
        signInManager ?? throw new ArgumentNullException(nameof(signInManager));
    private readonly RoleManager<AppRole> _roleManager =
        roleManager ?? throw new ArgumentNullException(nameof(roleManager));
    private readonly AuthDbContext _dbContext =
        dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly IAuthTokenIssuer _tokenIssuer =
        tokenIssuer ?? throw new ArgumentNullException(nameof(tokenIssuer));
    private readonly IEmailSender _emailSender =
        emailSender ?? throw new ArgumentNullException(nameof(emailSender));
    private readonly JwtOptions _jwtOptions = jwtOptions?.Value
        ?? throw new ArgumentNullException(nameof(jwtOptions));
    private readonly AuthLinksOptions _authLinksOptions = authLinksOptions?.Value
        ?? throw new ArgumentNullException(nameof(authLinksOptions));
    private readonly ILogger<AuthService> _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc />
    public async Task<RegistrationResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var email = request.Email.Trim();
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            return RegistrationResult.EmailAlreadyExists();
        }

        if (!await _roleManager.RoleExistsAsync(UserRoleNames.Client))
        {
            _logger.LogError("{LogMessage}", InfrastructureLogMessages.ClientRoleNotSeeded);
            throw new InvalidOperationException("The client role is not available in the database.");
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.Phone.Trim(),
            EmailConfirmed = true,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        try
        {
            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return MapIdentityErrors(createResult);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, UserRoleNames.Client);
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(
                    "{LogMessage} UserId {UserId}",
                    InfrastructureLogMessages.ClientRoleAssignmentFailed,
                    user.Id);
                throw new InvalidOperationException("The client role could not be assigned.");
            }

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation(
                "{LogMessage} UserId {UserId}",
                InfrastructureLogMessages.ClientRegistered,
                user.Id);

            return RegistrationResult.Succeeded();
        }
        catch (DbUpdateException exception) when (exception.GetBaseException() is MySqlException { Number: 1062 })
        {
            return RegistrationResult.EmailAlreadyExists();
        }
    }

    /// <inheritdoc />
    public async Task<AuthSessionResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return AuthSessionResult.InvalidCredentials();
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);
        if (!passwordResult.Succeeded)
        {
            return AuthSessionResult.InvalidCredentials();
        }

        return AuthSessionResult.Succeeded(await CreateSessionAsync(user, cancellationToken));
    }

    /// <inheritdoc />
    public async Task RequestPasswordResetAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            return;
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = EncodeToken(token);
        var link = BuildLink(
            "/auth/reset-password",
            ("email", user.Email!),
            ("token", encodedToken));
        var body = $"<p>Use this link to reset your My Barber password:</p><p><a href=\"{HtmlEncoder.Default.Encode(link)}\">Reset password</a></p>";

        try
        {
            await _emailSender.SendAsync(user.Email!, "Reset your My Barber password", body, cancellationToken);
        }
        catch (EmailDeliveryException exception)
        {
            LogEmailDeliveryFailure(exception, user.Id);
        }
    }

    /// <inheritdoc />
    public async Task<AuthOperationResult> ResetPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        var token = DecodeToken(request.Token);
        if (user is null || token is null)
        {
            return AuthOperationResult.InvalidToken();
        }

        var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Code == "InvalidToken"))
            {
                return AuthOperationResult.InvalidToken();
            }

            return AuthOperationResult.ValidationFailed(MapIdentityErrors(result).FieldErrors);
        }

        await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
        return AuthOperationResult.Succeeded();
    }

    /// <inheritdoc />
    public async Task<AuthOperationResult> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return AuthOperationResult.InvalidToken();
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            return AuthOperationResult.ValidationFailed(MapIdentityErrors(result).FieldErrors);
        }

        await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
        return AuthOperationResult.Succeeded();
    }

    /// <inheritdoc />
    public async Task<AuthSessionResult> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        var tokenHash = HashToken(refreshToken);
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var existing = await _dbContext.RefreshTokens
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        if (existing?.RevokedAtUtc is not null)
        {
            await RevokeAllRefreshTokensAsync(existing.UserId, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return AuthSessionResult.InvalidCredentials();
        }

        if (existing is null || existing.RevokedAtUtc is not null || existing.ExpiresAtUtc <= now)
        {
            return AuthSessionResult.InvalidCredentials();
        }

        var changed = await _dbContext.RefreshTokens
            .Where(token => token.Id == existing.Id
                && token.RevokedAtUtc == null
                && token.ExpiresAtUtc > now)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(token => token.RevokedAtUtc, now),
                cancellationToken);
        if (changed != 1)
        {
            return AuthSessionResult.InvalidCredentials();
        }

        var response = await CreateSessionAsync(existing.User, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return AuthSessionResult.Succeeded(response);
    }

    /// <inheritdoc />
    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        var tokenHash = HashToken(refreshToken);
        var now = DateTimeOffset.UtcNow;
        await _dbContext.RefreshTokens
            .Where(token => token.TokenHash == tokenHash && token.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(token => token.RevokedAtUtc, now),
                cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AuthUserResponse?> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.Contains(UserRoleNames.Admin, StringComparer.OrdinalIgnoreCase)
            ? UserRoleNames.Admin
            : roles.Contains(UserRoleNames.Barber, StringComparer.OrdinalIgnoreCase)
                ? UserRoleNames.Barber
                : UserRoleNames.Client;

        return ToUserResponse(user, role);
    }

    private async Task<AuthResponse> CreateSessionAsync(AppUser user, CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.Contains(UserRoleNames.Admin, StringComparer.OrdinalIgnoreCase)
            ? UserRoleNames.Admin
            : roles.Contains(UserRoleNames.Barber, StringComparer.OrdinalIgnoreCase)
                ? UserRoleNames.Barber
                : UserRoleNames.Client;
        var accessToken = _tokenIssuer.CreateAccessToken(user.Id, user.Email!, user.FullName, roles.ToArray());
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
        var now = DateTimeOffset.UtcNow;

        _dbContext.RefreshTokens.Add(new RefreshTokenEntity
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(_jwtOptions.RefreshTokenDays)
        });
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            ToUserResponse(user, role),
            accessToken.Value,
            refreshToken,
            accessToken.ExpiresIn);
    }

    private async Task RevokeAllRefreshTokensAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        await _dbContext.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(token => token.RevokedAtUtc, now),
                cancellationToken);
    }

    private string BuildLink(string path, params (string Key, string Value)[] query)
    {
        var queryString = string.Join(
            "&",
            query.Select(parameter =>
                $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}"));
        return $"{_authLinksOptions.BaseUrl.TrimEnd('/')}{path}?{queryString}";
    }

    private static string EncodeToken(string token) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

    private static string? DecodeToken(string encodedToken)
    {
        if (string.IsNullOrWhiteSpace(encodedToken))
        {
            return null;
        }

        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private void LogEmailDeliveryFailure(EmailDeliveryException exception, Guid userId) =>
        _logger.LogError(
            exception,
            "{LogMessage} UserId {UserId}",
            InfrastructureLogMessages.AuthEmailDeliveryFailed,
            userId);

    private static AuthUserResponse ToUserResponse(AppUser user, string role) =>
        new(user.Id, user.FullName, user.Email!, user.PhoneNumber, role);

    private static RegistrationResult MapIdentityErrors(IdentityResult result)
    {
        if (result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            return RegistrationResult.EmailAlreadyExists();
        }

        var errors = result.Errors
            .GroupBy(error => error.Code == "PasswordMismatch"
                ? "currentPassword"
                : error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Code switch
                {
                    "PasswordTooShort" => AuthErrorMessages.PasswordTooShort,
                    "PasswordMismatch" => "The current password is incorrect.",
                    "InvalidEmail" => AuthErrorMessages.InvalidEmail,
                    _ => AuthErrorMessages.RegistrationFailed
                }).Distinct().ToArray());

        if (errors.Count == 0)
        {
            errors.Add("password", [AuthErrorMessages.RegistrationFailed]);
        }

        return RegistrationResult.ValidationFailed(errors);
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyBarber.Core.Auth;
using MyBarber.Infrastructure.Resources;
using MySqlConnector;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Provisions staff identities through an explicit operator-run command.</summary>
public sealed class StaffProvisioner(
    UserManager<AppUser> userManager,
    RoleManager<AppRole> roleManager,
    AuthDbContext dbContext,
    ILogger<StaffProvisioner> logger) : IStaffProvisioner
{
    private readonly UserManager<AppUser> _userManager =
        userManager ?? throw new ArgumentNullException(nameof(userManager));
    private readonly RoleManager<AppRole> _roleManager =
        roleManager ?? throw new ArgumentNullException(nameof(roleManager));
    private readonly AuthDbContext _dbContext =
        dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly ILogger<StaffProvisioner> _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));

    /// <inheritdoc />
    public async Task ProvisionAsync(
        ProvisionStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var email = request.Email.Trim();
        var role = request.Role.Trim().ToLowerInvariant();
        if (role is not (UserRoleNames.Admin or UserRoleNames.Barber))
        {
            throw new ArgumentException("Only admin and barber roles can be provisioned.", nameof(request));
        }

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new InvalidOperationException("A user with this email address already exists.");
        }
        if (!await _roleManager.RoleExistsAsync(role))
        {
            throw new InvalidOperationException($"The '{role}' role is not available in the database.");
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
                throw new InvalidOperationException(
                    $"Staff account creation failed: {string.Join(", ", createResult.Errors.Select(error => error.Code))}");
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Staff role assignment failed: {string.Join(", ", roleResult.Errors.Select(error => error.Code))}");
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.GetBaseException() is MySqlException { Number: 1062 })
        {
            throw new InvalidOperationException("A user with this email address already exists.", exception);
        }

        _logger.LogInformation(
            "{LogMessage} UserId {UserId} Role {Role}",
            InfrastructureLogMessages.StaffAccountProvisioned,
            user.Id,
            role);
    }
}

using System.Globalization;
using System.Resources;

namespace MyBarber.Infrastructure.Resources;

/// <summary>Provides resource-backed structured log messages for infrastructure operations.</summary>
public static class InfrastructureLogMessages
{
    private static readonly ResourceManager ResourceManager =
        new("MyBarber.Infrastructure.Resources.LogMessages", typeof(InfrastructureLogMessages).Assembly);

    /// <summary>Gets the message logged when the client role is missing.</summary>
    public static string ClientRoleNotSeeded => Get(nameof(ClientRoleNotSeeded));

    /// <summary>Gets the message logged when role assignment fails.</summary>
    public static string ClientRoleAssignmentFailed => Get(nameof(ClientRoleAssignmentFailed));

    /// <summary>Gets the message logged after successful client registration.</summary>
    public static string ClientRegistered => Get(nameof(ClientRegistered));

    /// <summary>Gets the message logged after an operator provisions a staff account.</summary>
    public static string StaffAccountProvisioned => Get(nameof(StaffAccountProvisioned));

    /// <summary>Gets the message logged when a transactional email cannot be delivered.</summary>
    public static string AuthEmailDeliveryFailed => Get(nameof(AuthEmailDeliveryFailed));

    private static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Infrastructure log resource '{key}' was not found.");
}

namespace MyBarber.Core.Auth;

/// <summary>Defines the role names used by authentication and authorization.</summary>
public static class UserRoleNames
{
    /// <summary>Gets the role assigned to newly registered public accounts.</summary>
    public const string Client = "client";

    /// <summary>Gets the role reserved for barber accounts.</summary>
    public const string Barber = "barber";

    /// <summary>Gets the role reserved for administrator accounts.</summary>
    public const string Admin = "admin";
}

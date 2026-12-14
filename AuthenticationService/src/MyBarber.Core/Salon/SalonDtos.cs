using System.ComponentModel.DataAnnotations;

namespace MyBarber.Core.Salon;

/// <summary>Defines the allowed service categories.</summary>
public static class ServiceCategories
{
    /// <summary>Gets all supported category names.</summary>
    public static readonly string[] All = ["Coupe", "Barbe", "Soin", "Combo"];
}

/// <summary>Defines the appointment lifecycle states exposed by the API.</summary>
public static class AppointmentStatuses
{
    /// <summary>Awaiting confirmation.</summary>
    public const string Pending = "pending";

    /// <summary>Confirmed.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>Completed.</summary>
    public const string Completed = "completed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets all valid states.</summary>
    public static readonly string[] All = [Pending, Confirmed, Completed, Cancelled];
}

/// <summary>A bookable salon service.</summary>
public sealed record ServiceDto(
    Guid Id, string Name, string Category, decimal Price, int Duration,
    string Description, bool Popular, string IconName);

/// <summary>Payload to create or replace a service.</summary>
public sealed class ServiceRequest
{
    /// <summary>Gets or sets the service name.</summary>
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the category (Coupe, Barbe, Soin, Combo).</summary>
    [Required]
    public string Category { get; set; } = "Coupe";

    /// <summary>Gets or sets the price.</summary>
    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    /// <summary>Gets or sets the duration in minutes.</summary>
    [Range(5, 600)]
    public int Duration { get; set; }

    /// <summary>Gets or sets the description.</summary>
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the service is featured.</summary>
    public bool Popular { get; set; }

    /// <summary>Gets or sets the icon name.</summary>
    [StringLength(64)]
    public string IconName { get; set; } = "cut-outline";
}

/// <summary>A salon barber.</summary>
public sealed record BarberDto(
    Guid Id, string Name, string Role, double Rating, int ReviewCount,
    string Experience, string Specialty, string Avatar, bool AvailableToday);

/// <summary>Payload to create or replace a barber.</summary>
public sealed class BarberRequest
{
    /// <summary>Gets or sets the display name.</summary>
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the job title.</summary>
    [Required, StringLength(120)]
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the experience summary.</summary>
    [StringLength(120)]
    public string Experience { get; set; } = string.Empty;

    /// <summary>Gets or sets the specialty.</summary>
    [StringLength(200)]
    public string Specialty { get; set; } = string.Empty;

    /// <summary>Gets or sets the avatar URL.</summary>
    [StringLength(500)]
    public string Avatar { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the barber works today.</summary>
    public bool AvailableToday { get; set; } = true;

    /// <summary>Gets or sets the optional linked barber user account.</summary>
    public Guid? UserId { get; set; }
}

/// <summary>An appointment.</summary>
public sealed record AppointmentDto(
    Guid Id, string ClientName, string ClientPhone, string ClientEmail,
    Guid ServiceId, string ServiceName, Guid BarberId, string BarberName,
    string Date, string Time, decimal Price, int Duration, string Status);

/// <summary>Payload to book an appointment.</summary>
public sealed class CreateAppointmentRequest
{
    /// <summary>Gets or sets the service.</summary>
    [Required]
    public Guid ServiceId { get; set; }

    /// <summary>Gets or sets the barber.</summary>
    [Required]
    public Guid BarberId { get; set; }

    /// <summary>Gets or sets the date as yyyy-MM-dd.</summary>
    [Required]
    public string Date { get; set; } = string.Empty;

    /// <summary>Gets or sets the time as HH:mm.</summary>
    [Required]
    public string Time { get; set; } = string.Empty;

    /// <summary>Gets or sets the client name (defaults to the account name for clients).</summary>
    [StringLength(100)]
    public string? ClientName { get; set; }

    /// <summary>Gets or sets the client phone (defaults to the account phone for clients).</summary>
    [StringLength(32)]
    public string? ClientPhone { get; set; }

    /// <summary>Gets or sets the client email (admin bookings only).</summary>
    [EmailAddress, StringLength(256)]
    public string? ClientEmail { get; set; }
}

/// <summary>Payload to change an appointment's status.</summary>
public sealed class UpdateAppointmentStatusRequest
{
    /// <summary>Gets or sets the new status: pending, confirmed, completed or cancelled.</summary>
    [Required]
    public string Status { get; set; } = string.Empty;
}

/// <summary>A time range already taken for a barber.</summary>
public sealed record BookedSlotDto(string Time, int Duration);

/// <summary>A client record.</summary>
public sealed record ClientDto(
    string Id, string Name, string Phone, string Email,
    int AppointmentsCount, string? LastVisit, string? Notes);

/// <summary>Payload to add a client.</summary>
public sealed class ClientRequest
{
    /// <summary>Gets or sets the name.</summary>
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the phone.</summary>
    [Required, StringLength(32)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the email.</summary>
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Gets or sets notes.</summary>
    [StringLength(1000)]
    public string? Notes { get; set; }
}

/// <summary>Salon public information and settings.</summary>
public sealed class SalonSettingsDto
{
    /// <summary>Gets or sets the salon name.</summary>
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the tagline.</summary>
    [StringLength(300)]
    public string Tagline { get; set; } = string.Empty;

    /// <summary>Gets or sets the address.</summary>
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;

    /// <summary>Gets or sets the phone.</summary>
    [StringLength(32)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>Gets or sets the WhatsApp number.</summary>
    [StringLength(32)]
    public string Whatsapp { get; set; } = string.Empty;

    /// <summary>Gets or sets the opening hours text.</summary>
    [StringLength(300)]
    public string OpeningHours { get; set; } = string.Empty;

    /// <summary>Gets or sets the Instagram handle.</summary>
    [StringLength(100)]
    public string Instagram { get; set; } = string.Empty;
}

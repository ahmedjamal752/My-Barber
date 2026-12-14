namespace MyBarber.Infrastructure.Salon;

/// <summary>A bookable service.</summary>
public sealed class ServiceEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool Popular { get; set; }
    public string IconName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>A barber working at the salon.</summary>
public sealed class BarberEntity
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Experience { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public bool AvailableToday { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

/// <summary>A booked appointment; service/barber details are snapshotted at booking time.</summary>
public sealed class AppointmentEntity
{
    public Guid Id { get; set; }
    public Guid? ClientUserId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public Guid ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public Guid BarberId { get; set; }
    public string BarberName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
}

/// <summary>A client file created by staff (walk-ins and phone clients).</summary>
public sealed class ClientRecordEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

/// <summary>Single-row salon information.</summary>
public sealed class SalonSettingsEntity
{
    public int Id { get; set; } = 1;
    public string Name { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
}

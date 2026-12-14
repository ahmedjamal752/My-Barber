using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBarber.Core.Auth;
using MyBarber.Core.Salon;
using MyBarber.Infrastructure.Auth;
using MyBarber.Infrastructure.Salon;

namespace MyBarber.Api.Controllers;

/// <summary>Books and manages appointments with role-based visibility.</summary>
[ApiController]
[Authorize]
[Route("api/appointments")]
public sealed class AppointmentsController(AuthDbContext db, IConfiguration configuration) : ControllerBase
{
    /// <summary>Lists appointments visible to the caller (own for clients/barbers, all for admins).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> List(CancellationToken ct)
    {
        var query = db.Appointments.AsNoTracking();
        if (User.IsInRole(UserRoleNames.Admin))
        {
            // all
        }
        else if (User.IsInRole(UserRoleNames.Barber))
        {
            var userId = CurrentUserId();
            var barberIds = await db.Barbers.Where(b => b.UserId == userId).Select(b => b.Id).ToListAsync(ct);
            query = query.Where(a => barberIds.Contains(a.BarberId));
        }
        else
        {
            var userId = CurrentUserId();
            query = query.Where(a => a.ClientUserId == userId);
        }

        var items = await query.OrderBy(a => a.Date).ThenBy(a => a.Time).ToListAsync(ct);
        return Ok(items.Select(ToDto).ToList());
    }

    /// <summary>Lists already-booked time ranges for a barber on a date, so the UI can hide them.</summary>
    [HttpGet("booked")]
    public async Task<IActionResult> Booked([FromQuery] Guid barberId, [FromQuery] string date, CancellationToken ct)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            return ValidationProblem(Field("date", "Date invalide (yyyy-MM-dd)."));
        }
        var items = await db.Appointments.AsNoTracking()
            .Where(a => a.BarberId == barberId && a.Date == day && a.Status != AppointmentStatuses.Cancelled)
            .OrderBy(a => a.Time).ToListAsync(ct);
        return Ok(items.Select(a => new BookedSlotDto(a.Time.ToString("HH:mm", CultureInfo.InvariantCulture), a.DurationMinutes)));
    }

    /// <summary>Books an appointment.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request, CancellationToken ct)
    {
        if (!DateOnly.TryParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            return ValidationProblem(Field("date", "Date invalide (yyyy-MM-dd)."));
        }
        if (!TimeOnly.TryParseExact(request.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
        {
            return ValidationProblem(Field("time", "Heure invalide (HH:mm)."));
        }

        var now = SalonNow();
        if (day.ToDateTime(time) < now)
        {
            return ValidationProblem(Field("date", "Le rendez-vous doit être dans le futur."));
        }

        var service = await db.Services.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.ServiceId && s.IsActive, ct);
        var barber = await db.Barbers.AsNoTracking().FirstOrDefaultAsync(b => b.Id == request.BarberId && b.IsActive, ct);
        if (service is null) return ValidationProblem(Field("serviceId", "Prestation introuvable."));
        if (barber is null) return ValidationProblem(Field("barberId", "Barbier introuvable."));

        var isAdmin = User.IsInRole(UserRoleNames.Admin);
        var userId = CurrentUserId();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return Unauthorized();

        string name, phone, email;
        Guid? clientUserId;
        if (isAdmin)
        {
            if (string.IsNullOrWhiteSpace(request.ClientName))
            {
                return ValidationProblem(Field("clientName", "Le nom du client est requis."));
            }
            name = request.ClientName.Trim();
            phone = request.ClientPhone?.Trim() ?? string.Empty;
            email = request.ClientEmail?.Trim() ?? string.Empty;
            clientUserId = string.IsNullOrEmpty(email)
                ? null
                : (await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.NormalizedEmail == email.ToUpperInvariant(), ct))?.Id;
        }
        else if (User.IsInRole(UserRoleNames.Client))
        {
            name = string.IsNullOrWhiteSpace(request.ClientName) ? user.FullName : request.ClientName.Trim();
            phone = string.IsNullOrWhiteSpace(request.ClientPhone) ? user.PhoneNumber ?? string.Empty : request.ClientPhone.Trim();
            email = user.Email ?? string.Empty;
            clientUserId = user.Id;
        }
        else
        {
            return Forbid();
        }

        // Serializable transaction guards against two concurrent bookings of the same slot.
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var end = time.AddMinutes(service.DurationMinutes);
        var sameDay = await db.Appointments
            .Where(a => a.BarberId == barber.Id && a.Date == day && a.Status != AppointmentStatuses.Cancelled)
            .ToListAsync(ct);
        if (sameDay.Any(a => time < a.Time.AddMinutes(a.DurationMinutes) && a.Time < end))
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Ce créneau n'est plus disponible pour ce barbier."
            });
        }

        var entity = new AppointmentEntity
        {
            Id = Guid.NewGuid(),
            ClientUserId = clientUserId,
            ClientName = name,
            ClientPhone = phone,
            ClientEmail = email,
            ServiceId = service.Id,
            ServiceName = service.Name,
            BarberId = barber.Id,
            BarberName = barber.Name,
            Date = day,
            Time = time,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            Status = isAdmin ? AppointmentStatuses.Confirmed : AppointmentStatuses.Pending,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        db.Appointments.Add(entity);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return CreatedAtAction(nameof(List), ToDto(entity));
    }

    /// <summary>Changes an appointment status. Clients may only cancel their own; staff may set any status.</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateAppointmentStatusRequest request, CancellationToken ct)
    {
        var status = request.Status.Trim().ToLowerInvariant();
        if (!AppointmentStatuses.All.Contains(status))
        {
            return ValidationProblem(Field("status", "Statut invalide."));
        }

        var entity = await db.Appointments.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (entity is null) return NotFound();

        var userId = CurrentUserId();
        if (User.IsInRole(UserRoleNames.Admin))
        {
            // allowed
        }
        else if (User.IsInRole(UserRoleNames.Barber))
        {
            var owns = await db.Barbers.AnyAsync(b => b.Id == entity.BarberId && b.UserId == userId, ct);
            if (!owns) return NotFound();
        }
        else
        {
            if (entity.ClientUserId != userId) return NotFound();
            if (status != AppointmentStatuses.Cancelled) return Forbid();
        }

        if (entity.Status is AppointmentStatuses.Completed or AppointmentStatuses.Cancelled && entity.Status != status)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Ce rendez-vous est déjà clôturé."
            });
        }

        entity.Status = status;
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(entity));
    }

    private DateTime SalonNow()
    {
        var zoneId = configuration["Salon:TimeZone"] ?? "Africa/Casablanca";
        TimeZoneInfo zone;
        try { zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId); }
        catch (TimeZoneNotFoundException) { zone = TimeZoneInfo.Utc; }
        // Allow a small grace window so "now" bookings are not rejected by clock skew.
        return TimeZoneInfo.ConvertTime(DateTime.UtcNow, zone).AddMinutes(-5);
    }

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out var id) ? id : throw new InvalidOperationException("Missing user id claim.");
    }

    private static AppointmentDto ToDto(AppointmentEntity a) => new(
        a.Id, a.ClientName, a.ClientPhone, a.ClientEmail, a.ServiceId, a.ServiceName, a.BarberId, a.BarberName,
        a.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        a.Time.ToString("HH:mm", CultureInfo.InvariantCulture), a.Price, a.DurationMinutes, a.Status);

    private static ValidationProblemDetails Field(string key, string message) =>
        new(new Dictionary<string, string[]> { [key] = [message] });
}

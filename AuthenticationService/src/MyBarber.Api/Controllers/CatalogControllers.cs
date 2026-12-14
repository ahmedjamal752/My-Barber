using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBarber.Core.Auth;
using MyBarber.Core.Salon;
using MyBarber.Infrastructure.Auth;
using MyBarber.Infrastructure.Salon;

namespace MyBarber.Api.Controllers;

/// <summary>Manages the service catalogue. Reads are public; writes are admin-only.</summary>
[ApiController]
[Route("api/services")]
public sealed class ServicesController(AuthDbContext db) : ControllerBase
{
    /// <summary>Lists active services.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceDto>>> List(CancellationToken ct)
    {
        var items = await db.Services.AsNoTracking().Where(s => s.IsActive)
            .OrderByDescending(s => s.Popular).ThenBy(s => s.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto).ToList());
    }

    /// <summary>Creates a service.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ServiceRequest request, CancellationToken ct)
    {
        if (!ServiceCategories.All.Contains(request.Category))
        {
            return ValidationProblem(Field("category", "Catégorie invalide."));
        }
        var entity = new ServiceEntity { Id = Guid.NewGuid() };
        Apply(entity, request);
        db.Services.Add(entity);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(List), ToDto(entity));
    }

    /// <summary>Updates a service.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ServiceRequest request, CancellationToken ct)
    {
        if (!ServiceCategories.All.Contains(request.Category))
        {
            return ValidationProblem(Field("category", "Catégorie invalide."));
        }
        var entity = await db.Services.FirstOrDefaultAsync(s => s.Id == id && s.IsActive, ct);
        if (entity is null) return NotFound();
        Apply(entity, request);
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(entity));
    }

    /// <summary>Deactivates a service (existing appointments keep their snapshot).</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var entity = await db.Services.FirstOrDefaultAsync(s => s.Id == id && s.IsActive, ct);
        if (entity is null) return NotFound();
        entity.IsActive = false;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static void Apply(ServiceEntity e, ServiceRequest r)
    {
        e.Name = r.Name.Trim();
        e.Category = r.Category;
        e.Price = r.Price;
        e.DurationMinutes = r.Duration;
        e.Description = r.Description?.Trim() ?? string.Empty;
        e.Popular = r.Popular;
        e.IconName = string.IsNullOrWhiteSpace(r.IconName) ? "cut-outline" : r.IconName;
    }

    private static ServiceDto ToDto(ServiceEntity s) =>
        new(s.Id, s.Name, s.Category, s.Price, s.DurationMinutes, s.Description, s.Popular, s.IconName);

    private static ValidationProblemDetails Field(string key, string message) =>
        new(new Dictionary<string, string[]> { [key] = [message] });
}

/// <summary>Manages barbers. Reads are public; writes are admin-only.</summary>
[ApiController]
[Route("api/barbers")]
public sealed class BarbersController(AuthDbContext db) : ControllerBase
{
    /// <summary>Lists active barbers.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BarberDto>>> List(CancellationToken ct)
    {
        var items = await db.Barbers.AsNoTracking().Where(b => b.IsActive)
            .OrderByDescending(b => b.Rating).ThenBy(b => b.Name).ToListAsync(ct);
        return Ok(items.Select(ToDto).ToList());
    }

    /// <summary>Creates a barber.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BarberRequest request, CancellationToken ct)
    {
        var entity = new BarberEntity { Id = Guid.NewGuid(), Rating = 5 };
        Apply(entity, request);
        db.Barbers.Add(entity);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(List), ToDto(entity));
    }

    /// <summary>Updates a barber.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] BarberRequest request, CancellationToken ct)
    {
        var entity = await db.Barbers.FirstOrDefaultAsync(b => b.Id == id && b.IsActive, ct);
        if (entity is null) return NotFound();
        Apply(entity, request);
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(entity));
    }

    /// <summary>Deactivates a barber.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var entity = await db.Barbers.FirstOrDefaultAsync(b => b.Id == id && b.IsActive, ct);
        if (entity is null) return NotFound();
        entity.IsActive = false;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static void Apply(BarberEntity e, BarberRequest r)
    {
        e.Name = r.Name.Trim();
        e.Role = r.Role.Trim();
        e.Experience = r.Experience?.Trim() ?? string.Empty;
        e.Specialty = r.Specialty?.Trim() ?? string.Empty;
        e.Avatar = r.Avatar?.Trim() ?? string.Empty;
        e.AvailableToday = r.AvailableToday;
        e.UserId = r.UserId;
    }

    private static BarberDto ToDto(BarberEntity b) =>
        new(b.Id, b.Name, b.Role, b.Rating, b.ReviewCount, b.Experience, b.Specialty, b.Avatar, b.AvailableToday);
}

/// <summary>Reads and updates the salon information.</summary>
[ApiController]
[Route("api/salon")]
public sealed class SalonController(AuthDbContext db) : ControllerBase
{
    /// <summary>Gets the public salon information.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(SalonSettingsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var s = await db.SalonSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        return s is null ? NotFound() : Ok(ToDto(s));
    }

    /// <summary>Updates the salon information.</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] SalonSettingsDto request, CancellationToken ct)
    {
        var s = await db.SalonSettings.FirstOrDefaultAsync(ct);
        if (s is null)
        {
            s = new SalonSettingsEntity { Id = 1 };
            db.SalonSettings.Add(s);
        }
        s.Name = request.Name.Trim();
        s.Tagline = request.Tagline;
        s.Address = request.Address;
        s.Phone = request.Phone;
        s.Whatsapp = request.Whatsapp;
        s.OpeningHours = request.OpeningHours;
        s.Instagram = request.Instagram;
        await db.SaveChangesAsync(ct);
        return Ok(ToDto(s));
    }

    private static SalonSettingsDto ToDto(SalonSettingsEntity s) => new()
    {
        Name = s.Name, Tagline = s.Tagline, Address = s.Address, Phone = s.Phone,
        Whatsapp = s.Whatsapp, OpeningHours = s.OpeningHours, Instagram = s.Instagram
    };
}

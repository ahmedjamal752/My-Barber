using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBarber.Core.Auth;
using MyBarber.Core.Salon;
using MyBarber.Infrastructure.Auth;
using MyBarber.Infrastructure.Salon;

namespace MyBarber.Api.Controllers;

/// <summary>Staff view of salon clients (registered accounts plus staff-created records).</summary>
[ApiController]
[Authorize(Roles = $"{UserRoleNames.Admin},{UserRoleNames.Barber}")]
[Route("api/clients")]
public sealed class ClientsController(AuthDbContext db) : ControllerBase
{
    /// <summary>Lists clients with visit statistics.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> List(CancellationToken ct)
    {
        var records = await db.ClientRecords.AsNoTracking().ToListAsync(ct);
        var clientRoleId = await db.Roles.Where(r => r.Name == UserRoleNames.Client).Select(r => r.Id).FirstAsync(ct);
        var users = await (from u in db.Users.AsNoTracking()
                           join ur in db.UserRoles on u.Id equals ur.UserId
                           where ur.RoleId == clientRoleId
                           select new { u.Id, u.FullName, u.Email, u.PhoneNumber }).ToListAsync(ct);

        var stats = (await db.Appointments.AsNoTracking()
                .Where(a => a.Status != AppointmentStatuses.Cancelled && a.ClientEmail != "")
                .Select(a => new { a.ClientEmail, a.Date, a.Status }).ToListAsync(ct))
            .GroupBy(a => a.ClientEmail.ToLowerInvariant())
            .ToDictionary(
                g => g.Key,
                g => (Count: g.Count(), Last: g.Where(x => x.Status == AppointmentStatuses.Completed)
                    .Select(x => (DateOnly?)x.Date).DefaultIfEmpty(null).Max()));

        var result = new Dictionary<string, ClientDto>();
        foreach (var u in users)
        {
            var email = (u.Email ?? string.Empty).ToLowerInvariant();
            stats.TryGetValue(email, out var st);
            result[email] = new ClientDto(u.Id.ToString(), u.FullName, u.PhoneNumber ?? string.Empty, u.Email ?? string.Empty,
                st.Count, Format(st.Last), null);
        }
        foreach (var r in records)
        {
            var email = r.Email.ToLowerInvariant();
            stats.TryGetValue(email, out var st);
            result[email] = new ClientDto(r.Id.ToString(), r.Name, r.Phone, r.Email, st.Count, Format(st.Last), r.Notes);
        }
        return Ok(result.Values.OrderBy(c => c.Name).ToList());
    }

    /// <summary>Adds a client record (admin only).</summary>
    [Authorize(Roles = UserRoleNames.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClientRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim();
        var normalized = email.ToUpperInvariant();
        if (await db.ClientRecords.AnyAsync(c => c.Email == email, ct)
            || await db.Users.AnyAsync(u => u.NormalizedEmail == normalized, ct))
        {
            return Conflict(new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Un client avec cet email existe déjà." });
        }
        var entity = new ClientRecordEntity
        {
            Id = Guid.NewGuid(), Name = request.Name.Trim(), Phone = request.Phone.Trim(),
            Email = email, Notes = request.Notes?.Trim(), CreatedAtUtc = DateTimeOffset.UtcNow
        };
        db.ClientRecords.Add(entity);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(List), new ClientDto(entity.Id.ToString(), entity.Name, entity.Phone, entity.Email, 0, null, entity.Notes));
    }

    private static string? Format(DateOnly? d) => d?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

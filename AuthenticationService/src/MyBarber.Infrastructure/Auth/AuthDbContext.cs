using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyBarber.Core.Auth;
using MyBarber.Infrastructure.Salon;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Stores Identity accounts, roles, and role assignments in MySQL.</summary>
public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(
        options ?? throw new ArgumentNullException(nameof(options)))
{
    /// <summary>Gets refresh-token records.</summary>
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    /// <summary>Gets services.</summary>
    public DbSet<ServiceEntity> Services => Set<ServiceEntity>();

    /// <summary>Gets barbers.</summary>
    public DbSet<BarberEntity> Barbers => Set<BarberEntity>();

    /// <summary>Gets appointments.</summary>
    public DbSet<AppointmentEntity> Appointments => Set<AppointmentEntity>();

    /// <summary>Gets staff-created client records.</summary>
    public DbSet<ClientRecordEntity> ClientRecords => Set<ClientRecordEntity>();

    /// <summary>Gets salon settings.</summary>
    public DbSet<SalonSettingsEntity> SalonSettings => Set<SalonSettingsEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(user => user.FullName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.PhoneNumber).HasMaxLength(32);
            entity.Property(user => user.Email).HasMaxLength(256);
            entity.Property(user => user.NormalizedEmail).HasMaxLength(256);
            entity.HasIndex(user => user.NormalizedEmail)
                .HasDatabaseName("EmailIndex")
                .IsUnique();
        });

        builder.Entity<AppRole>().HasData(
            CreateRole(UserRoleNames.Client, Guid.Parse("f4c27c72-85bf-4c0d-b4e9-b333dd1be021")),
            CreateRole(UserRoleNames.Barber, Guid.Parse("ca542f8a-5d1f-4434-b2b9-7ab86e479723")),
            CreateRole(UserRoleNames.Admin, Guid.Parse("016fc68a-89a6-4716-82fc-a51b142a5fc1")));

        builder.Entity<ServiceEntity>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Category).HasMaxLength(32).IsRequired();
            entity.Property(item => item.Price).HasPrecision(10, 2);
            entity.Property(item => item.Description).HasMaxLength(1000);
            entity.Property(item => item.IconName).HasMaxLength(64);
        });

        builder.Entity<BarberEntity>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Role).HasMaxLength(120);
            entity.Property(item => item.Experience).HasMaxLength(120);
            entity.Property(item => item.Specialty).HasMaxLength(200);
            entity.Property(item => item.Avatar).HasMaxLength(500);
            entity.HasIndex(item => item.UserId);
        });

        builder.Entity<AppointmentEntity>(entity =>
        {
            entity.Property(item => item.ClientName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.ClientPhone).HasMaxLength(32);
            entity.Property(item => item.ClientEmail).HasMaxLength(256);
            entity.Property(item => item.ServiceName).HasMaxLength(120);
            entity.Property(item => item.BarberName).HasMaxLength(120);
            entity.Property(item => item.Price).HasPrecision(10, 2);
            entity.Property(item => item.Status).HasMaxLength(16).IsRequired();
            entity.HasIndex(item => new { item.BarberId, item.Date });
            entity.HasIndex(item => item.ClientUserId);
        });

        builder.Entity<ClientRecordEntity>(entity =>
        {
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(32);
            entity.Property(item => item.Email).HasMaxLength(256).IsRequired();
            entity.Property(item => item.Notes).HasMaxLength(1000);
            entity.HasIndex(item => item.Email).IsUnique();
        });

        builder.Entity<SalonSettingsEntity>(entity =>
        {
            entity.Property(item => item.Id).ValueGeneratedNever();
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Tagline).HasMaxLength(300);
            entity.Property(item => item.Address).HasMaxLength(300);
            entity.Property(item => item.Phone).HasMaxLength(32);
            entity.Property(item => item.Whatsapp).HasMaxLength(32);
            entity.Property(item => item.OpeningHours).HasMaxLength(300);
            entity.Property(item => item.Instagram).HasMaxLength(100);
        });

        builder.Entity<RefreshTokenEntity>(entity =>
        {
            entity.HasKey(token => token.Id);
            entity.Property(token => token.TokenHash).HasMaxLength(64).IsRequired();
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasIndex(token => new { token.UserId, token.RevokedAtUtc });
            entity.HasOne(token => token.User)
                .WithMany()
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static AppRole CreateRole(string name, Guid id) =>
        new()
        {
            Id = id,
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = id.ToString()
        };
}

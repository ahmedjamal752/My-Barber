using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyBarber.Core.Auth;

namespace MyBarber.Infrastructure.Auth;

/// <summary>Stores Identity accounts, roles, and role assignments in MySQL.</summary>
public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options)
    : IdentityDbContext<AppUser, AppRole, Guid>(
        options ?? throw new ArgumentNullException(nameof(options)))
{
    /// <summary>Gets refresh-token records.</summary>
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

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

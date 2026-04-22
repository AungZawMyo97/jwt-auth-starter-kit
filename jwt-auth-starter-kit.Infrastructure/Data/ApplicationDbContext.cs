namespace jwt_auth_starter_kit.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using jwt_auth_starter_kit.Domain.Entities;

/// <summary>
/// Application database context using Entity Framework Core.
/// Defines database model configuration and manages database operations.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Users table in the database.
    /// </summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>
    /// Refresh tokens table in the database.
    /// </summary>
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    /// <summary>
    /// Roles table in the database.
    /// </summary>
    public DbSet<Role> Roles { get; set; } = null!;

    /// <summary>
    /// User-role join table in the database.
    /// </summary>
    public DbSet<UserRole> UserRoles { get; set; } = null!;

    /// <summary>
    /// Override OnModelCreating to configure entity relationships and constraints.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        var userEntity = modelBuilder.Entity<User>();

        // Configure key
        userEntity.HasKey(u => u.Id);

        // Configure properties
        userEntity.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(256);

        userEntity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        userEntity.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(512);

        userEntity.Property(u => u.FullName)
            .HasMaxLength(256);

        userEntity.Property(u => u.PhoneNumber)
            .HasMaxLength(20);

        userEntity.Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        userEntity.Property(u => u.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Configure indexes for better query performance
        userEntity.HasIndex(u => u.Username)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Users_Username_Unique");

        userEntity.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Users_Email_Unique");

        userEntity.HasIndex(u => u.IsDeleted)
            .HasDatabaseName("IX_Users_IsDeleted");

        userEntity.HasIndex(u => u.CreatedAt)
            .HasDatabaseName("IX_Users_CreatedAt");

        // Configure global query filter for soft delete
        userEntity.HasQueryFilter(u => !u.IsDeleted);

        // Configure Role entity
        var roleEntity = modelBuilder.Entity<Role>();

        roleEntity.HasKey(r => r.Id);

        roleEntity.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        roleEntity.Property(r => r.Description)
            .HasMaxLength(256);

        roleEntity.Property(r => r.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        roleEntity.Property(r => r.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        roleEntity.HasIndex(r => r.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Roles_Name_Unique");

        roleEntity.HasQueryFilter(r => !r.IsDeleted);

        roleEntity.HasData(
            new Role
            {
                Id = 1,
                Name = "Admin",
                Description = "Administrative role with elevated access.",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 4, 22, 0, 0, 0, DateTimeKind.Utc)
            },
            new Role
            {
                Id = 2,
                Name = "User",
                Description = "Default application role for standard users.",
                IsDeleted = false,
                CreatedAt = new DateTime(2026, 4, 22, 0, 0, 0, DateTimeKind.Utc)
            });

        // Configure UserRole join entity
        var userRoleEntity = modelBuilder.Entity<UserRole>();

        userRoleEntity.HasKey(userRole => new { userRole.UserId, userRole.RoleId });

        userRoleEntity.HasOne(userRole => userRole.User)
            .WithMany(user => user.UserRoles)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        userRoleEntity.HasOne(userRole => userRole.Role)
            .WithMany(role => role.UserRoles)
            .HasForeignKey(userRole => userRole.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        userRoleEntity.HasIndex(userRole => userRole.RoleId)
            .HasDatabaseName("IX_UserRoles_RoleId");

        // Configure RefreshToken entity
        var refreshTokenEntity = modelBuilder.Entity<RefreshToken>();

        refreshTokenEntity.HasKey(rt => rt.Id);

        refreshTokenEntity.Property(rt => rt.Token)
            .IsRequired()
            .HasMaxLength(256);

        refreshTokenEntity.Property(rt => rt.JwtId)
            .IsRequired()
            .HasMaxLength(256);

        refreshTokenEntity.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        refreshTokenEntity.HasIndex(rt => rt.Token)
            .IsUnique()
            .HasDatabaseName("IX_RefreshTokens_Token");
    }

    /// <summary>
    /// Override SaveChangesAsync to handle audit fields.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries();

        foreach (var entry in entries)
        {
            var entity = entry.Entity;

            // Set UpdatedAt for modified entities
            if (entry.State == EntityState.Modified)
            {
                if (entity is Domain.Base.BaseEntity baseEntity)
                {
                    baseEntity.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}


using Microsoft.EntityFrameworkCore;
using PAHub.Domain.Entities;

namespace PAHub.Infrastructure.Persistence;

public class PAHubDbContext : DbContext
{
    public PAHubDbContext(
        DbContextOptions<PAHubDbContext> options)
        : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>(entity =>
        {
            // Map C# AdminUser entity to SQL Server dbo.Admin
            entity.ToTable("Admin", "dbo");

            // Primary Key
            entity.HasKey(x => x.AdminId);

            entity.Property(x => x.AdminId)
                .ValueGeneratedOnAdd();

            // Login ID
            entity.Property(x => x.LoginId)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.LoginId)
                .IsUnique();

            // Member ID
            entity.Property(x => x.MemberId)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.MemberId)
                .IsUnique();

            // Username
            entity.Property(x => x.Username)
                .HasMaxLength(100)
                .IsRequired();

            // Email
            entity.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Email)
                .IsUnique();

            // Password
            entity.Property(x => x.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            // Role
            entity.Property(x => x.Role)
                .HasMaxLength(50);

            // Account status
            entity.Property(x => x.IsActive)
                .IsRequired();

            // Login security
            entity.Property(x => x.FailedLoginAttempts)
                .IsRequired();

            entity.Property(x => x.LockoutUntil);

            entity.Property(x => x.AccessTokenVersion)
                .IsRequired();

            // Refresh token
            entity.Property(x => x.RefreshTokenHash)
                .HasMaxLength(500);

            entity.Property(x => x.RefreshTokenExpiry);

            // OTP details
            entity.Property(x => x.OtpHash)
                .HasMaxLength(500);

            entity.Property(x => x.OtpExpiry);

            // OTP resend limit
            entity.Property(x => x.OtpRequestCount)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.OtpBlockedUntil);

            // OTP verification limit
            entity.Property(x => x.OtpFailedAttempts)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.OtpVerificationBlocked)
                .HasDefaultValue(false)
                .IsRequired();

            // Password reset
            entity.Property(x => x.ResetTokenHash)
                .HasMaxLength(500);

            entity.Property(x => x.ResetTokenExpiry);

            // Timestamps
            entity.Property(x => x.LastLoginAt);

            entity.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            entity.Property(x => x.UpdatedAt);
        });
    }
}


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

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Username)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.Property(x => x.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.IsActive)
                .IsRequired();

            entity.Property(x => x.FailedLoginAttempts)
                .IsRequired();

            entity.Property(x => x.AccessTokenVersion)
                .IsRequired();

            // Refresh token
            entity.Property(x => x.RefreshTokenHash)
                .HasMaxLength(500);

            entity.Property(x => x.RefreshTokenExpiry);

            // OTP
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
            entity.Property(x => x.LockoutUntil);

            entity.Property(x => x.LastLoginAt);

            entity.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            entity.Property(x => x.UpdatedAt);
        });
    }
}

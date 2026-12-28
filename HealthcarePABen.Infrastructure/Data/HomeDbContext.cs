
using HomeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeService.Infrastructure.Data;

public class HomeDbContext : DbContext
{
    public HomeDbContext(DbContextOptions<HomeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("Admin", "dbo");

            entity.HasKey(a => a.AdminId);

            entity.HasIndex(a => a.MemberId)
                .IsUnique();

            entity.Property(a => a.MemberId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.Username)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.RoleName)
                .HasMaxLength(100);
        });
    }
}

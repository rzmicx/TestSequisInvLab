using Microsoft.EntityFrameworkCore;
using Sequis.Domain.Entities;
namespace Sequis.Infrastructure.Persistence;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
 public DbSet<InsuranceApplication> Applications => Set<InsuranceApplication>();
 public DbSet<ApplicationImage> Images => Set<ApplicationImage>();
 public DbSet<AppUser> Users => Set<AppUser>();
 public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  b.Entity<AppUser>().HasIndex(x=>x.Username).IsUnique();
  b.Entity<AppUser>().Property(x=>x.Username).HasMaxLength(50);
  b.Entity<InsuranceApplication>().HasIndex(x=>x.ApplicationNumber).IsUnique();
  b.Entity<InsuranceApplication>().Property(x=>x.Premium).HasPrecision(18,2);
  b.Entity<InsuranceApplication>().Property(x=>x.Status).HasConversion<string>().HasMaxLength(20);
  b.Entity<InsuranceApplication>().HasMany(x=>x.Images).WithOne(x=>x.Application).HasForeignKey(x=>x.ApplicationId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<ApplicationImage>().Property(x=>x.ImageData).HasColumnType("bytea");
  b.Entity<RefreshToken>().HasIndex(x=>x.TokenHash).IsUnique();
  b.Entity<AppUser>().HasMany(x=>x.RefreshTokens).WithOne(x=>x.User).HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
 }
}

using Microsoft.EntityFrameworkCore;
using GymManagement.API.Models;

namespace GymManagement.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Visit> Visits => Set<Visit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client configuration
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            
            entity.HasMany(e => e.Memberships)
                  .WithOne(m => m.Client)
                  .HasForeignKey(m => m.ClientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Membership configuration
        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            
            entity.HasMany(e => e.Visits)
                  .WithOne(v => v.Membership)
                  .HasForeignKey(v => v.MembershipId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Visit configuration
        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Trainer).HasMaxLength(200);
            entity.Property(e => e.UserId).HasMaxLength(100);
        });
    }
}

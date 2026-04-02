using APPG.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace APPG.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<ProfessionalProfile> ProfessionalProfiles { get; set; } = null!;
    public DbSet<ServiceCategory> ServiceCategories { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User email unique
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        // Enum to string conversion for User Role
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();

        // 1:1 User -> ProfessionalProfile (User is Principal, Profile is Dependent)
        modelBuilder.Entity<ProfessionalProfile>()
            .HasOne(p => p.User)
            .WithOne(u => u.ProfessionalProfile)
            .HasForeignKey<ProfessionalProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // N:N ProfessionalProfile <-> ServiceCategory
        modelBuilder.Entity<ProfessionalProfile>()
            .HasMany(p => p.Categories)
            .WithMany(c => c.Professionals)
            .UsingEntity(j => j.ToTable("ProfessionalServiceCategories"));

        // Booking Status Enum to String Configuration
        modelBuilder.Entity<Booking>()
            .Property(b => b.Status)
            .HasConversion<string>();
        
        // Relationships for Booking
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Client)
            .WithMany()
            .HasForeignKey(b => b.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Professional)
            .WithMany()
            .HasForeignKey(b => b.ProfessionalId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationships for Review
        // 1 Review per Booking uniquely enforced
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Booking)
            .WithOne(b => b.Review)
            .HasForeignKey<Review>(r => r.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Client)
            .WithMany()
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Review>()
            .HasOne(r => r.ProfessionalProfile)
            .WithMany() // ProfessionalProfile has many reviews conceptually, though not explicitly exposed in entity
            .HasForeignKey(r => r.ProfessionalId)
            .HasPrincipalKey(p => p.UserId) // Links the ProfessionalId of review directly to the UserId in ProfessionalProfile
            .OnDelete(DeleteBehavior.Restrict);
    }
}

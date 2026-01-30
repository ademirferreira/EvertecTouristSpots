using EvertecTouristSpots.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace EvertecTouristSpots.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<TouristSpot> TouristSpots => Set<TouristSpot>();

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TouristSpot>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Location)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.City)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.State)
                .IsRequired()
                .HasMaxLength(2)
                .IsFixedLength();
        });
    }
}

using Microsoft.EntityFrameworkCore;
using ShipmentApi.Domain.Entities;

namespace ShipmentApi.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<Shipment> Shipments => Set<Shipment>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    var shipment = modelBuilder.Entity<Shipment>();

    shipment.HasKey(x => x.Id);

    shipment.Property(x => x.TrackingNumber)
        .IsRequired()
        .HasMaxLength(64);

    shipment.HasIndex(x => x.TrackingNumber)
        .IsUnique();

    shipment.Property(x => x.RecipientName)
        .IsRequired()
        .HasMaxLength(200);

    shipment.Property(x => x.DestinationAddress)
        .IsRequired()
        .HasMaxLength(500);

    shipment.Property(x => x.CreatedAtUtc).IsRequired();
    shipment.Property(x => x.UpdatedAtUtc).IsRequired();
  }
}

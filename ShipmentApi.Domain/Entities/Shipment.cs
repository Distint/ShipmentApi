using ShipmentApi.Domain.Enums;

namespace ShipmentApi.Domain.Entities;

public sealed class Shipment
{
  public Guid Id { get; set; } = Guid.NewGuid();

  //Cannot have a shipment without a tracking number
  public string TrackingNumber { get; set; } = string.Empty;

  public string RecipientName { get; set; } = string.Empty;
  public string DestinationAddress { get; set; } = string.Empty;

  public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;

  public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}


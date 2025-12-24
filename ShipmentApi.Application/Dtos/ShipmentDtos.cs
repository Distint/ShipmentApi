using System.ComponentModel.DataAnnotations;
using ShipmentApi.Domain.Enums;

namespace ShipmentApi.Application.Dtos;

//DTO used when creating a new shipment.
//Validation attributes describe what the API accepts and are enforced automatically at the controller level.
public sealed class ShipmentCreateDto
{
  [Required]
  [StringLength(64, MinimumLength = 3)]
  //Restricts format early to prevent invalid identifiers from entering the system.
  [RegularExpression(@"^[0-9-]+$",
    ErrorMessage = "Tracking number may only contain digits and hyphens.")]
  public string TrackingNumber { get; set; } = string.Empty;

  [Required]
  [MinLength(1)]
  [StringLength(200)]
  //Name validation is intentionally conservative to avoid unsafe or malformed input.
  [RegularExpression(@"^[A-Za-z\s'-]+$",
    ErrorMessage = "Name may only contain letters, spaces, hyphens, and apostrophes.")]
  public string RecipientName { get; set; } = string.Empty;

  [Required]
  [MinLength(1)]
  [StringLength(500)]
  //Allows common address characters while blocking unexpected symbols.
  [RegularExpression(@"^[A-Za-z0-9\s.,#'-]+$",
    ErrorMessage = "Address contains invalid characters.")]
  public string DestinationAddress { get; set; } = string.Empty;
}

//DTO used for updates, includes all mutable fields.
public sealed class ShipmentUpdateDto
{
  [Required]
  [StringLength(64, MinimumLength = 3)]
  public string TrackingNumber { get; set; } = string.Empty;

  [Required]
  [StringLength(200)]
  public string RecipientName { get; set; } = string.Empty;

  [Required]
  [StringLength(500)]
  public string DestinationAddress { get; set; } = string.Empty;

  //Enum validation ensures only defined domain states are accepted.
  [Required]
  [EnumDataType(typeof(ShipmentStatus),
    ErrorMessage = "Invalid shipment status.")]
  public ShipmentStatus Status { get; set; }
}

//Read only projection returned to users.
public sealed record ShipmentReadDto(
    Guid Id,
    string TrackingNumber,
    string RecipientName,
    string DestinationAddress,
    ShipmentStatus Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

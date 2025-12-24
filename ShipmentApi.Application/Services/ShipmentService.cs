using ShipmentApi.Application.Common;
using ShipmentApi.Application.Dtos;
using ShipmentApi.Application.Interfaces;
using ShipmentApi.Domain.Entities;
using ShipmentApi.Domain.Enums;

namespace ShipmentApi.Application.Services;

public sealed class ShipmentService : IShipmentService
{
  private readonly IShipmentRepository _repo;

  public ShipmentService(IShipmentRepository repo)
  {
    _repo = repo;
  }

  //READ (paged)
  public async Task<PagedResult<ShipmentReadDto>> GetPagedAsync(
      int pageNumber,
      int pageSize,
      string? search,
      CancellationToken ct)
  {
    if (pageNumber < 1) pageNumber = 1;
    if (pageSize < 1) pageSize = 25;

    var (items, total) = await _repo.GetPagedAsync(pageNumber, pageSize, search, ct);

    return new PagedResult<ShipmentReadDto>(
        items,
        pageNumber,
        pageSize,
        total);
  }

  //READ (by id)
  public async Task<ShipmentReadDto?> GetByIdAsync(Guid id, CancellationToken ct)
  {
    var entity = await _repo.GetByIdAsync(id, ct);
    return entity is null ? null : Map(entity);
  }

  //CREATE
  public async Task<ShipmentReadDto> CreateAsync(ShipmentCreateDto dto, CancellationToken ct)
  {
    var trackingNumber = dto.TrackingNumber.Trim();

    //Tracking number must be unique
    var exists = await _repo.ExistsByTrackingNumberAsync(trackingNumber, excludeId: null, ct);
    if (exists)
      throw new InvalidOperationException("A shipment with this tracking number already exists.");

    var now = DateTime.UtcNow;

    var entity = new Shipment
    {
      Id = Guid.NewGuid(),
      TrackingNumber = trackingNumber,
      RecipientName = dto.RecipientName.Trim(),
      DestinationAddress = dto.DestinationAddress.Trim(),
      Status = ShipmentStatus.Pending,
      CreatedAtUtc = now,
      UpdatedAtUtc = now
    };

    await _repo.AddAsync(entity, ct);
    await _repo.SaveChangesAsync(ct);

    return Map(entity);
  }

  //UPDATE
  public async Task<ShipmentReadDto?> UpdateAsync(Guid id, ShipmentUpdateDto dto, CancellationToken ct)
  {
    var entity = await _repo.GetByIdAsync(id, ct);
    if (entity is null) return null;

    static string Clean(string value, string fieldName)
    {
      var trimmed = value?.Trim() ?? string.Empty;

      if (string.IsNullOrWhiteSpace(trimmed))
        throw new ArgumentException($"{fieldName} is required.");

      if (string.Equals(trimmed, "string", StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException($"{fieldName} cannot be the placeholder value \"string\".");

      return trimmed;
    }

    var newTrackingNumber = Clean(dto.TrackingNumber, nameof(dto.TrackingNumber));
    var newRecipientName = Clean(dto.RecipientName, nameof(dto.RecipientName));
    var newDestinationAddress = Clean(dto.DestinationAddress, nameof(dto.DestinationAddress));
    var newStatus = dto.Status;

    //Require at least one field to differ
    var changed =
        !string.Equals(entity.TrackingNumber, newTrackingNumber, StringComparison.Ordinal) ||
        !string.Equals(entity.RecipientName, newRecipientName, StringComparison.Ordinal) ||
        !string.Equals(entity.DestinationAddress, newDestinationAddress, StringComparison.Ordinal) ||
        entity.Status != newStatus;

    if (!changed)
      throw new ArgumentException("No changes detected. Update at least one field before submitting.");

    //Enforce uniqueness when updating
    var exists = await _repo.ExistsByTrackingNumberAsync(newTrackingNumber, excludeId: id, ct);
    if (exists)
      throw new InvalidOperationException("A shipment with this tracking number already exists.");

    //Apply updates
    entity.TrackingNumber = newTrackingNumber;
    entity.RecipientName = newRecipientName;
    entity.DestinationAddress = newDestinationAddress;
    entity.Status = newStatus;
    entity.UpdatedAtUtc = DateTime.UtcNow;

    await _repo.UpdateAsync(entity, ct);
    await _repo.SaveChangesAsync(ct);

    return Map(entity);
  }

  //DELETE
  public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
  {
    var entity = await _repo.GetByIdAsync(id, ct);
    if (entity is null) return false;

    await _repo.DeleteAsync(entity, ct);
    await _repo.SaveChangesAsync(ct);

    return true;
  }

  //ENTITY → DTO mapping (used only for single-entity reads/writes)
  private static ShipmentReadDto Map(Shipment s) =>
      new(
          s.Id,
          s.TrackingNumber,
          s.RecipientName,
          s.DestinationAddress,
          s.Status,
          s.CreatedAtUtc,
          s.UpdatedAtUtc
      );
}

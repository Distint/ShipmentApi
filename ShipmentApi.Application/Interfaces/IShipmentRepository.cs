using ShipmentApi.Domain.Entities;
using ShipmentApi.Application.Dtos;

namespace ShipmentApi.Application.Interfaces;

public interface IShipmentRepository
{
  Task<Shipment?> GetByIdAsync(Guid id, CancellationToken ct);
  Task<bool> ExistsByTrackingNumberAsync(string trackingNumber, Guid? excludeId, CancellationToken ct);
  Task<(IReadOnlyList<ShipmentReadDto> Items, int TotalCount)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    CancellationToken ct);


  Task AddAsync(Shipment shipment, CancellationToken ct);
  Task UpdateAsync(Shipment shipment, CancellationToken ct);
  Task DeleteAsync(Shipment shipment, CancellationToken ct);
  Task SaveChangesAsync(CancellationToken ct);
}

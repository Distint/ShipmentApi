using ShipmentApi.Application.Common;
using ShipmentApi.Application.Dtos;

namespace ShipmentApi.Application.Interfaces;

public interface IShipmentService
{
  Task<ShipmentReadDto?> GetByIdAsync(Guid id, CancellationToken ct);
  Task<PagedResult<ShipmentReadDto>> GetPagedAsync(int pageNumber, int pageSize, string? search, CancellationToken ct);
  Task<ShipmentReadDto> CreateAsync(ShipmentCreateDto dto, CancellationToken ct);
  Task<ShipmentReadDto?> UpdateAsync(Guid id, ShipmentUpdateDto dto, CancellationToken ct);
  Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}

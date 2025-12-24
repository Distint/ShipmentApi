using Microsoft.EntityFrameworkCore;
using ShipmentApi.Application.Dtos;
using ShipmentApi.Application.Interfaces;
using ShipmentApi.Domain.Entities;
using ShipmentApi.Infrastructure.Data;

namespace ShipmentApi.Infrastructure.Repositories;

//EF Core-backed repository for Shipment persistence and queries.
public sealed class ShipmentRepository : IShipmentRepository
{
  private readonly AppDbContext _db;

  public ShipmentRepository(AppDbContext db) => _db = db;

  public Task<Shipment?> GetByIdAsync(Guid id, CancellationToken ct) =>
      //Read-only query: avoid tracking overhead and accidental state changes.
      _db.Shipments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

  public Task<bool> ExistsByTrackingNumberAsync(string trackingNumber, Guid? excludeId, CancellationToken ct)
  {
    var query = _db.Shipments.AsNoTracking().Where(x => x.TrackingNumber == trackingNumber);

    //Used by update flows to ignore the current record while checking uniqueness.
    if (excludeId.HasValue) query = query.Where(x => x.Id != excludeId.Value);

    return query.AnyAsync(ct);
  }

  public async Task<(IReadOnlyList<ShipmentReadDto> Items, int TotalCount)> GetPagedAsync(
      int pageNumber,
      int pageSize,
      string? search,
      CancellationToken ct)
  {
    //Defensive defaults to keep pagination stable even if upstream validation changes.
    if (pageNumber < 1) pageNumber = 1;
    if (pageSize < 1) pageSize = 25;

    var baseQuery = _db.Shipments.AsNoTracking().AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
      var s = search.Trim();

      //Simple multi-field search for list views; keep it database-side for performance.
      baseQuery = baseQuery.Where(x =>
          x.TrackingNumber.Contains(s) ||
          x.RecipientName.Contains(s) ||
          x.DestinationAddress.Contains(s));
    }

    var total = await baseQuery.CountAsync(ct);

    //Project directly to a read DTO to fetch only what the list endpoint needs.
    var items = await baseQuery
        .OrderByDescending(x => x.CreatedAtUtc)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .Select(x => new ShipmentReadDto(
            x.Id,
            x.TrackingNumber,
            x.RecipientName,
            x.DestinationAddress,
            x.Status,
            x.CreatedAtUtc,
            x.UpdatedAtUtc
        ))
        .ToListAsync(ct);

    return (items, total);
  }

  public async Task AddAsync(Shipment shipment, CancellationToken ct) =>
      await _db.Shipments.AddAsync(shipment, ct);

  public Task UpdateAsync(Shipment shipment, CancellationToken ct)
  {
    //Mark entity as modified; actual persistence happens on SaveChangesAsync.
    _db.Shipments.Update(shipment);
    return Task.CompletedTask;
  }

  public Task DeleteAsync(Shipment shipment, CancellationToken ct)
  {
    _db.Shipments.Remove(shipment);
    return Task.CompletedTask;
  }

  public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}

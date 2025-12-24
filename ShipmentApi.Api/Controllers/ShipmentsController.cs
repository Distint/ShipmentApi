using Microsoft.AspNetCore.Mvc;
using ShipmentApi.Application.Dtos;
using ShipmentApi.Application.Interfaces;
using ShipmentApi.Api.Swagger;
using Swashbuckle.AspNetCore.Filters;
using Microsoft.AspNetCore.RateLimiting;


namespace ShipmentApi.Api.Controllers;

//API controller for Shipment resources.
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("default")]
public sealed class ShipmentsController : ControllerBase
{
  private readonly IShipmentService _service;

  //Constructor injection keeps this controller testable and avoids static/service-locator patterns.
  public ShipmentsController(IShipmentService service) => _service = service;

  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> GetPaged(
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 25,
     [FromQuery] string? search = null,
     CancellationToken ct = default)
  {
    const int MaxPageSize = 100;

    if (pageNumber < 1)
      return BadRequest(new { message = "pageNumber must be >= 1." });

    if (pageSize < 1 || pageSize > MaxPageSize)
      return BadRequest(new { message = $"pageSize must be between 1 and {MaxPageSize}." });

    var result = await _service.GetPagedAsync(pageNumber, pageSize, search, ct);
    return Ok(result);
  }

  [HttpGet("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
  {
    var shipment = await _service.GetByIdAsync(id, ct);

    //404 is the appropriate REST response when a resource doesn't exist.
    return shipment is null ? NotFound() : Ok(shipment);
  }

  [HttpPost]
  //Swagger example helps understand request shape.
  [SwaggerRequestExample(typeof(ShipmentCreateDto), typeof(ShipmentCreateDtoExample))]
  [ProducesResponseType(StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status409Conflict)]
  public async Task<IActionResult> Create([FromBody] ShipmentCreateDto dto, CancellationToken ct)
  {
    var created = await _service.CreateAsync(dto, ct);

    //Returns 201 + Location header pointing to the resource endpoint.
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
  }

  [HttpPut("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status409Conflict)]
  public async Task<IActionResult> Update(Guid id, [FromBody] ShipmentUpdateDto dto, CancellationToken ct)
  {
    var updated = await _service.UpdateAsync(id, dto, ct);

    //Service returns null when the resource doesn't exist (controller maps that to 404).
    return updated is null ? NotFound() : Ok(updated);
  }

  [HttpDelete("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    var deleted = await _service.DeleteAsync(id, ct);

    //DELETE commonly returns 204 on success; if the resource doesn't exist, return 404.
    return deleted ? NoContent() : NotFound();
  }
}

using Swashbuckle.AspNetCore.Filters;
using ShipmentApi.Application.Dtos;

namespace ShipmentApi.Api.Swagger;

public sealed class ShipmentCreateDtoExample : IExamplesProvider<ShipmentCreateDto>
{
  public ShipmentCreateDto GetExamples() => new()
  {
    TrackingNumber = "123456-789012",
    RecipientName = "Paul Atreides",
    DestinationAddress = "123 Main St, Pittsburgh, PA 15213"
  };
}

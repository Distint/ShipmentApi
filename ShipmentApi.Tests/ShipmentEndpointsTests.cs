using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;


namespace ShipmentApi.Tests;

//End-to-end HTTP tests against the in-memory test server.
public sealed class ShipmentEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
  private readonly HttpClient _client;

  public ShipmentEndpointsTests(WebApplicationFactory<Program> factory)
  {
    //Creates an HttpClient wired to the TestServer.
    _client = factory.CreateClient();
  }

  [Fact]
  public async Task Post_Shipment_Returns201_AndBodyHasId()
  {
    //Use a randomized tracking number to avoid collisions across repeated test runs.
    var payload = new
    {
      trackingNumber = "123456-" + Random.Shared.Next(100000, 999999),
      recipientName = "Test Recipient",
      destinationAddress = "123 Fake St Pittsburgh, PA 15235"
    };

    var response = await _client.PostAsJsonAsync("/api/Shipments", payload);

    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

    var body = await response.Content.ReadFromJsonAsync<ShipmentReadDtoTest>();
    Assert.NotNull(body);
    Assert.NotEqual(Guid.Empty, body!.Id);
    Assert.Equal(payload.trackingNumber, body.TrackingNumber);
  }

  [Fact]
  public async Task Post_DuplicateTrackingNumber_ReturnsConflict()
  {
    var tracking = "999999-" + Random.Shared.Next(100000, 999999);

    var payload1 = new
    {
      trackingNumber = tracking,
      recipientName = "First",
      destinationAddress = "Address 1"
    };

    var payload2 = new
    {
      trackingNumber = tracking,
      recipientName = "Second",
      destinationAddress = "Address 2"
    };

    var first = await _client.PostAsJsonAsync("/api/Shipments", payload1);
    Assert.Equal(HttpStatusCode.Created, first.StatusCode);

    var second = await _client.PostAsJsonAsync("/api/Shipments", payload2);

    //Duplicate keys should map to a stable, intentional API response.
    Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
  }

  [Fact]
  public async Task Get_Paged_ReturnsItemsAndTotalCount()
  {
    //Seed data through the public API to keep the test behavior realistic.
    for (var i = 0; i < 2; i++)
    {
      var payload = new
      {
        trackingNumber = "555555-" + Random.Shared.Next(100000, 999999),
        recipientName = "Paged Recipient",
        destinationAddress = "Paged Address"
      };

      var create = await _client.PostAsJsonAsync("/api/Shipments", payload);
      Assert.Equal(HttpStatusCode.Created, create.StatusCode);
    }

    var response = await _client.GetAsync("/api/Shipments?pageNumber=1&pageSize=25");
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var body = await response.Content.ReadFromJsonAsync<PagedResultTest<ShipmentReadDtoTest>>();
    Assert.NotNull(body);

    Assert.True(body!.TotalCount >= 2);
    Assert.True(body.Items.Count >= 2);
  }

  //Minimal DTOs for test deserialization to keep tests decoupled from application-layer types.
  private sealed class ShipmentReadDtoTest
  {
    public Guid Id { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string DestinationAddress { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
  }

  private sealed class PagedResultTest<T>
  {
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
  }
}

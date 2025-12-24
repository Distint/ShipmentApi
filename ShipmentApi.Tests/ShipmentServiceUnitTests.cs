using FluentAssertions;
using Moq;
using ShipmentApi.Application.Dtos;
using ShipmentApi.Application.Interfaces;
using ShipmentApi.Application.Services;
using ShipmentApi.Domain.Entities;
using ShipmentApi.Domain.Enums;


namespace ShipmentApi.Tests;

public sealed class ShipmentServiceUnitTests
{
  [Fact]
  public async Task CreateAsync_WhenTrackingNumberExists_ThrowsInvalidOperationException_AndDoesNotPersist()
  {
    //Arrange
    var repo = new Mock<IShipmentRepository>(MockBehavior.Strict);

    repo.Setup(r => r.ExistsByTrackingNumberAsync("123-456", null, It.IsAny<CancellationToken>()))
        .ReturnsAsync(true);

    var sut = new ShipmentService(repo.Object);

    var dto = new ShipmentCreateDto
    {
      TrackingNumber = "123-456",
      RecipientName = "Test Recipient",
      DestinationAddress = "123 Main St"
    };

    //Act
    var act = () => sut.CreateAsync(dto, CancellationToken.None);

    //Assert
    await act.Should()
      .ThrowAsync<InvalidOperationException>()
      .WithMessage("A shipment with this tracking number already exists.");

    repo.Verify(r => r.AddAsync(It.IsAny<Shipment>(), It.IsAny<CancellationToken>()), Times.Never);
    repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

    repo.VerifyAll();
  }

  [Fact]
  public async Task UpdateAsync_WhenNoFieldsChange_ThrowsArgumentException_AndDoesNotPersist()
  {
    //Arrange
    var id = Guid.NewGuid();
    var existing = new Shipment
    {
      Id = id,
      TrackingNumber = "111-222",
      RecipientName = "Jane Doe",
      DestinationAddress = "500 Fifth Ave",
      Status = ShipmentStatus.Pending,
      CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
      UpdatedAtUtc = DateTime.UtcNow.AddDays(-1),
    };

    var repo = new Mock<IShipmentRepository>(MockBehavior.Strict);

    repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
        .ReturnsAsync(existing);

    var sut = new ShipmentService(repo.Object);

    var dto = new ShipmentUpdateDto
    {
      //Same values as entity should trigger "no changes detected"
      TrackingNumber = "111-222",
      RecipientName = "Jane Doe",
      DestinationAddress = "500 Fifth Ave",
      Status = ShipmentStatus.Pending
    };

    //Act
    var act = () => sut.UpdateAsync(id, dto, CancellationToken.None);

    //Assert
    await act.Should()
      .ThrowAsync<ArgumentException>()
      .WithMessage("No changes detected. Update at least one field before submitting.");

    repo.Verify(r => r.ExistsByTrackingNumberAsync(It.IsAny<string>(), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()), Times.Never);
    repo.Verify(r => r.UpdateAsync(It.IsAny<Shipment>(), It.IsAny<CancellationToken>()), Times.Never);
    repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

    repo.VerifyAll();
  }
}

using Moq;
using Xunit;
using FluentAssertions;
using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;

namespace CooperativeProcurement.Tests.Services;

/// <summary>
/// Тесты для <see cref="PurchaseOrderService"/>.
/// </summary>
public class PurchaseOrderServiceTests
{
    private readonly Mock<IPurchaseOrderRepository> _repositoryMock;
    private readonly PurchaseOrderService _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="PurchaseOrderServiceTests"/> class.
    /// </summary>
    public PurchaseOrderServiceTests()
    {
        this._repositoryMock = new Mock<IPurchaseOrderRepository>();
        this._service = new PurchaseOrderService(this._repositoryMock.Object);
    }

    /// <summary>
    /// Тест: создание заказа с валидными данными должно вернуть созданный заказ.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_ValidData_ReturnsCreatedOrder()
    {
        // Arrange
        var supplierName = "ООО Ромашка";
        var items = new List<OrderItem>
        {
            new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m },
            new() { Name = "Хлеб", Quantity = 20, UnitPrice = 45.00m }
        };

        var expectedOrder = new PurchaseOrder
        {
            SupplierName = supplierName,
            Items = items,
            Status = OrderStatus.Draft,
        };

        this._repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<PurchaseOrder>()))
            .ReturnsAsync(expectedOrder);

        // Act
        var result = await this._service.CreateOrderAsync(supplierName, items);

        // Assert
        result.Should().NotBeNull();
        result.SupplierName.Should().Be(supplierName);
        result.Items.Should().HaveCount(2);
        result.Status.Should().Be(OrderStatus.Draft);

        this._repositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<PurchaseOrder>()),
            Times.Once);
    }

    /// <summary>
    /// Тест: создание заказа с пустым именем поставщика должно выбросить ArgumentException.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task CreateOrderAsync_EmptySupplierName_ThrowsArgumentException(string? supplierName)
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new() { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m }
        };

        // Act
        Func<Task> act = async () => await this._service.CreateOrderAsync(supplierName!, items);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*поставщика*");

        this._repositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<PurchaseOrder>()),
            Times.Never);
    }
}

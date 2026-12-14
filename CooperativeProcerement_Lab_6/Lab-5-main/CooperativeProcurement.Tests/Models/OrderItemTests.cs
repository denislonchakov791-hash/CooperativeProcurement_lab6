using Xunit;
using FluentAssertions;
using CooperativeProcurement.Core.Models;

namespace CooperativeProcurement.Tests.Models;

/// <summary>
/// Тесты для <see cref="OrderItem"/>.
/// </summary>
public class OrderItemTests
{
    /// <summary>
    /// Тест: свойства позиции заказа устанавливаются корректно.
    /// </summary>
    [Fact]
    public void OrderItem_Properties_SetCorrectly()
    {
        // Arrange & Act
        var item = new OrderItem { Name = "Молоко", Quantity = 10, UnitPrice = 85.50m };

        // Assert
        item.Name.Should().Be("Молоко");
        item.Quantity.Should().Be(10);
        item.UnitPrice.Should().Be(85.50m);
    }

    /// <summary>
    /// Тест: позиция с нулевым количеством допустима моделью.
    /// </summary>
    [Fact]
    public void OrderItem_ZeroQuantity_Allowed()
    {
        // Arrange & Act
        var item = new OrderItem { Name = "Хлеб", Quantity = 0, UnitPrice = 45.00m };

        // Assert
        item.Quantity.Should().Be(0);
    }
}


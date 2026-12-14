namespace CooperativeProcurement.Core.Models;

/// <summary>
/// Позиция заказа (товар).
/// </summary>
public class OrderItem
{
    /// <summary>Gets or sets the product name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public int Quantity { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }
}

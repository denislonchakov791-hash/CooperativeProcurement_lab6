using System;
using System.Collections.Generic;
using System.Linq;

namespace CooperativeProcurement.Core.Models
{
    /// <summary>
    /// Заказ на закупку.
    /// </summary>
    public class PurchaseOrder
    {
        /// <summary>Gets or sets the order identifier.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Gets or sets the supplier name.</summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>Gets or sets the order date.</summary>
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the order items.</summary>
        public List<OrderItem> Items { get; set; } = new();

        /// <summary>Gets or sets the order status.</summary>
        public OrderStatus Status { get; set; } = OrderStatus.Draft;

        /// <summary>Gets or sets the notes.</summary>
        public string? Notes { get; set; }

        /// <summary>Gets the total amount of the order.</summary>
        public decimal TotalAmount => Items.Sum(item => item.Quantity * item.UnitPrice);

        /// <summary>
        /// Проверяет корректность заказа.
        /// </summary>
        /// <returns>true, если заказ валиден.</returns>
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(this.SupplierName))
            {
                return false;
            }

            if (this.Items == null || this.Items.Count == 0)
            {
                return false;
            }

            if (this.Items.Any(i => i.Quantity < 0))
            {
                return false;
            }

            return true;
        }
    }
}

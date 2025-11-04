using System;

namespace OrderProcessingSystem
{
    /// <summary>
    /// Represents an order placed by a customer.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Unique identifier of the order.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Identifier of the customer who placed the order.
        /// </summary>
        public string CustomerId { get; set; } = string.Empty;

        /// <summary>
        /// Total amount for the order.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Current status of the order.
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// Timestamp when the order was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the order was completed (UTC), if applicable.
        /// </summary>
        public DateTime? CompletedAt { get; set; }
    }

    /// <summary>
    /// Possible states for an <see cref="Order"/>.
    /// </summary>
    public enum OrderStatus
    {
        Pending,
        Processing,
        Completed,
        Failed
    }
}

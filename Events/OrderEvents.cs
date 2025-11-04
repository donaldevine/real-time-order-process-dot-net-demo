using System;

namespace OrderProcessingSystem.Events
{
    /// <summary>
    /// Raised when a new order is created.
    /// </summary>
    public record OrderCreatedEvent(string OrderId) : IEvent
    {
        public string EventId { get; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Raised when an order is completed successfully.
    /// </summary>
    public record OrderCompletedEvent(string OrderId, decimal Amount) : IEvent
    {
        public string EventId { get; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Raised when an order processing fails.
    /// </summary>
    public record OrderFailedEvent(string OrderId, string Reason) : IEvent
    {
        public string EventId { get; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; } = DateTime.UtcNow;
    }
}

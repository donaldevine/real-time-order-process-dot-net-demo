using System;

namespace OrderProcessingSystem.Events
{
    /// <summary>
    /// Marker interface for domain events.
    /// </summary>
    public interface IEvent
    {
        /// <summary>
        /// Unique event identifier.
        /// </summary>
        string EventId { get; }

        /// <summary>
        /// UTC timestamp when the event was created.
        /// </summary>
        DateTime Timestamp { get; }
    }
}

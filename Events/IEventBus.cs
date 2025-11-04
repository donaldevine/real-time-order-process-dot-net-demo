using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Events
{
    /// <summary>
    /// Lightweight in-process event bus abstraction.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Publish an event to all registered handlers.
        /// </summary>
        Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : IEvent;

        /// <summary>
        /// Subscribe a handler instance for a specific event type.
        /// </summary>
        void Subscribe<TEvent>(IEventHandler<TEvent> handler) where TEvent : IEvent;
    }

    /// <summary>
    /// Event handler contract for handling events of type <typeparamref name="TEvent"/>.
    /// </summary>
    public interface IEventHandler<in TEvent> where TEvent : IEvent
    {
        /// <summary>
        /// Handle the provided event.
        /// </summary>
        Task HandleAsync(TEvent @event, CancellationToken cancellationToken = default);
    }
}

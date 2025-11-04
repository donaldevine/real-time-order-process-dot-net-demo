using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Events
{
    /// <summary>
    /// Simple in-memory event bus that resolves handlers from DI per publish.
    /// </summary>
    public class InMemoryEventBus : IEventBus
    {
        private readonly ConcurrentDictionary<Type, List<object>> _handlers = new();
        private readonly SemaphoreSlim _semaphore = new(1, 1);
        private readonly ILogger<InMemoryEventBus> _logger;
        private readonly IServiceProvider _serviceProvider;

        public InMemoryEventBus(ILogger<InMemoryEventBus> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Subscribe to an event.
        /// </summary>
        /// <typeparam name="TEvent">The type of the event.</typeparam>
        /// <param name="handler">The event handler.</param>
        public void Subscribe<TEvent>(IEventHandler<TEvent> handler) where TEvent : IEvent
        {
            var eventType = typeof(TEvent);
            _handlers.AddOrUpdate(
                eventType,
                _ => new List<object> { handler },
                (_, handlers) => { handlers.Add(handler); return handlers; }
            );
        }

        /// <summary>
        /// Publish an event asynchronously.
        /// </summary>
        /// <typeparam name="TEvent">The type of the event.</typeparam>
        /// <param name="event">The event to publish.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : IEvent
        {
            _logger.LogInformation("Publishing event: {EventType} - {EventId}",
                typeof(TEvent).Name, @event.EventId);

            // Resolve handlers from DI scope so transient/scoped handlers are created correctly.
            using var scope = _serviceProvider.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<IEventHandler<TEvent>>();

            // Execute handlers concurrently using Task.WhenAll (multithreading)
            var tasks = handlers.Select(handler =>
                Task.Run(async () =>
                {
                    try
                    {
                        await handler.HandleAsync(@event, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error handling event {EventType}", typeof(TEvent).Name);
                    }
                }, cancellationToken)
            );

            await Task.WhenAll(tasks);
        }
    }
}

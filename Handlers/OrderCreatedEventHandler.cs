using Microsoft.Extensions.Logging;
using OrderProcessingSystem.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Handlers
{
    /// <summary>
    /// Handles <see cref="OrderCreatedEvent"/> events.
    /// </summary>
    public class OrderCreatedEventHandler : IEventHandler<OrderCreatedEvent>
    {
        private readonly ILogger<OrderCreatedEventHandler> _logger;

        public OrderCreatedEventHandler(ILogger<OrderCreatedEventHandler> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task HandleAsync(OrderCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Handling OrderCreated event for order {OrderId}", @event.OrderId);
            // Could send notification, update analytics, etc.
            return Task.CompletedTask;
        }
    }
}

using Microsoft.Extensions.Logging;
using OrderProcessingSystem.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Handlers
{
    /// <summary>
    /// Handles <see cref="OrderCompletedEvent"/> events.
    /// </summary>
    public class OrderCompletedEventHandler : IEventHandler<OrderCompletedEvent>
    {
        private readonly ILogger<OrderCompletedEventHandler> _logger;

        public OrderCompletedEventHandler(ILogger<OrderCompletedEventHandler> logger)
        {
            _logger = logger;
        }

        public async Task HandleAsync(OrderCompletedEvent @event, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Handling OrderCompleted event for order {OrderId} with amount {Amount}",
                @event.OrderId, @event.Amount);

            // Simulate downstream operations
            await Task.Delay(100, cancellationToken);
            _logger.LogInformation("Inventory updated for order {OrderId}", @event.OrderId);

            await Task.Delay(100, cancellationToken);
            _logger.LogInformation("Notification sent for order {OrderId}", @event.OrderId);
        }
    }
}

using Microsoft.Extensions.Logging;
using OrderProcessingSystem.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Handlers
{
    /// <summary>
    /// Handles <see cref="OrderFailedEvent"/> events.
    /// </summary>
    public class OrderFailedEventHandler : IEventHandler<OrderFailedEvent>
    {
        private readonly ILogger<OrderFailedEventHandler> _logger;

        public OrderFailedEventHandler(ILogger<OrderFailedEventHandler> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(OrderFailedEvent @event, CancellationToken cancellationToken = default)
        {
            _logger.LogWarning("Handling OrderFailed event for order {OrderId}. Reason: {Reason}",
                @event.OrderId, @event.Reason);
            // Could implement retry logic, send alert, etc.
            return Task.CompletedTask;
        }
    }
}

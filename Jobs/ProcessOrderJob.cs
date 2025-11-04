using Microsoft.Extensions.Logging;
using OrderProcessingSystem.Repositories;
using OrderProcessingSystem.Events;
using System;
using System.Threading;
using System.Threading.Tasks;
using OrderProcessingSystem;

namespace OrderProcessingSystem.Jobs
{
    /// <summary>
    /// Background job that processes a single order (simulate payment/inventory checks).
    /// </summary>
    public class ProcessOrderJob : IBackgroundJob
    {
        private readonly string _orderId;
        private readonly IOrderRepository _repository;
        private readonly IEventBus _eventBus;
        private readonly ILogger<ProcessOrderJob> _logger;

        public string JobId { get; } = Guid.NewGuid().ToString();

        public ProcessOrderJob(
            string orderId,
            IOrderRepository repository,
            IEventBus eventBus,
            ILogger<ProcessOrderJob> logger)
        {
            _orderId = orderId;
            _repository = repository;
            _eventBus = eventBus;
            _logger = logger;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Processing order {OrderId} in background job {JobId}",
                _orderId, JobId);

            try
            {
                // Simulate processing time (payment gateway, inventory check, etc.)
                await Task.Delay(Random.Shared.Next(500, 3000), cancellationToken);

                var order = await _repository.GetByIdAsync(_orderId, cancellationToken);
                if (order == null)
                {
                    _logger.LogWarning("Order {OrderId} not found", _orderId);
                    return;
                }

                // Simulate 85% success rate
                var success = Random.Shared.NextDouble() > 0.15;

                if (success)
                {
                    order.Status = OrderStatus.Completed;
                    order.CompletedAt = DateTime.UtcNow;
                    await _repository.UpdateAsync(order, cancellationToken);
                    await _eventBus.PublishAsync(new OrderCompletedEvent(order.Id, order.Amount), cancellationToken);
                }
                else
                {
                    order.Status = OrderStatus.Failed;
                    await _repository.UpdateAsync(order, cancellationToken);
                    await _eventBus.PublishAsync(new OrderFailedEvent(order.Id, "Payment gateway timeout"), cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing order {OrderId}", _orderId);
                throw;
            }
        }
    }
}

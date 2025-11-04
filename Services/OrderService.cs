using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using OrderProcessingSystem.Events;
using OrderProcessingSystem.Jobs;
using OrderProcessingSystem.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;
using OrderProcessingSystem;

namespace OrderProcessingSystem.Services
{
    /// <summary>
    /// Default implementation of <see cref="IOrderService"/>.
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IEventBus _eventBus;
        private readonly IBackgroundJobQueue _jobQueue;
        private readonly ILogger<OrderService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public OrderService(
            IOrderRepository repository,
            IEventBus eventBus,
            IBackgroundJobQueue jobQueue,
            ILogger<OrderService> logger,
            IServiceProvider serviceProvider)
        {
            _repository = repository;
            _eventBus = eventBus;
            _jobQueue = jobQueue;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task<Order> CreateOrderAsync(string customerId, decimal amount, CancellationToken cancellationToken = default)
        {
            var order = new Order
            {
                Id = $"ORD-{Guid.NewGuid():N}",
                CustomerId = customerId,
                Amount = amount,
                Status = OrderStatus.Processing,
                CreatedAt = DateTime.UtcNow
            };

            _logger.LogDebug("Adding order {OrderId} to repository", order.Id);
            await _repository.AddAsync(order, cancellationToken);

            // Console fallback for immediate visibility
            System.Console.WriteLine($"[Console] OrderService: Order added {order.Id}");

            // Publish event (event-driven architecture)
            _logger.LogDebug("Publishing OrderCreatedEvent for {OrderId}", order.Id);
            await _eventBus.PublishAsync(new OrderCreatedEvent(order.Id), cancellationToken);

            // Enqueue background job for processing
            var jobLogger = _serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<ProcessOrderJob>>();
            var job = new ProcessOrderJob(
                order.Id,
                _repository,
                _eventBus,
                jobLogger
            );
            _jobQueue.EnqueueJob(job);

            _logger.LogInformation("Order {OrderId} created for customer {CustomerId}",
                order.Id, customerId);

            return order;
        }
    }
}

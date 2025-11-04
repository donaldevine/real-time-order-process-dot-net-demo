using Microsoft.Extensions.Logging;
using OrderProcessingSystem;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Repositories
{
    /// <summary>
    /// Thread-safe in-memory repository for demo/testing.
    /// </summary>
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly ConcurrentDictionary<string, Order> _orders = new();
        private readonly ILogger<InMemoryOrderRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="InMemoryOrderRepository"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public InMemoryOrderRepository(ILogger<InMemoryOrderRepository> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<Order?> GetByIdAsync(string orderId, CancellationToken cancellationToken = default)
        {
            _orders.TryGetValue(orderId, out var order);
            return Task.FromResult(order);
        }

        /// <inheritdoc/>
        public Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IEnumerable<Order>>(_orders.Values.ToList());
        }

        /// <inheritdoc/>
        public Task AddAsync(Order order, CancellationToken cancellationToken = default)
        {
            if (!_orders.TryAdd(order.Id, order))
            {
                throw new InvalidOperationException($"Order {order.Id} already exists");
            }
            _logger.LogInformation("Order {OrderId} added to repository", order.Id);
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
        {
            _orders[order.Id] = order;
            _logger.LogInformation("Order {OrderId} updated in repository", order.Id);
            return Task.CompletedTask;
        }
    }
}

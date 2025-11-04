using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Services
{
    /// <summary>
    /// Demo/background service that generates orders periodically.
    /// </summary>
    public class OrderGeneratorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OrderGeneratorService> _logger;

        public OrderGeneratorService(
            IServiceProvider serviceProvider,
            ILogger<OrderGeneratorService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogDebug("OrderGeneratorService StartAsync called");
            return base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Order generator service started");

            await Task.Delay(2000, stoppingToken); // Wait for system to initialize

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                    var customerId = $"CUST-{Random.Shared.Next(1, 100)}";
                    var amount = (decimal)(Random.Shared.NextDouble() * 500 + 50);

                    _logger.LogDebug("Creating order for {CustomerId} amount {Amount}", customerId, amount);

                    await orderService.CreateOrderAsync(customerId, amount, stoppingToken);

                    // Random delay between orders (1-3 seconds)
                    await Task.Delay(Random.Shared.Next(1000, 3000), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error generating order");
                }
            }

            _logger.LogInformation("Order generator service stopped");
        }
    }
}

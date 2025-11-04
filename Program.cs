// ============================================================================
// Program.cs - Main entry point with Dependency Injection setup
// ============================================================================
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderProcessingSystem.Events;
using OrderProcessingSystem.Repositories;
using OrderProcessingSystem.Jobs;
using OrderProcessingSystem.Services;
using OrderProcessingSystem.Handlers;
using System.Linq;
using System.Threading.Tasks;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging explicitly so console output is visible
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = false;
    options.SingleLine = true;
    options.TimestampFormat = "[HH:mm:ss] ";
});
// Increase verbosity to Debug to surface more diagnostics
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Register services with DI container (Dependency Injection pattern)
builder.Services.AddSingleton<IEventBus, InMemoryEventBus>();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<IBackgroundJobQueue, BackgroundJobQueue>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddHostedService<BackgroundJobProcessor>();
builder.Services.AddHostedService<OrderGeneratorService>();

// Register event handlers
builder.Services.AddTransient<IEventHandler<OrderCreatedEvent>, OrderCreatedEventHandler>();
builder.Services.AddTransient<IEventHandler<OrderCompletedEvent>, OrderCompletedEventHandler>();
builder.Services.AddTransient<IEventHandler<OrderFailedEvent>, OrderFailedEventHandler>();

var host = builder.Build();

// Log a startup message so user sees console output immediately
var loggerFactory = host.Services.GetRequiredService<ILoggerFactory>();
var startupLogger = loggerFactory.CreateLogger("Startup");
startupLogger.LogInformation("Host built. Preparing demo orders...");

// Create demo orders BEFORE starting hosted services to ensure lifecycle logs are visible immediately
try
{
    using var scope = host.Services.CreateScope();
    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
    var demoLogger = loggerFactory.CreateLogger("StartupDemo");

    for (int i = 0; i < 3; i++)
    {
        var demoOrder = await orderService.CreateOrderAsync($"DEMO-CUST-{i}", 100 + i);
        demoLogger.LogInformation("Demo order created: {OrderId}", demoOrder.Id);
        // Also write a Console fallback in case console logging isn't visible
        System.Console.WriteLine($"Demo order created: {demoOrder.Id}");
    }
}
catch (System.Exception ex)
{
    startupLogger.LogError(ex, "Failed to create demo order on startup");
}

// Start host manually so we can verify hosted services started
await host.StartAsync();

var hostedServices = host.Services.GetServices<IHostedService>();
foreach (var svc in hostedServices)
{
    startupLogger.LogInformation("Hosted service registered: {ServiceType}", svc.GetType().FullName);
}

// Add a periodic status reporter to show counts so we can see activity
var jobQueue = host.Services.GetRequiredService<IBackgroundJobQueue>() as OrderProcessingSystem.Jobs.BackgroundJobQueue;
var repo = host.Services.GetRequiredService<OrderProcessingSystem.Repositories.IOrderRepository>();

_ = Task.Run(async () =>
{
    var reporter = loggerFactory.CreateLogger("StatusReporter");
    while (true)
    {
        try
        {
            var count = jobQueue?.Count ?? -1;
            var all = await repo.GetAllAsync();
            reporter.LogInformation("Queue count: {QueueCount}, Repository orders: {OrderCount}", count, all?.Count() ?? 0);
            await Task.Delay(2000);
        }
        catch (System.Exception ex)
        {
            reporter.LogError(ex, "Status reporter error");
            break;
        }
    }
});

startupLogger.LogInformation("Startup complete. Waiting for shutdown...");

// Wait for shutdown (host has already been started)
await host.WaitForShutdownAsync();
# Real-time Order Processing (Demo)

This repository contains a small demo application that demonstrates an in-memory, event-driven order processing pipeline built with .NET 9 and C# 13. The app shows DI, background hosted services, an in-memory event bus, a producer/service, a background job queue, and handlers.

## What it does

- Creates orders (demo orders are created on startup).
- Publishes `OrderCreatedEvent` when orders are created.
- Enqueues a background job (`ProcessOrderJob`) to simulate processing (payment, inventory).
- Background workers dequeue jobs and process them concurrently.
- On success the job publishes `OrderCompletedEvent`; on failure it publishes `OrderFailedEvent`.
- Event handlers react to events (logging, simulated inventory/notification work).
- A status reporter periodically logs queue size and repository order count.

This is an in-memory demo suitable for exploring design patterns (repository, event bus, background jobs) and for local experimentation.

## Requirements

- .NET 9 SDK (install from https://dotnet.microsoft.com)
- C# 13 (configured in project file)

## Project layout

- `Program.cs` - application startup, DI registration, demo orders and status reporter
- `Domain/Order.cs` - domain model
- `Events/` - event interfaces, event records and an in-memory event bus
- `Repositories/` - repository interface and in-memory implementation
- `Jobs/` - background job interfaces, queue, job implementations and a hosted processor
- `Services/` - application service (`OrderService`) and `OrderGeneratorService`
- `Handlers/` - event handler implementations

## Setup & run

1. Clone the repository:

   ```bash
   git clone <repo-url>
   cd OrderProcessingSystem
   ```

2. Build the project:

   ```bash
   dotnet build
   ```

3. Run the project (recommended from a terminal so console output is visible):

   ```bash
   dotnet run --project OrderProcessingSystem.csproj
   ```

You should see console output indicating the host started, demo orders were created, jobs were enqueued, and processing/handler logs. A periodic `StatusReporter` logs queue and repository counts every 2 seconds.

Example output snippet:

```
[12:34:56] info: Startup[0] Host built. Preparing demo orders...
Demo order created: ORD-...
[12:34:56] info: StartupDemo[0] Demo order created: ORD-...
[12:34:56] info: OrderProcessingSystem.Jobs.BackgroundJobProcessor[0] Background job processor starting with 3 workers
[12:34:57] info: StatusReporter[0] Queue count: 1, Repository orders: 3
[12:34:58] info: OrderProcessingSystem.Jobs.BackgroundJobProcessor[0] Worker 0 processing job ...
[12:34:59] info: OrderProcessingSystem.Handlers.OrderCompletedEventHandler[0] Handling OrderCompleted event for order ...
```

## Configuration & customization

- Worker count: open `Jobs/BackgroundJobProcessor.cs` and change `_workerCount`.
- Logging: adjust `Program.cs` logging configuration (console formatter, minimum level).
- Persistence: replace `Repositories/InMemoryOrderRepository` with a real database implementation and register it in `Program.cs`.
- Event bus: the in-memory bus is simple; swap `Events/InMemoryEventBus` for a distributed/event-stream implementation for production scenarios.


## Notes

- This is a demo application; the in-memory implementations are not durable or suitable for production.
- The project produces XML documentation (enabled in project file) for public APIs.

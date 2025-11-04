using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Jobs
{
    /// <summary>
    /// Background service that processes jobs from the <see cref="IBackgroundJobQueue"/>.
    /// </summary>
    public class BackgroundJobProcessor : BackgroundService
    {
        private readonly IBackgroundJobQueue _jobQueue;
        private readonly ILogger<BackgroundJobProcessor> _logger;
        private readonly int _workerCount = 3; // Multiple workers for parallel processing

        public BackgroundJobProcessor(
            IBackgroundJobQueue jobQueue,
            ILogger<BackgroundJobProcessor> logger)
        {
            _jobQueue = jobQueue;
            _logger = logger;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogDebug("BackgroundJobProcessor starting (StartAsync called)");
            return base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Background job processor starting with {WorkerCount} workers", _workerCount);

            // Create multiple worker tasks for parallel processing
            var workers = Enumerable.Range(0, _workerCount)
                .Select(i => ProcessJobsAsync(i, stoppingToken))
                .ToArray();

            await Task.WhenAll(workers);
        }

        private async Task ProcessJobsAsync(int workerId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Worker {WorkerId} started", workerId);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var job = await _jobQueue.DequeueAsync(cancellationToken);
                    _logger.LogDebug("Worker {WorkerId} dequeued job {JobId}", workerId, job.JobId);
                    _logger.LogInformation("Worker {WorkerId} processing job {JobId}", workerId, job.JobId);
                    await job.ExecuteAsync(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, "Worker {WorkerId} encountered an error", workerId);
                }
            }

            _logger.LogInformation("Worker {WorkerId} stopped", workerId);
        }
    }
}

using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Jobs
{
    /// <summary>
    /// Thread-safe background job queue implementation using BlockingCollection.
    /// </summary>
    public class BackgroundJobQueue : IBackgroundJobQueue
    {
        private readonly BlockingCollection<IBackgroundJob> _jobs = new();
        private readonly ILogger<BackgroundJobQueue> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackgroundJobQueue"/> class.
        /// </summary>
        /// <param name="logger">The logger instance.</param>
        public BackgroundJobQueue(ILogger<BackgroundJobQueue> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Current count of queued jobs (approximate).
        /// </summary>
        public int Count => _jobs.Count;

        /// <summary>
        /// Enqueues a job for background processing.
        /// </summary>
        /// <param name="job">The job to enqueue.</param>
        public void EnqueueJob(IBackgroundJob job)
        {
            _jobs.Add(job);
            _logger.LogInformation("Job {JobId} enqueued", job.JobId);
        }

        /// <summary>
        /// Dequeues a job for processing.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param> 
        /// <returns>The dequeued job.</returns>
        public Task<IBackgroundJob> DequeueAsync(CancellationToken cancellationToken)
        {
            // Use TryTake with timeout to avoid blocking forever and allow debug logs
            IBackgroundJob? job = null;
            try
            {
                if (_jobs.TryTake(out job, 1000, cancellationToken))
                {
                    _logger.LogDebug("Dequeued job {JobId}", job.JobId);
                    return Task.FromResult(job);
                }

                // Return a task that waits again - caller will loop
                return DequeueAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
        }
    }
}

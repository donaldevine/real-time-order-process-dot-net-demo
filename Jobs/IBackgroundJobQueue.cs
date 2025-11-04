using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Jobs
{
    /// <summary>
    /// Lightweight producer/consumer queue for background jobs.
    /// </summary>
    public interface IBackgroundJobQueue
    {
        void EnqueueJob(IBackgroundJob job);
        Task<IBackgroundJob> DequeueAsync(CancellationToken cancellationToken);
    }
}

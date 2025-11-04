using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Jobs
{
    /// <summary>
    /// Represents a unit of background work.
    /// </summary>
    public interface IBackgroundJob
    {
        string JobId { get; }
        Task ExecuteAsync(CancellationToken cancellationToken);
    }
}

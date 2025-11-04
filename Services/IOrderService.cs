using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Services
{
    /// <summary>
    /// Application service for order-related operations.
    /// </summary>
    public interface IOrderService
    {
        Task<OrderProcessingSystem.Order> CreateOrderAsync(string customerId, decimal amount, CancellationToken cancellationToken = default);
    }
}

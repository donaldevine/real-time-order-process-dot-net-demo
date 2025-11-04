using OrderProcessingSystem;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OrderProcessingSystem.Repositories
{
    /// <summary>
    /// Repository abstraction for orders.
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Gets the order by identifier.
        /// </summary>
        /// <param name="orderId">The order identifier.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The order if found; otherwise, null.</returns>
        Task<Order?> GetByIdAsync(string orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all orders.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A list of orders.</returns>
        Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds the order.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task AddAsync(Order order, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the order.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    }
}

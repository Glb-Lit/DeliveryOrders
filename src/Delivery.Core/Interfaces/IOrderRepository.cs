using Delivery.Core.Entities;

namespace Delivery.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order> InsertAsync(Order order, CancellationToken ct = default);

    Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);

    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
}

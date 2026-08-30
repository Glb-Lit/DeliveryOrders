using Delivery.Core.Entities;

namespace Delivery.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order> InsertAsync(Order order);

    Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize);

    Task<Order?> GetByOrderNumberAsync(string orderNumber);
}

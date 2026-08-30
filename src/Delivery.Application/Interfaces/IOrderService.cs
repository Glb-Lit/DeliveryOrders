using Delivery.Core;
using Delivery.Core.Entities;

namespace Delivery.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default);

    Task<PagedResult<Order>> GetOrdersPagedAsync(int page, int pageSize, CancellationToken ct = default);

    Task<Order?> GetOrderByNumberAsync(string orderNumber, CancellationToken ct = default);
}

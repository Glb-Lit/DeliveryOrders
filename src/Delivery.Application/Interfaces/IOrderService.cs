
using Delivery.Application.Utils;
using Delivery.Core;
using Delivery.Core.Entities;

namespace Delivery.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order);

    Task<PagedResult<Order>> GetOrdersPagedAsync(int page, int pageSize);

    Task<Order?> GetOrderByNumberAsync(string orderNumber);
}

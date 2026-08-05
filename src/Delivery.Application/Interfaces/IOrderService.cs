
using Delivery.Application.Utils;
using Delivery.Core.Entities;

namespace Delivery.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order);

    public Task<IReadOnlyList<Order>> GetAllOrdersAsync();

    public Task<Order?> GetOrderByIdAsync(Guid id);

    public Task<Order?> GetOrderByNumberAsync(string orderNumber);
}

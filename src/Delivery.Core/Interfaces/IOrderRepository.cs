using Delivery.Core.Entities;

namespace Delivery.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);

    Task<IReadOnlyList<Order>> GetAllAsync();

    Task<Order?> GetByOrderNumberAsync(string orderNumber);

    Task<string> GetNextOrderNumberAsync();
}

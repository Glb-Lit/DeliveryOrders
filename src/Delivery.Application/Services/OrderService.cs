using Delivery.Application.Interfaces;
using Delivery.Application.Utils;
using Delivery.Core.Entities;
using Delivery.Core.Interfaces;

namespace Delivery.Application.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order> CreateOrderAsync(Order order)
    {
        order.OrderNumber = OrderUtils.GenerateOrderNumber();
        
        return await _repository.AddAsync(order);
    }

    public async Task<IReadOnlyList<Order>> GetAllOrdersAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
    {
        return await _repository.GetByOrderNumberAsync(orderNumber);
    }
}
using Delivery.Application.Interfaces;
using Delivery.Application.Utils;
using Delivery.Core;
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

    public async Task<PagedResult<Order>> GetOrdersPagedAsync(int page, int pageSize)
    {
        return await _repository.GetPagedAsync(page, pageSize);
    }

    public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
    {
        return await _repository.GetByOrderNumberAsync(orderNumber);
    }
}
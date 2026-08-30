using Delivery.Application.Interfaces;
using Delivery.Core;
using Delivery.Core.Entities;
using Delivery.Core.Interfaces;

namespace Delivery.Application.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    private readonly IOrderRepository _repository = repository;

    public async Task<Order> CreateOrderAsync(Order order, CancellationToken ct = default)
    {
        return await _repository.InsertAsync(order, ct);
    }

    public async Task<PagedResult<Order>> GetOrdersPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return await _repository.GetPagedAsync(page, pageSize, ct);
    }

    public async Task<Order?> GetOrderByNumberAsync(string orderNumber, CancellationToken ct = default)
    {
        return await _repository.GetByOrderNumberAsync(orderNumber, ct);
    }
}

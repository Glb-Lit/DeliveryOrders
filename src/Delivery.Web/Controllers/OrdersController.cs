using Delivery.Application.Interfaces;
using Delivery.Web.DTOs;
using Delivery.Web.Mappings;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;


    [HttpPost]
    public async Task<ActionResult<GetOrderResponse>> CreateOrder(
        [FromBody] CreateOrderRequest orderRequest)
    {
        var order = await _orderService.CreateOrderAsync(orderRequest.ToEntity());

        var response = order.ToGetOrderResponseDto();

        return CreatedAtAction(
            nameof(GetOrderById),
            new { orderId = order.Id },
            response);
    }


    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GetOrderResponse>>> GetAllOrders()
    {
        var orders = (await _orderService.GetAllOrdersAsync())
            .Select(o => o.ToGetOrderResponseDto())
            .ToList();

        return Ok(orders);
    }


    [HttpGet("{orderId}")]
    public async Task<ActionResult<GetOrderResponse>> GetOrderById(
        Guid orderId)
    {
        var order = await _orderService.GetOrderByIdAsync(orderId);

        if (order is null)
            return NotFound();

        return Ok(order.ToGetOrderResponseDto());
    }
}
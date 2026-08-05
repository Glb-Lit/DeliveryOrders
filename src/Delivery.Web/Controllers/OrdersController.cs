using Delivery.Application.Interfaces;
using Delivery.Web.DTOs;
using Delivery.Web.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    IOrderService orderService, 
    IValidator<CreateOrderRequest> validator
    ) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;
    private readonly IValidator<CreateOrderRequest> _validator = validator;

    [HttpPost]
    public async Task<ActionResult<GetOrderResponse>> CreateOrder(
        [FromBody] CreateOrderRequest orderRequest)
    {
        var validationResult = await _validator.ValidateAsync(orderRequest);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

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
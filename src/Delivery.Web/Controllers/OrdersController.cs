using Delivery.Application.Interfaces;
using Delivery.Web.DTOs;
using Delivery.Web.Errors.Exceptions;
using Delivery.Web.Mappings;
using Delivery.Web.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Delivery.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    IOrderService orderService, 
    IValidator<CreateOrderRequest> validatorCreateOrderRequest,
    OrderNumberValidator validatorOrderNumber
    ) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;
    private readonly IValidator<CreateOrderRequest> _validatorCreateOrderRequest = validatorCreateOrderRequest;
    private readonly OrderNumberValidator _validatorOrderNumber = validatorOrderNumber;

    [HttpPost]
    public async Task<ActionResult<GetOrderResponse>> CreateOrder(
        [FromBody] CreateOrderRequest orderRequest)
    {
        var validationResult = await _validatorCreateOrderRequest.ValidateAsync(orderRequest);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var order = await _orderService.CreateOrderAsync(orderRequest.ToEntity());

        var response = order.ToGetOrderResponseDto();

        return CreatedAtAction(
            nameof(GetOrderByNumber),
            new { orderNumber = order.OrderNumber },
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

    [HttpGet("{orderNumber}")]
    public async Task<ActionResult<GetOrderResponse>> GetOrderByNumber(
        [FromRoute] string orderNumber)
    {
        if (!_validatorOrderNumber.IsValid(orderNumber))
        {
            throw new InvalidOrderNumberException();
        }

        var order = await _orderService.GetOrderByNumberAsync(orderNumber);

        if (order is null)
        {
            throw new OrderNotFoundException();
        }

        return Ok(order.ToGetOrderResponseDto());
    }
}
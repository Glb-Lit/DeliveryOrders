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
        [FromBody] CreateOrderRequest orderRequest,
        CancellationToken ct)
    {
        var validationResult = await _validatorCreateOrderRequest.ValidateAsync(orderRequest, ct);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var order = await _orderService.CreateOrderAsync(orderRequest.ToEntity(), ct);

        var response = order.ToGetOrderResponseDto();

        return CreatedAtAction(
            nameof(GetOrderByNumber),
            new { orderNumber = order.OrderNumber },
            response);
    }


    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    [HttpGet]
    public async Task<ActionResult<GetOrdersPagedResponse>> GetAllOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = DefaultPageSize,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > MaxPageSize) pageSize = MaxPageSize;

        var paged = await _orderService.GetOrdersPagedAsync(page, pageSize, ct);

        return Ok(paged.ToPagedResponse());
    }

    [HttpGet("{orderNumber}")]
    public async Task<ActionResult<GetOrderResponse>> GetOrderByNumber(
        [FromRoute] string orderNumber,
        CancellationToken ct = default)
    {
        if (!_validatorOrderNumber.IsValid(orderNumber))
        {
            throw new InvalidOrderNumberException();
        }

        var order = await _orderService.GetOrderByNumberAsync(orderNumber, ct);

        if (order is null)
        {
            throw new OrderNotFoundException();
        }

        return Ok(order.ToGetOrderResponseDto());
    }
}
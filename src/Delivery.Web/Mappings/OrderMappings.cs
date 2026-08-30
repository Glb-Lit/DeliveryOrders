using Delivery.Core;
using Delivery.Core.Entities;
using Delivery.Web.DTOs;

namespace Delivery.Web.Mappings;

public static class OrderMappings
{
    public static Order ToEntity(this CreateOrderRequest orderRequest)
    {
        return new Order() {
            SenderCity = orderRequest.SenderCity,
            SenderAddress = orderRequest.SenderAddress,

            ReceiverCity = orderRequest.ReceiverCity,
            ReceiverAddress = orderRequest.ReceiverAddress,

            Weight = orderRequest.Weight,
            PickupDate = orderRequest.PickupDate
        };
    }

    public static GetOrderResponse ToGetOrderResponseDto(this Order order)
    {
        return new GetOrderResponse()
        {
            OrderNumber = order.OrderNumber,
            SenderCity = order.SenderCity,
            SenderAddress = order.SenderAddress,

            ReceiverCity = order.ReceiverCity,
            ReceiverAddress = order.ReceiverAddress,

            Weight = order.Weight,
            PickupDate = order.PickupDate,

            CreatedAt = order.CreatedAt
        };
    }

    public static GetOrdersPagedResponse ToPagedResponse(this PagedResult<Order> paged)
    {
        return new GetOrdersPagedResponse
        {
            Items = paged.Items.Select(o => o.ToGetOrderResponseDto()).ToList(),
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalCount = paged.TotalCount,
            TotalPages = paged.TotalPages
        };
    }
}

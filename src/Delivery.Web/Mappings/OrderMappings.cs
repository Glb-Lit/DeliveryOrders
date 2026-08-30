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
}

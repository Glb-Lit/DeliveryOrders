namespace Delivery.Web.DTOs;

public class GetOrderResponse
{
    public required Guid Id { get; set; }
    public required string OrderNumber { get; set; }
    public required string SenderCity { get; set; }
    public required string SenderAddress { get; set; }

    public required string ReceiverCity { get; set; }
    public required string ReceiverAddress { get; set; }

    public required decimal Weight { get; set; }
    public required DateOnly PickupDate { get; set; }
}

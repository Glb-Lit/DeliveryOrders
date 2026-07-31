namespace Delivery.Web.DTOs;

public class CreateOrderRequest
{
    public required string SenderCity { get; set; }
    public required string SenderAddress { get; set; }

    public required string ReceiverCity { get; set; }
    public required string ReceiverAddress { get; set; }

    public required decimal Weight { get; set; }
    public required DateOnly PickupDate { get; set; }
}

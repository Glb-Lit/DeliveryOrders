namespace Delivery.Core.Entities;

public class Order
{
    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public required string SenderCity { get; set; }
    public required string SenderAddress { get; set; }

    public required string ReceiverCity { get; set; }
    public required string ReceiverAddress { get; set; }

    public required decimal Weight { get; set; }
    public required DateOnly PickupDate { get; set; }

    public DateTime CreatedAt { get; set; }
}

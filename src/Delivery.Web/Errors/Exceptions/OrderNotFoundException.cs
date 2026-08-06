namespace Delivery.Web.Errors.Exceptions;

public class OrderNotFoundException : Exception
{
    public OrderNotFoundException()
        : base("Order not found.")
    {
    }
}
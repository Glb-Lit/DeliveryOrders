namespace Delivery.Web.Errors.Exceptions;

public class InvalidOrderNumberException : Exception
{
    public InvalidOrderNumberException()
        : base("Invalid order number format.")
    {
    }
}
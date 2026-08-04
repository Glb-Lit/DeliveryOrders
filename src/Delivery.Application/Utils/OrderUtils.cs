
namespace Delivery.Application.Utils;

public static class OrderUtils
{
    /// <summary>
    /// Generates an order number in the format:
    /// ORD-yyyyMMdd-XXXXXXXX
    /// Example: ORD-20260731-7A3F91C2
    /// </summary>
    public static string GenerateOrderNumber()
    {
        var date = DateTime.UtcNow.ToString("yyyyMMdd");
        var uniquePart = Guid.NewGuid()
            .ToString("N")
            .Substring(0, 8)
            .ToUpperInvariant();

        return $"ORD-{date}-{uniquePart}";
    }
}

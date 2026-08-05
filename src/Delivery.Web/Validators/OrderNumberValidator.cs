using System.Text.RegularExpressions;

namespace Delivery.Web.Validators;

public class OrderNumberValidator
{
    private static readonly Regex Pattern = new(
    @"^ORD-\d{8}-[A-F0-9]{10}$");

    public bool IsValid(string value)
    {
        return Pattern.IsMatch(value);
    }
}

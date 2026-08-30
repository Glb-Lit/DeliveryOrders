using System.Text.RegularExpressions;

namespace Delivery.Web.Validators;

public class OrderNumberValidator
{
    private static readonly Regex Pattern = new(
    @"^ORD-\d+$", RegexOptions.Compiled);

    public bool IsValid(string value)
    {
        return Pattern.IsMatch(value);
    }
}

using Delivery.IntegrationTests.Http;

namespace Delivery.IntegrationTests.Builders;

/// <summary>
/// Билдер валидного запроса на создание заказа. По умолчанию все поля проходят валидацию;
/// тесты меняют только то, что проверяют.
/// </summary>
public sealed class CreateOrderRequestBuilder
{
    private string _senderCity = "Москва";
    private string _senderAddress = "ул. Тверская, д. 1";
    private string _receiverCity = "Казань";
    private string _receiverAddress = "ул. Баумана, д. 5";
    private decimal _weight = 1.5m;

    // Завтра по UTC — не зависит от полуночного перехода серверной валидации PickupDate.
    private DateOnly _pickupDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

    public CreateOrderRequestBuilder WithSenderCity(string value)
    {
        _senderCity = value;
        return this;
    }

    public CreateOrderRequestBuilder WithSenderAddress(string value)
    {
        _senderAddress = value;
        return this;
    }

    public CreateOrderRequestBuilder WithReceiverCity(string value)
    {
        _receiverCity = value;
        return this;
    }

    public CreateOrderRequestBuilder WithReceiverAddress(string value)
    {
        _receiverAddress = value;
        return this;
    }

    public CreateOrderRequestBuilder WithWeight(decimal value)
    {
        _weight = value;
        return this;
    }

    public CreateOrderRequestBuilder WithPickupDate(DateOnly value)
    {
        _pickupDate = value;
        return this;
    }

    public CreateOrderRequest Build() => new()
    {
        SenderCity = _senderCity,
        SenderAddress = _senderAddress,
        ReceiverCity = _receiverCity,
        ReceiverAddress = _receiverAddress,
        Weight = _weight,
        PickupDate = _pickupDate
    };
}

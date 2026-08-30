using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Delivery.IntegrationTests.Http;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>POST /api/orders — сценарии успешного создания заказа.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class CreateOrderTests(DeliveryStackFixture stack)
{
    private static readonly Regex OrderNumberPattern =
        new(@"^ORD-\d{8}-[A-F0-9]{10}$", RegexOptions.Compiled);

    [Fact]
    public async Task CreateOrder_WithValidRequest_Returns201AndEchoesRequestFields()
    {
        var request = new CreateOrderRequestBuilder().Build();

        var response = await stack.Api.SendCreateOrderAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Matches(OrderNumberPattern, body.OrderNumber);
        Assert.Equal(request.SenderCity, body.SenderCity);
        Assert.Equal(request.SenderAddress, body.SenderAddress);
        Assert.Equal(request.ReceiverCity, body.ReceiverCity);
        Assert.Equal(request.ReceiverAddress, body.ReceiverAddress);
        Assert.Equal(request.Weight, body.Weight);
        Assert.Equal(request.PickupDate, body.PickupDate);
    }

    [Fact]
    public async Task CreateOrder_ReturnsLocationHeaderPointingToCreatedOrder()
    {
        var response = await stack.Api.SendCreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(body);
        Assert.Equal($"/api/orders/{body.OrderNumber}", response.Headers.Location?.AbsolutePath, ignoreCase: true);
    }

    [Fact]
    public async Task CreateOrder_GeneratesOrderNumberWithCurrentUtcDate()
    {
        // Границы берутся до и после вызова: номер не зависит от полуночного перехода UTC.
        var before = DateTime.UtcNow;

        var created = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var after = DateTime.UtcNow;
        var datePart = created.OrderNumber.Substring(4, 8);
        Assert.True(
            datePart == before.ToString("yyyyMMdd") || datePart == after.ToString("yyyyMMdd"),
            $"Order number '{created.OrderNumber}' does not contain the current UTC date.");
    }

    [Fact]
    public async Task CreateOrder_CreatedOrderIsThenAvailableByNumber()
    {
        var created = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var response = await stack.Api.SendGetOrderAsync(created.OrderNumber);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public static TheoryData<decimal> FractionalWeights => new() { 0.5m, 1234.56789m };

    [Theory]
    [MemberData(nameof(FractionalWeights))]
    public async Task CreateOrder_WithFractionalWeight_PreservesExactValue(decimal weight)
    {
        var created = await stack.Api.CreateOrderAsync(
            new CreateOrderRequestBuilder().WithWeight(weight).Build());

        var response = await stack.Api.SendGetOrderAsync(created.OrderNumber);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(weight, body.Weight);
    }

    [Fact]
    public async Task CreateOrder_WithCyrillicFields_PreservesValues()
    {
        var request = new CreateOrderRequestBuilder()
            .WithSenderCity("Санкт-Петербург")
            .WithSenderAddress("Невский проспект, д. 10, кв. 5")
            .WithReceiverCity("Нижний Новгород")
            .WithReceiverAddress("ул. Большая Покровская, д. 15")
            .Build();

        var created = await stack.Api.CreateOrderAsync(request);

        Assert.Equal(request.SenderCity, created.SenderCity);
        Assert.Equal(request.SenderAddress, created.SenderAddress);
        Assert.Equal(request.ReceiverCity, created.ReceiverCity);
        Assert.Equal(request.ReceiverAddress, created.ReceiverAddress);
    }

    [Fact]
    public async Task CreateOrder_WithPickupDateToday_Returns201()
    {
        var request = new CreateOrderRequestBuilder()
            .WithPickupDate(DateOnly.FromDateTime(DateTime.UtcNow))
            .Build();

        var response = await stack.Api.SendCreateOrderAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_WithMaxAllowedWeight_Returns201()
    {
        var request = new CreateOrderRequestBuilder()
            .WithWeight(10000m)
            .Build();

        var response = await stack.Api.SendCreateOrderAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_ResponseBodyContainsCreatedAt()
    {
        var response = await stack.Api.SendCreateOrderAsync(new CreateOrderRequestBuilder().Build());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);

        Assert.NotEqual(default(DateTime), body.CreatedAt);
        Assert.Equal(DateTimeKind.Utc, body.CreatedAt.Kind);

        // Допуск на рассинхрон часов контейнера и хоста.
        var now = DateTime.UtcNow;
        Assert.InRange(body.CreatedAt, now.AddHours(-1), now.AddHours(1));
    }

    [Fact]
    public async Task CreateOrder_CreatedAtSerializedAsIso8601()
    {
        var response = await stack.Api.SendCreateOrderAsync(new CreateOrderRequestBuilder().Build());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var rawJson = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(rawJson);
        var createdAtValue = document.RootElement.GetProperty("createdAt").GetString();

        Assert.NotNull(createdAtValue);
        Assert.EndsWith("Z", createdAtValue);

        var parsed = DateTime.Parse(
            createdAtValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        Assert.Equal(DateTimeKind.Utc, parsed.Kind);
    }
}

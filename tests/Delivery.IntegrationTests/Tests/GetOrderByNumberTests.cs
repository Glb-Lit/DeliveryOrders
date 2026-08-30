using System.Net;
using System.Net.Http.Json;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Delivery.IntegrationTests.Http;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>GET /api/orders/{orderNumber} — карточка заказа.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class GetOrderByNumberTests(DeliveryStackFixture stack)
{
    [Fact]
    public async Task GetOrder_ByExistingNumber_ReturnsOrderDetails()
    {
        var request = new CreateOrderRequestBuilder()
            .WithSenderCity("Москва")
            .WithSenderAddress("ул. Тверская, д. 1")
            .WithReceiverCity("Казань")
            .WithReceiverAddress("ул. Баумана, д. 5")
            .WithWeight(2.75m)
            .WithPickupDate(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)))
            .Build();
        var created = await stack.Api.CreateOrderAsync(request);

        var response = await stack.Api.SendGetOrderAsync(created.OrderNumber);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(created.OrderNumber, body.OrderNumber);
        Assert.Equal(request.SenderCity, body.SenderCity);
        Assert.Equal(request.SenderAddress, body.SenderAddress);
        Assert.Equal(request.ReceiverCity, body.ReceiverCity);
        Assert.Equal(request.ReceiverAddress, body.ReceiverAddress);
        Assert.Equal(request.Weight, body.Weight);
        Assert.Equal(request.PickupDate, body.PickupDate);
    }

    [Fact]
    public async Task GetOrder_ByUnknownNumber_Returns404WithOrderNotFoundCode()
    {
        var response = await stack.Api.SendGetOrderAsync("ORD-20200101-00000000AA");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Equal("ORDER_NOT_FOUND", body.ErrorCode);
    }

    [Theory]
    [InlineData("ORD-20260101-ABCDEF123")]    // 9 hex-символов
    [InlineData("ORD-20260101-ABCDEF12345")]  // 11 hex-символов
    [InlineData("ord-20260101-ABCDEF1234")]   // префикс в нижнем регистре
    [InlineData("ORD-20260101-abcdef1234")]   // hex в нижнем регистре
    [InlineData("ORD-2026010-ABCDEF1234")]    // дата не из 8 цифр
    [InlineData("ORD-20260101-ABCDEF123G")]   // не-hex символ
    [InlineData("12345")]
    public async Task GetOrder_ByInvalidNumber_Returns400WithInvalidOrderNumberCode(string orderNumber)
    {
        var response = await stack.Api.SendGetOrderAsync(orderNumber);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Equal("INVALID_ORDER_NUMBER", body.ErrorCode);
    }

    [Fact]
    public async Task GetOrder_ByExistingNumber_ResponseContainsCreatedAt()
    {
        var request = new CreateOrderRequestBuilder()
            .WithSenderCity("Москва")
            .WithSenderAddress("ул. Тверская, д. 1")
            .WithReceiverCity("Казань")
            .WithReceiverAddress("ул. Баумана, д. 5")
            .WithWeight(2.75m)
            .WithPickupDate(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)))
            .Build();
        var created = await stack.Api.CreateOrderAsync(request);

        var response = await stack.Api.SendGetOrderAsync(created.OrderNumber);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);

        Assert.NotEqual(default(DateTime), body.CreatedAt);
        Assert.Equal(DateTimeKind.Utc, body.CreatedAt.Kind);

        // Допуск на рассинхрон часов контейнера и хоста (как в DatabaseConstraintsTests).
        var now = DateTime.UtcNow;
        Assert.InRange(body.CreatedAt, now.AddHours(-1), now.AddHours(1));
    }

    [Fact]
    public async Task GetOrder_CreatedAtMatchesDatabaseRow()
    {
        var request = new CreateOrderRequestBuilder().WithWeight(3.5m).Build();
        var created = await stack.Api.CreateOrderAsync(request);

        var response = await stack.Api.SendGetOrderAsync(created.OrderNumber);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>(DeliveryApiClient.JsonOptions);

        var row = await stack.Db.FindByOrderNumberAsync(created.OrderNumber);

        Assert.NotNull(body);
        Assert.NotNull(row);
        Assert.Equal(row.CreatedAt, body.CreatedAt);
    }
}

using System.Net;
using System.Net.Http.Json;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Delivery.IntegrationTests.Http;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>POST /api/orders — ошибки валидации в едином формате API.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class CreateOrderValidationTests(DeliveryStackFixture stack)
{
    [Fact]
    public async Task CreateOrder_WithEmptySenderCity_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithSenderCity("").Build(), "senderCity");

    [Fact]
    public async Task CreateOrder_WithEmptyReceiverCity_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithReceiverCity("").Build(), "receiverCity");

    [Fact]
    public async Task CreateOrder_WithDigitsInSenderCity_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithSenderCity("Москва123").Build(), "senderCity");

    [Fact]
    public async Task CreateOrder_WithForbiddenCharactersInReceiverCity_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithReceiverCity("New York!").Build(), "receiverCity");

    [Fact]
    public async Task CreateOrder_WithSenderCityLongerThan100Chars_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithSenderCity(new string('а', 101)).Build(), "senderCity");

    [Fact]
    public async Task CreateOrder_WithSenderAddressShorterThan5Chars_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithSenderAddress("дом").Build(), "senderAddress");

    [Fact]
    public async Task CreateOrder_WithSenderAddressLongerThan200Chars_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithSenderAddress(new string('а', 201)).Build(), "senderAddress");

    [Fact]
    public async Task CreateOrder_WithForbiddenCharactersInReceiverAddress_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithReceiverAddress("ул. Ленина <b>5</b>").Build(), "receiverAddress");

    [Fact]
    public async Task CreateOrder_WithZeroWeight_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithWeight(0m).Build(), "weight");

    [Fact]
    public async Task CreateOrder_WithNegativeWeight_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithWeight(-1m).Build(), "weight");

    [Fact]
    public async Task CreateOrder_WithWeightAboveLimit_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder().WithWeight(10000.01m).Build(), "weight");

    [Fact]
    public async Task CreateOrder_WithPickupDateInThePast_Returns400WithErrorForField() =>
        await AssertRejectedAsync(
            new CreateOrderRequestBuilder()
                .WithPickupDate(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)))
                .Build(),
            "pickupDate");

    [Fact]
    public async Task CreateOrder_WithEmptyBody_Returns400InUnifiedErrorFormat()
    {
        var response = await stack.Api.SendCreateOrderRawAsync(string.Empty);

        await AssertUnifiedValidationErrorAsync(response);
    }

    [Fact]
    public async Task CreateOrder_WithWeightAsString_Returns400InUnifiedErrorFormat()
    {
        const string json = """
            {
              "senderCity": "Москва",
              "senderAddress": "ул. Тверская, д. 1",
              "receiverCity": "Казань",
              "receiverAddress": "ул. Баумана, д. 5",
              "weight": "abc",
              "pickupDate": "2026-09-01"
            }
            """;

        var response = await stack.Api.SendCreateOrderRawAsync(json);

        await AssertUnifiedValidationErrorAsync(response);
    }

    [Fact]
    public async Task CreateOrder_WithMissingRequiredField_Returns400InUnifiedErrorFormat()
    {
        const string json = """
            {
              "senderCity": "Москва",
              "senderAddress": "ул. Тверская, д. 1",
              "receiverCity": "Казань",
              "receiverAddress": "ул. Баумана, д. 5",
              "pickupDate": "2026-09-01"
            }
            """;

        var response = await stack.Api.SendCreateOrderRawAsync(json);

        await AssertUnifiedValidationErrorAsync(response);
    }

    private async Task AssertRejectedAsync(CreateOrderRequest request, string expectedField)
    {
        var response = await stack.Api.SendCreateOrderAsync(request);

        var body = await AssertUnifiedValidationErrorAsync(response);

        Assert.Contains(body.Errors!, error => error.Field == expectedField);
    }

    private static async Task<ApiErrorResponse> AssertUnifiedValidationErrorAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(DeliveryApiClient.JsonOptions);
        Assert.NotNull(body);
        Assert.Equal(400, body.StatusCode);
        Assert.Equal("VALIDATION_ERROR", body.ErrorCode);
        Assert.Equal("Validation failed.", body.Message);
        Assert.NotNull(body.Errors);
        Assert.NotEmpty(body.Errors);
        return body;
    }
}

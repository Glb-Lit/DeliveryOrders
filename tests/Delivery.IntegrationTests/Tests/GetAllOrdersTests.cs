using System.Globalization;
using System.Text.Json;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>GET /api/orders — список заказов.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class GetAllOrdersTests(DeliveryStackFixture stack)
{
    [Fact]
    public async Task GetAllOrders_WhenNoOrdersExist_ReturnsEmptyArray()
    {
        await stack.Db.TruncateOrdersAsync();

        var orders = await stack.Api.GetAllOrdersAsync();

        Assert.NotNull(orders);
        Assert.Empty(orders);
    }

    [Fact]
    public async Task GetAllOrders_AfterCreatingOrders_ReturnsAllOfThem()
    {
        await stack.Db.TruncateOrdersAsync();

        var createdNumbers = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            var created = await stack.Api.CreateOrderAsync(
                new CreateOrderRequestBuilder().WithWeight(i + 1m).Build());
            createdNumbers.Add(created.OrderNumber);
        }

        var orders = await stack.Api.GetAllOrdersAsync();

        Assert.Equal(3, orders.Count);
        Assert.All(createdNumbers, number => Assert.Contains(orders, o => o.OrderNumber == number));
    }

    [Fact]
    public async Task GetAllOrders_ReturnsNewestOrdersFirst()
    {
        await stack.Db.TruncateOrdersAsync();

        var first = await stack.Api.CreateOrderAsync(
            new CreateOrderRequestBuilder().WithWeight(1m).Build());
        await Task.Delay(50);
        var second = await stack.Api.CreateOrderAsync(
            new CreateOrderRequestBuilder().WithWeight(2m).Build());
        await Task.Delay(50);
        var third = await stack.Api.CreateOrderAsync(
            new CreateOrderRequestBuilder().WithWeight(3m).Build());

        var orders = await stack.Api.GetAllOrdersAsync();

        Assert.Equal(
            new[] { third.OrderNumber, second.OrderNumber, first.OrderNumber },
            orders.Select(o => o.OrderNumber).ToArray());
    }

    [Fact]
    public async Task GetAllOrders_DoesNotExposeInternalFields()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var rawJson = await stack.Api.GetAllOrdersRawAsync();

        using var document = JsonDocument.Parse(rawJson);
        var propertyNames = document.RootElement
            .EnumerateArray()
            .SelectMany(order => order.EnumerateObject())
            .Select(property => property.Name)
            .Distinct()
            .Order()
            .ToArray();

        Assert.Equal(
            new[]
            {
                "createdAt", "orderNumber", "pickupDate", "receiverAddress",
                "receiverCity", "senderAddress", "senderCity", "weight"
            },
            propertyNames);
    }

    [Fact]
    public async Task GetAllOrders_ResponseContainsCreatedAt_ForEachOrder()
    {
        await stack.Db.TruncateOrdersAsync();

        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().WithWeight(1m).Build());
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().WithWeight(2m).Build());

        var orders = await stack.Api.GetAllOrdersAsync();

        Assert.Equal(2, orders.Count);
        Assert.All(orders, order =>
        {
            Assert.NotEqual(default(DateTime), order.CreatedAt);
            Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        });
    }

    [Fact]
    public async Task GetAllOrders_CreatedAtSerializedAsIso8601WithUtcSuffix()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var rawJson = await stack.Api.GetAllOrdersRawAsync();

        using var document = JsonDocument.Parse(rawJson);
        var createdAtValue = document.RootElement[0].GetProperty("createdAt").GetString();

        Assert.NotNull(createdAtValue);
        Assert.EndsWith("Z", createdAtValue);

        var parsed = DateTime.Parse(
            createdAtValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        Assert.Equal(DateTimeKind.Utc, parsed.Kind);
    }

    [Fact]
    public async Task GetAllOrders_NewestOrderHasLargestCreatedAt()
    {
        await stack.Db.TruncateOrdersAsync();

        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().WithWeight(1m).Build());
        await Task.Delay(50);
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().WithWeight(2m).Build());
        await Task.Delay(50);
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().WithWeight(3m).Build());

        var orders = await stack.Api.GetAllOrdersAsync();

        Assert.Equal(3, orders.Count);
        for (var i = 0; i < orders.Count - 1; i++)
        {
            Assert.True(
                orders[i].CreatedAt >= orders[i + 1].CreatedAt,
                $"Orders are not sorted by CreatedAt descending at index {i}.");
        }
    }
}

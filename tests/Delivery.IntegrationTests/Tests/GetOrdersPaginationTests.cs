using System.Net;
using System.Text.Json;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>GET /api/orders — пагинация и список заказов.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class GetOrdersPaginationTests(DeliveryStackFixture stack)
{
    // ── Список заказов (базовые проверки, заменяют GetAllOrdersTests) ──

    [Fact]
    public async Task GetOrders_WhenNoOrdersExist_ReturnsEmptyPage()
    {
        await stack.Db.TruncateOrdersAsync();

        var result = await stack.Api.GetOrdersPagedAsync();

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.Equal(1, result.Page);
    }

    [Fact]
    public async Task GetOrders_AfterCreatingOrders_ReturnsAllInItems()
    {
        await stack.Db.TruncateOrdersAsync();

        var createdNumbers = new List<string>();
        for (var i = 0; i < 3; i++)
        {
            var created = await stack.Api.CreateOrderAsync(
                new CreateOrderRequestBuilder().WithWeight(i + 1m).Build());
            createdNumbers.Add(created.OrderNumber);
        }

        var result = await stack.Api.GetOrdersPagedAsync();

        Assert.Equal(3, result.Items.Count);
        Assert.Equal(3, result.TotalCount);
        Assert.All(createdNumbers, number => Assert.Contains(result.Items, o => o.OrderNumber == number));
    }

    [Fact]
    public async Task GetOrders_ReturnsNewestOrdersFirst()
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

        var result = await stack.Api.GetOrdersPagedAsync();

        Assert.Equal(
            new[] { third.OrderNumber, second.OrderNumber, first.OrderNumber },
            result.Items.Select(o => o.OrderNumber).ToArray());
    }

    [Fact]
    public async Task GetOrders_DoesNotExposeInternalFields()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var rawJson = await stack.Api.GetAllOrdersRawAsync();

        using var document = JsonDocument.Parse(rawJson);
        var itemsArray = document.RootElement.GetProperty("items");
        var propertyNames = itemsArray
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

    // ── Пагинация: корректные сценарии ──

    [Fact]
    public async Task GetOrders_DefaultPagination_ReturnsFirstPageWithDefaultPageSize()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(25);

        var result = await stack.Api.GetOrdersPagedAsync();

        Assert.Equal(20, result.Items.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(1, result.Page);
        Assert.Equal(20, result.PageSize);
    }

    [Fact]
    public async Task GetOrders_FirstPage_ReturnsOnlyRequestedCount()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(30);

        var result = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 10);

        Assert.Equal(10, result.Items.Count);
        Assert.Equal(30, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
    }

    [Fact]
    public async Task GetOrders_SecondPage_ReturnsCorrectRecords()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(30);

        var page1 = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 10);
        var page2 = await stack.Api.GetOrdersPagedAsync(page: 2, pageSize: 10);

        Assert.Equal(10, page2.Items.Count);
        Assert.Equal(2, page2.Page);

        var page1Numbers = page1.Items.Select(o => o.OrderNumber).ToHashSet();
        var page2Numbers = page2.Items.Select(o => o.OrderNumber).ToHashSet();
        Assert.Empty(page1Numbers.Intersect(page2Numbers));

        var allItems = page1.Items.Concat(page2.Items).ToList();
        var allPage = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 20);
        Assert.Equal(
            allPage.Items.Select(o => o.OrderNumber).ToArray(),
            allItems.Select(o => o.OrderNumber).ToArray());
    }

    [Fact]
    public async Task GetOrders_LastPage_ReturnsRemainder()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(25);

        var result = await stack.Api.GetOrdersPagedAsync(page: 3, pageSize: 10);

        Assert.Equal(5, result.Items.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task GetOrders_TotalPagesRoundsUp()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(21);

        var result = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 10);

        Assert.Equal(3, result.TotalPages);
        Assert.Equal(21, result.TotalCount);
    }

    [Fact]
    public async Task GetOrders_OrderingPreservedAcrossPages()
    {
        await stack.Db.TruncateOrdersAsync();

        var createdNumbers = new List<string>();
        for (var i = 0; i < 15; i++)
        {
            var created = await stack.Api.CreateOrderAsync(
                new CreateOrderRequestBuilder().WithWeight(i + 1m).Build());
            createdNumbers.Add(created.OrderNumber);
            await Task.Delay(20);
        }

        var page1 = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 5);
        var page2 = await stack.Api.GetOrdersPagedAsync(page: 2, pageSize: 5);
        var page3 = await stack.Api.GetOrdersPagedAsync(page: 3, pageSize: 5);

        var allReturned = page1.Items
            .Concat(page2.Items)
            .Concat(page3.Items)
            .Select(o => o.OrderNumber)
            .ToArray();

        var expectedOrder = createdNumbers.AsEnumerable().Reverse().ToArray();
        Assert.Equal(expectedOrder, allReturned);
    }

    [Fact]
    public async Task GetOrders_PageBeyondRange_ReturnsEmptyItemsWithCorrectMetadata()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(5);

        var result = await stack.Api.GetOrdersPagedAsync(page: 100, pageSize: 10);

        Assert.Empty(result.Items);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(100, result.Page);
    }

    // ── Пагинация: валидация и нормализация ──

    [Fact]
    public async Task GetOrders_PageLessThanOne_NormalizedToOne()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(3);

        var result = await stack.Api.GetOrdersPagedAsync(page: 0, pageSize: 10);

        Assert.Equal(1, result.Page);
        Assert.Equal(3, result.Items.Count);
    }

    [Fact]
    public async Task GetOrders_NegativePage_NormalizedToOne()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(3);

        var result = await stack.Api.GetOrdersPagedAsync(page: -1, pageSize: 10);

        Assert.Equal(1, result.Page);
        Assert.Equal(3, result.Items.Count);
    }

    [Fact]
    public async Task GetOrders_PageSizeZero_NormalizedToOne()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(5);

        var result = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 0);

        Assert.Equal(1, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal(5, result.TotalCount);
    }

    [Fact]
    public async Task GetOrders_ExcessivePageSize_CappedAt100()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.InsertOrdersAsync(5);

        var result = await stack.Api.GetOrdersPagedAsync(page: 1, pageSize: 10000);

        Assert.Equal(100, result.PageSize);
        Assert.Equal(5, result.Items.Count);
    }

    [Fact]
    public async Task GetOrders_NonNumericPage_Returns400()
    {
        using var client = new HttpClient { BaseAddress = new Uri(TestEnvironment.ApiBaseUrl) };
        var response = await client.GetAsync("/api/orders?page=abc");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

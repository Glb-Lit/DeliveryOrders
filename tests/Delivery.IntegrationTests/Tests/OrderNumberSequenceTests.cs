using System.Text.RegularExpressions;
using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

[Collection(DeliveryStackCollection.Name)]
public sealed class OrderNumberSequenceTests(DeliveryStackFixture stack)
{
    private static readonly Regex OrderNumberPattern =
        new(@"^ORD-\d+$", RegexOptions.Compiled);

    [Fact]
    public async Task CreateOrder_ProducesOrderNumberInSequenceFormat()
    {
        var created = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        Assert.Matches(OrderNumberPattern, created.OrderNumber);
    }

    [Fact]
    public async Task CreateOrder_SequentialCreations_ProduceDifferentIncrementingNumbers()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.ResetOrderNumberSequenceAsync();

        var first = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());
        var second = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());
        var third = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        Assert.Equal("ORD-1", first.OrderNumber);
        Assert.Equal("ORD-2", second.OrderNumber);
        Assert.Equal("ORD-3", third.OrderNumber);
    }

    [Fact]
    public async Task CreateOrder_ConcurrentRequests_ProduceUniqueNumbers()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.ResetOrderNumberSequenceAsync();

        var tasks = Enumerable.Range(0, 10)
            .Select(_ => stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build()))
            .ToArray();

        var results = await Task.WhenAll(tasks);

        var orderNumbers = results.Select(r => r.OrderNumber).ToArray();
        Assert.Equal(10, orderNumbers.Distinct().Count());

        foreach (var orderNumber in orderNumbers)
        {
            Assert.Matches(OrderNumberPattern, orderNumber);
        }
    }

    [Fact]
    public async Task CreateOrder_OrderNumberIsStoredInDatabase()
    {
        await stack.Db.TruncateOrdersAsync();
        await stack.Db.ResetOrderNumberSequenceAsync();

        var created = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var row = await stack.Db.FindByOrderNumberAsync(created.OrderNumber);

        Assert.NotNull(row);
        Assert.Equal("ORD-1", row.OrderNumber);
    }

    [Fact]
    public async Task OrderNumberSequence_ExistsInDatabase()
    {
        const string sql = """
            SELECT COUNT(*) FROM information_schema.sequences
            WHERE sequence_name = 'order_number_seq'
            """;

        var result = await stack.Db.ExecuteScalarAsync(sql);

        Assert.Equal(1L, Convert.ToInt64(result));
    }
}

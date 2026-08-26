using Delivery.IntegrationTests.Builders;
using Delivery.IntegrationTests.Fixtures;
using Npgsql;
using Xunit;

namespace Delivery.IntegrationTests.Tests;

/// <summary>Проверки поведения схемы БД, недоступные через HTTP.</summary>
[Collection(DeliveryStackCollection.Name)]
public sealed class DatabaseConstraintsTests(DeliveryStackFixture stack)
{
    [Fact]
    public async Task CreatedOrder_GetsIdAndCreatedAtGeneratedByDatabase()
    {
        await stack.Db.TruncateOrdersAsync();

        var created = await stack.Api.CreateOrderAsync(
            new CreateOrderRequestBuilder().WithWeight(1234.56789m).Build());

        var row = await stack.Db.FindByOrderNumberAsync(created.OrderNumber);

        Assert.NotNull(row);
        Assert.NotEqual(Guid.Empty, row.Id);

        // Допуск на рассинхрон часов контейнера и хоста.
        var now = DateTime.UtcNow;
        Assert.InRange(row.CreatedAt, now.AddHours(-1), now.AddHours(1));

        Assert.Equal(1234.56789m, row.Weight);
        Assert.Equal(created.SenderCity, row.SenderCity);
        Assert.Equal(created.PickupDate, row.PickupDate);
    }

    [Fact]
    public async Task OrderNumberUniqueConstraint_RejectsDuplicateInsert()
    {
        await stack.Db.TruncateOrdersAsync();

        var created = await stack.Api.CreateOrderAsync(new CreateOrderRequestBuilder().Build());

        var exception = await Assert.ThrowsAsync<PostgresException>(
            () => stack.Db.InsertOrderAsync(created.OrderNumber));

        Assert.Equal("23505", exception.SqlState);
    }
}

using Xunit;

namespace Delivery.IntegrationTests.Fixtures;

/// <summary>
/// Все классы тестов входят в одну коллекцию и выполняются последовательно
/// относительно друг друга, т.к. используют общую тестовую БД.
/// </summary>
[CollectionDefinition(Name)]
public sealed class DeliveryStackCollection : ICollectionFixture<DeliveryStackFixture>
{
    public const string Name = "DeliveryStack";
}

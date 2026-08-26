using Delivery.IntegrationTests.Database;
using Delivery.IntegrationTests.Http;
using Xunit;

namespace Delivery.IntegrationTests.Fixtures;

/// <summary>
/// Создаётся один раз на коллекцию тестов. Ожидает готовности API и PostgreSQL,
/// поднятых в docker compose (docker-compose.yml + docker-compose.test.yml).
/// </summary>
public sealed class DeliveryStackFixture : IAsyncLifetime
{
    private static readonly TimeSpan ReadinessTimeout = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    public DeliveryApiClient Api { get; }

    public OrdersDb Db { get; }

    public DeliveryStackFixture()
    {
        Api = new DeliveryApiClient(TestEnvironment.ApiBaseUrl);
        Db = new OrdersDb(TestEnvironment.DatabaseConnectionString);
    }

    public async Task InitializeAsync()
    {
        await WaitUntilStackIsReadyAsync();
    }

    public Task DisposeAsync()
    {
        Api.Dispose();
        return Task.CompletedTask;
    }

    private async Task WaitUntilStackIsReadyAsync()
    {
        var deadline = DateTime.UtcNow + ReadinessTimeout;
        var apiReady = false;
        var dbReady = false;

        while (DateTime.UtcNow < deadline)
        {
            try
            {
                apiReady = await Api.IsReadyAsync();
            }
            catch (HttpRequestException)
            {
                apiReady = false;
            }

            dbReady = await Db.TryConnectAsync();

            if (apiReady && dbReady)
            {
                return;
            }

            await Task.Delay(PollInterval);
        }

        throw new InvalidOperationException(
            $"The delivery test stack did not become ready within {ReadinessTimeout.TotalMinutes:0} minutes. " +
            $"API ({TestEnvironment.ApiBaseUrl}): {(apiReady ? "ready" : "not responding")}; " +
            $"Database: {(dbReady ? "ready" : "not responding")}. " +
            "Start the stack before running tests:\n" +
            "docker compose -f docker-compose.yml -f docker-compose.test.yml -p delivery-tests up -d --build postgres migration backend");
    }
}

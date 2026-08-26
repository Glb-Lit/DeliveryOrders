namespace Delivery.IntegrationTests;

/// <summary>
/// Адреса тестовой инфраструктуры. Значения по умолчанию соответствуют
/// docker-compose.test.yml; переопределяются переменными окружения для CI.
/// </summary>
public static class TestEnvironment
{
    private const string DefaultApiBaseUrl = "http://localhost:8080";

    private const string DefaultDatabaseConnectionString =
        "Host=localhost;Port=5433;Database=delivery;Username=delivery_user;Password=delivery_password";

    public static string ApiBaseUrl =>
        GetVariable("DELIVERY_TESTS_API_BASE_URL", DefaultApiBaseUrl).TrimEnd('/');

    public static string DatabaseConnectionString =>
        GetVariable("DELIVERY_TESTS_DB_CONNECTION", DefaultDatabaseConnectionString);

    private static string GetVariable(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
            ? value
            : fallback;
}

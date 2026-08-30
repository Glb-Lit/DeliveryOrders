using Npgsql;

namespace Delivery.IntegrationTests.Database;

public sealed record OrderRow(
    Guid Id,
    string OrderNumber,
    string SenderCity,
    string SenderAddress,
    string ReceiverCity,
    string ReceiverAddress,
    decimal Weight,
    DateOnly PickupDate,
    DateTime CreatedAt);

/// <summary>
/// Прямой доступ к тестовой PostgreSQL в обход API: очистка данных
/// и проверки ограничений на уровне схемы.
/// </summary>
public sealed class OrdersDb
{
    private readonly string _connectionString;

    public OrdersDb(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<bool> TryConnectAsync()
    {
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            return true;
        }
        catch (NpgsqlException)
        {
            return false;
        }
    }

    public async Task TruncateOrdersAsync()
    {
        const string sql = """TRUNCATE TABLE "Orders" """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<OrderRow?> FindByOrderNumberAsync(string orderNumber)
    {
        const string sql = """
            SELECT "Id", "OrderNumber", "SenderCity", "SenderAddress",
                   "ReceiverCity", "ReceiverAddress", "Weight", "PickupDate", "CreatedAt"
            FROM "Orders"
            WHERE "OrderNumber" = @orderNumber
            """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("orderNumber", orderNumber);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new OrderRow(
            reader.GetGuid(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetDecimal(6),
            reader.GetFieldValue<DateOnly>(7),
            reader.GetFieldValue<DateTime>(8));
    }

    /// <summary>Прямая вставка заказа с заданным номером (Id/CreatedAt — значениями БД по умолчанию).</summary>
    public async Task InsertOrderAsync(string orderNumber, decimal weight = 1m)
    {
        const string sql = """
            INSERT INTO "Orders" ("OrderNumber", "SenderCity", "SenderAddress",
                                  "ReceiverCity", "ReceiverAddress", "Weight", "PickupDate")
            VALUES (@orderNumber, 'Москва', 'ул. Тверская, д. 1',
                    'Казань', 'ул. Баумана, д. 5', @weight, CURRENT_DATE)
            """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("orderNumber", orderNumber);
        command.Parameters.AddWithValue("weight", weight);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>Сбрасывает последовательность order_number_seq к начальному значению.</summary>
    public async Task ResetOrderNumberSequenceAsync()
    {
        const string sql = "ALTER SEQUENCE order_number_seq RESTART WITH 1";

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>Массовая вставка N заказов с уникальными номерами (для тестов пагинации).</summary>
    public async Task<List<string>> InsertOrdersAsync(int count)
    {
        var numbers = new List<string>(count);

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        for (var i = 0; i < count; i++)
        {
            var number = $"BULK-{i:D6}";
            numbers.Add(number);

            await using var command = new NpgsqlCommand("""
                INSERT INTO "Orders" ("OrderNumber", "SenderCity", "SenderAddress",
                                      "ReceiverCity", "ReceiverAddress", "Weight", "PickupDate")
                VALUES (@orderNumber, 'Москва', 'ул. Тверская, д. 1',
                        'Казань', 'ул. Баумана, д. 5', 1.0, CURRENT_DATE)
                """, connection);
            command.Parameters.AddWithValue("orderNumber", number);
            await command.ExecuteNonQueryAsync();
        }

        return numbers;
    }

    public async Task<object?> ExecuteScalarAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }
}

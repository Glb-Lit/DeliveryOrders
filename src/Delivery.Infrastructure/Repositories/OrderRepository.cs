using Delivery.Core;
using Delivery.Core.Entities;
using Delivery.Core.Interfaces;
using Delivery.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

namespace Delivery.Infrastructure.Repositories;

public class OrderRepository(ApplicationDbContext dbContext) : IOrderRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Order> InsertAsync(Order order, CancellationToken ct = default)
    {
        var connection = (NpgsqlConnection)_dbContext.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync(ct);

        await using var command = new NpgsqlCommand(
            "SELECT * FROM insert_order($1, $2, $3, $4, $5, $6)", connection);

        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Text,
            Value = order.SenderCity
        });
        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Text,
            Value = order.SenderAddress
        });
        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Text,
            Value = order.ReceiverCity
        });
        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Text,
            Value = order.ReceiverAddress
        });
        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Numeric,
            Value = order.Weight
        });
        command.Parameters.Add(new NpgsqlParameter
        {
            NpgsqlDbType = NpgsqlDbType.Date,
            Value = order.PickupDate.ToDateTime(TimeOnly.MinValue)
        });

        await using var reader = await command.ExecuteReaderAsync(ct);
        await reader.ReadAsync(ct);

        order.Id = reader.GetGuid(0);
        order.CreatedAt = reader.GetDateTime(1);
        order.OrderNumber = reader.GetString(2);

        return order;
    }

    public async Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Order>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
    {
        return await _dbContext.Orders
            .FirstOrDefaultAsync(order => order.OrderNumber == orderNumber, ct);
    }
}

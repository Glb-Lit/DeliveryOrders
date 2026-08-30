namespace Delivery.IntegrationTests.Http;

/// <summary>Запрос на создание заказа (контракт POST /api/orders).</summary>
public sealed class CreateOrderRequest
{
    public string SenderCity { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;
    public string ReceiverCity { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public DateOnly PickupDate { get; set; }
}

/// <summary>Ответ API по заказу (контракт GET/POST /api/orders).</summary>
public sealed class OrderResponse
{
    public string OrderNumber { get; set; } = string.Empty;
    public string SenderCity { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;
    public string ReceiverCity { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public DateOnly PickupDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Пагинированный ответ GET /api/orders.</summary>
public sealed class PagedOrderResponse
{
    public List<OrderResponse> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

/// <summary>Единый контракт ошибок приложения.</summary>
public sealed class ApiErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public List<ApiErrorField>? Errors { get; set; }
}

public sealed class ApiErrorField
{
    public string Field { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

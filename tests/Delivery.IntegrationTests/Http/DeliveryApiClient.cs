using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Delivery.IntegrationTests.Http;

/// <summary>
/// Типизированный клиент поверх Delivery Orders API.
/// Методы Send* возвращают сырое HttpResponseMessage для проверок кодов и заголовков,
/// остальные методы — удобные обёртки для подготовки данных в тестах.
/// </summary>
public sealed class DeliveryApiClient : IDisposable
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public DeliveryApiClient(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<bool> IsReadyAsync()
    {
        using var response = await _httpClient.GetAsync("/api/orders");
        return response.IsSuccessStatusCode;
    }

    public Task<HttpResponseMessage> SendCreateOrderAsync(CreateOrderRequest request) =>
        _httpClient.PostAsJsonAsync("/api/orders", request, JsonOptions);

    public Task<HttpResponseMessage> SendCreateOrderRawAsync(string json) =>
        _httpClient.PostAsync("/api/orders", new StringContent(json, Encoding.UTF8, "application/json"));

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var response = await SendCreateOrderAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Order creation failed with status {(int)response.StatusCode}: {error}");
        }

        return (await response.Content.ReadFromJsonAsync<OrderResponse>(JsonOptions))!;
    }

    public Task<HttpResponseMessage> SendGetAllOrdersAsync() =>
        _httpClient.GetAsync("/api/orders");

    public Task<HttpResponseMessage> SendGetOrdersPagedAsync(int page, int pageSize) =>
        _httpClient.GetAsync($"/api/orders?page={page}&pageSize={pageSize}");

    public async Task<PagedOrderResponse> GetOrdersPagedAsync(int page = 1, int pageSize = 20)
    {
        var response = await SendGetOrdersPagedAsync(page, pageSize);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<PagedOrderResponse>(JsonOptions))!;
    }

    public async Task<string> GetAllOrdersRawAsync()
    {
        var response = await SendGetAllOrdersAsync();
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    public Task<HttpResponseMessage> SendGetOrderAsync(string orderNumber) =>
        _httpClient.GetAsync($"/api/orders/{orderNumber}");

    public void Dispose() => _httpClient.Dispose();
}

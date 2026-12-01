using System.Net.Http.Json;
using System.Text.Json;
using Magazyn.Client.Models;

namespace Magazyn.Client.Services;

/// <summary>Klient HTTP komunikujący się z serwerem Magazyn.Server.</summary>
public class ApiClient : IDisposable
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    /// <summary>Sprawdza połączenie z serwerem (GET /).</summary>
    public async Task<ApiResult<string>> CheckHealthAsync()
    {
        try
        {
            var response = await _http.GetAsync("");
            var text = await response.Content.ReadAsStringAsync();
            return response.IsSuccessStatusCode
                ? ApiResult<string>.Ok(text)
                : ApiResult<string>.Fail($"Błąd serwera ({(int)response.StatusCode}): {text}");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<string>.Fail($"Brak połączenia z serwerem ({_http.BaseAddress}): {ex.Message}");
        }
    }

    public Task<ApiResult<List<MaterialDto>>> GetMaterialsAsync() =>
        GetAsync<List<MaterialDto>>("api/materials");

    public Task<ApiResult<MaterialDto>> GetMaterialAsync(int id) =>
        GetAsync<MaterialDto>($"api/materials/{id}");

    public Task<ApiResult<List<MaterialDto>>> GetLowMaterialsAsync() =>
        GetAsync<List<MaterialDto>>("api/materials/low");

    public Task<ApiResult<MaterialDto>> CreateMaterialAsync(MaterialRequest request) =>
        PostAsync<MaterialRequest, MaterialDto>("api/materials", request);

    public Task<ApiResult<MaterialDto>> UpdateMaterialAsync(int id, MaterialRequest request) =>
        PutAsync<MaterialRequest, MaterialDto>($"api/materials/{id}", request);

    public Task<ApiResult<bool>> DeleteMaterialAsync(int id) =>
        DeleteAsync($"api/materials/{id}");

    public Task<ApiResult<List<OrderDto>>> GetOrdersAsync() =>
        GetAsync<List<OrderDto>>("api/orders");

    public Task<ApiResult<OrderDto>> CreateOrderAsync(OrderRequest request) =>
        PostAsync<OrderRequest, OrderDto>("api/orders", request);

    public Task<ApiResult<OrderDto>> UpdateOrderStatusAsync(int id, string status) =>
        PutAsync<OrderStatusRequest, OrderDto>($"api/orders/{id}/status", new OrderStatusRequest(status));

    public Task<ApiResult<bool>> DeleteOrderAsync(int id) =>
        DeleteAsync($"api/orders/{id}");

    protected async Task<ApiResult<T>> GetAsync<T>(string path) =>
        await SendAsync<T>(() => _http.GetAsync(path));

    protected async Task<ApiResult<T>> PostAsync<TReq, T>(string path, TReq body) =>
        await SendAsync<T>(() => _http.PostAsJsonAsync(path, body));

    protected async Task<ApiResult<T>> PutAsync<TReq, T>(string path, TReq body) =>
        await SendAsync<T>(() => _http.PutAsJsonAsync(path, body));

    protected async Task<ApiResult<bool>> DeleteAsync(string path)
    {
        try
        {
            var response = await _http.DeleteAsync(path);
            if (response.IsSuccessStatusCode)
            {
                return ApiResult<bool>.Ok(true);
            }
            return ApiResult<bool>.Fail(await ExtractErrorAsync(response));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<bool>.Fail($"Błąd połączenia z serwerem: {ex.Message}");
        }
    }

    private async Task<ApiResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> call)
    {
        try
        {
            var response = await call();
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
                return data is not null
                    ? ApiResult<T>.Ok(data)
                    : ApiResult<T>.Fail("Serwer zwrócił pustą odpowiedź.");
            }
            return ApiResult<T>.Fail(await ExtractErrorAsync(response));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<T>.Fail($"Błąd połączenia z serwerem: {ex.Message}");
        }
    }

    private static async Task<string> ExtractErrorAsync(HttpResponseMessage response)
    {
        var raw = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.TryGetProperty("error", out var err))
                {
                    return $"Błąd {(int)response.StatusCode}: {err.GetString()}";
                }
            }
            catch (JsonException)
            {
                // Jeśli serwer nie zwrócił JSON-a, pokażemy surową treść.
            }
            return $"Błąd {(int)response.StatusCode}: {raw}";
        }
        return $"Błąd HTTP {(int)response.StatusCode} ({response.ReasonPhrase})";
    }

    public void Dispose() => _http.Dispose();
}

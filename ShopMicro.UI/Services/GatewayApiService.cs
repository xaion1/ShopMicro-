using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ShopMicro.WebUI.Services;

public class GatewayApiService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public GatewayApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AttachToken()
    {
        var token = _httpContextAccessor.HttpContext?.Request.Cookies["jwt_token"];
        _httpClient.DefaultRequestHeaders.Authorization =
            string.IsNullOrEmpty(token) ? null : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        AttachToken();
        var response = await _httpClient.GetAsync(endpoint);
        var json = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"STATUS: {response.StatusCode} - {endpoint}");
        Console.WriteLine($"BODY: {json}");

        if (!response.IsSuccessStatusCode) return default;
        return JsonSerializer.Deserialize<T>(json, _jsonOptions);
    }

    public async Task<(bool Success, T? Data, string? Error)> PostAsync<T>(string endpoint, object body)
    {
        AttachToken();
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(endpoint, content);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (false, default, json);

        var data = JsonSerializer.Deserialize<T>(json, _jsonOptions);
        return (true, data, null);
    }

    public async Task<bool> PutAsync(string endpoint, object body)
    {
        AttachToken();
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync(endpoint, content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(string endpoint)
    {
        AttachToken();
        var response = await _httpClient.DeleteAsync(endpoint);
        return response.IsSuccessStatusCode;
    }
}
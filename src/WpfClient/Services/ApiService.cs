using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using WpfClient.Models;

namespace WpfClient.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private string? _token;

    public string? Token => _token;

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000")
        };
    }

    public void SetToken(string? token)
    {
        _token = token;
        _httpClient.DefaultRequestHeaders.Authorization = token != null
            ? new AuthenticationHeaderValue("Bearer", token)
            : null;
    }

    public async Task<AuthResult> RegisterAsync(string name, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/register", new { name, password });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResult>())!;
    }

    public async Task<AuthResult> LoginAsync(string name, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/auth/login", new { name, password });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AuthResult>())!;
    }

    public async Task LogoutAsync()
    {
        await _httpClient.PostAsync("/api/auth/logout", null);
        SetToken(null);
    }

    public async Task<List<CurrencyModel>> GetAllCurrenciesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CurrencyModel>>("/api/currencies")
               ?? new List<CurrencyModel>();
    }

    public async Task<List<CurrencyModel>> GetMyCurrenciesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CurrencyModel>>("/api/currencies/my")
               ?? new List<CurrencyModel>();
    }

    public async Task<List<int>> GetFavoritesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<int>>("/api/favorites")
               ?? new List<int>();
    }

    public async Task AddFavoriteAsync(int currencyId)
    {
        var response = await _httpClient.PostAsync($"/api/favorites/{currencyId}", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveFavoriteAsync(int currencyId)
    {
        var response = await _httpClient.DeleteAsync($"/api/favorites/{currencyId}");
        response.EnsureSuccessStatusCode();
    }
}

using System.Net.Http;
using System.Text.Json;
using Refit;
using WpfClient.Api;
using WpfClient.Models;

namespace WpfClient.Services;

public class ApiService
{
    private readonly IApiClient _api;
    private readonly TokenStore _tokenStore;

    public string? Token => _tokenStore.Token;

    public ApiService()
    {
        _tokenStore = new TokenStore();

        var httpClient = new HttpClient(new AuthHeaderHandler(_tokenStore))
        {
            BaseAddress = new Uri("http://localhost:5000")
        };

        _api = RestService.For<IApiClient>(
            httpClient,
            new RefitSettings
            {
                ContentSerializer = new SystemTextJsonContentSerializer(
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    })
            });
    }

    public void SetToken(string? token) => _tokenStore.Token = token;

    public Task<AuthResult> RegisterAsync(string name, string password)
        => _api.RegisterAsync(new AuthRequest(name, password));

    public Task<AuthResult> LoginAsync(string name, string password)
        => _api.LoginAsync(new AuthRequest(name, password));

    public async Task LogoutAsync()
    {
        try { await _api.LogoutAsync(); } catch { }
        SetToken(null);
    }

    public Task<List<CurrencyModel>> GetAllCurrenciesAsync()
        => _api.GetAllCurrenciesAsync();

    public Task<List<CurrencyModel>> GetMyCurrenciesAsync()
        => _api.GetMyCurrenciesAsync();

    public Task<List<int>> GetFavoritesAsync()
        => _api.GetFavoritesAsync();

    public Task AddFavoriteAsync(int currencyId)
        => _api.AddFavoriteAsync(currencyId);

    public Task RemoveFavoriteAsync(int currencyId)
        => _api.RemoveFavoriteAsync(currencyId);
}

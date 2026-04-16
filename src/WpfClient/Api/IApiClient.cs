using Refit;
using WpfClient.Models;

namespace WpfClient.Api;

public interface IApiClient
{
    [Post("/api/auth/register")]
    Task<AuthResult> RegisterAsync([Body] AuthRequest request);

    [Post("/api/auth/login")]
    Task<AuthResult> LoginAsync([Body] AuthRequest request);

    [Post("/api/auth/logout")]
    Task LogoutAsync();

    [Get("/api/currencies")]
    Task<List<CurrencyModel>> GetAllCurrenciesAsync();

    [Get("/api/currencies/my")]
    Task<List<CurrencyModel>> GetMyCurrenciesAsync();

    [Get("/api/favorites")]
    Task<List<int>> GetFavoritesAsync();

    [Post("/api/favorites/{currencyId}")]
    Task AddFavoriteAsync(int currencyId);

    [Delete("/api/favorites/{currencyId}")]
    Task RemoveFavoriteAsync(int currencyId);
}

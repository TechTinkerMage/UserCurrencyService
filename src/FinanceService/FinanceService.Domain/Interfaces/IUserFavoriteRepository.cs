namespace FinanceService.Domain.Interfaces;

public interface IUserFavoriteRepository
{
    Task<List<int>> GetFavoriteCurrencyIdsAsync(int userId);
}

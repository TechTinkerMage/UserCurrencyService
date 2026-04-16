using UserService.Domain.Entities;

namespace UserService.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByNameAsync(string name);
    Task<User> CreateAsync(User user);
    Task<List<UserFavoriteCurrency>> GetFavoritesAsync(int userId);
    Task AddFavoriteAsync(int userId, int currencyId);
    Task RemoveFavoriteAsync(int userId, int currencyId);
}

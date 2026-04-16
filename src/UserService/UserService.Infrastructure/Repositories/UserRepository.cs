using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;
using UserService.Infrastructure.Data;

namespace UserService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;

    public UserRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByNameAsync(string name)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Name == name);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<List<UserFavoriteCurrency>> GetFavoritesAsync(int userId)
    {
        return await _context.UserFavoriteCurrencies
            .Where(f => f.UserId == userId)
            .ToListAsync();
    }

    public async Task AddFavoriteAsync(int userId, int currencyId)
    {
        var exists = await _context.UserFavoriteCurrencies
            .AnyAsync(f => f.UserId == userId && f.CurrencyId == currencyId);

        if (!exists)
        {
            _context.UserFavoriteCurrencies.Add(new UserFavoriteCurrency
            {
                UserId = userId,
                CurrencyId = currencyId
            });
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveFavoriteAsync(int userId, int currencyId)
    {
        var favorite = await _context.UserFavoriteCurrencies
            .FirstOrDefaultAsync(f => f.UserId == userId && f.CurrencyId == currencyId);

        if (favorite != null)
        {
            _context.UserFavoriteCurrencies.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }
}

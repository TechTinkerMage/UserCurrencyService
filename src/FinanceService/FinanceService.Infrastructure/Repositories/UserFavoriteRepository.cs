using FinanceService.Domain.Interfaces;
using FinanceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Repositories;

public class UserFavoriteRepository : IUserFavoriteRepository
{
    private readonly FinanceDbContext _context;

    public UserFavoriteRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<List<int>> GetFavoriteCurrencyIdsAsync(int userId)
    {
        return await _context.UserFavoriteCurrencies
            .Where(f => f.UserId == userId)
            .Select(f => f.CurrencyId)
            .ToListAsync();
    }
}

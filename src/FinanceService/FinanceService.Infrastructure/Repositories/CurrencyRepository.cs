using FinanceService.Domain.Entities;
using FinanceService.Domain.Interfaces;
using FinanceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly FinanceDbContext _context;

    public CurrencyRepository(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<List<Currency>> GetAllAsync()
    {
        return await _context.Currencies.OrderBy(c => c.CharCode).ToListAsync();
    }

    public async Task<List<Currency>> GetByIdsAsync(List<int> ids)
    {
        return await _context.Currencies
            .Where(c => ids.Contains(c.Id))
            .OrderBy(c => c.CharCode)
            .ToListAsync();
    }
}

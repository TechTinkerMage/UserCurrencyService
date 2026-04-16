using FinanceService.Domain.Entities;

namespace FinanceService.Domain.Interfaces;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAllAsync();
    Task<List<Currency>> GetByIdsAsync(List<int> ids);
}

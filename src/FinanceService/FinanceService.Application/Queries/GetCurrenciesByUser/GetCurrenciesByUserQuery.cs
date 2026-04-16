using FinanceService.Application.DTOs;
using FinanceService.Domain.Interfaces;
using MediatR;

namespace FinanceService.Application.Queries.GetCurrenciesByUser;

public record GetCurrenciesByUserQuery(int UserId) : IRequest<List<CurrencyDto>>;

public class GetCurrenciesByUserHandler : IRequestHandler<GetCurrenciesByUserQuery, List<CurrencyDto>>
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IUserFavoriteRepository _userFavoriteRepository;

    public GetCurrenciesByUserHandler(
        ICurrencyRepository currencyRepository,
        IUserFavoriteRepository userFavoriteRepository)
    {
        _currencyRepository = currencyRepository;
        _userFavoriteRepository = userFavoriteRepository;
    }

    public async Task<List<CurrencyDto>> Handle(
        GetCurrenciesByUserQuery request,
        CancellationToken cancellationToken)
    {
        var favoriteIds = await _userFavoriteRepository
            .GetFavoriteCurrencyIdsAsync(request.UserId);
        if (favoriteIds.Count == 0)
            return new List<CurrencyDto>();

        var currencies = await _currencyRepository.GetByIdsAsync(favoriteIds);
        return currencies
            .Select(c => new CurrencyDto(
                Id: c.Id,
                CharCode: c.CharCode,
                Name: c.Name,
                Rate: c.Rate,
                Nominal: c.Nominal))
            .ToList();
    }
}

using FinanceService.Application.DTOs;
using FinanceService.Domain.Interfaces;
using MediatR;

namespace FinanceService.Application.Queries.GetAllCurrencies;

public record GetAllCurrenciesQuery : IRequest<List<CurrencyDto>>;

public class GetAllCurrenciesHandler : IRequestHandler<GetAllCurrenciesQuery, List<CurrencyDto>>
{
    private readonly ICurrencyRepository _currencyRepository;

    public GetAllCurrenciesHandler(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<List<CurrencyDto>> Handle(
        GetAllCurrenciesQuery request,
        CancellationToken cancellationToken)
    {
        var currencies = await _currencyRepository.GetAllAsync();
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

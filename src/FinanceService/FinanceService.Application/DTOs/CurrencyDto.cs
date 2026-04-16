namespace FinanceService.Application.DTOs;

public record CurrencyDto(
    int Id,
    string CharCode,
    string Name,
    decimal Rate,
    int Nominal);

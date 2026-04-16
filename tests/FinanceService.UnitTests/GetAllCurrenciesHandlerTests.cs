using FinanceService.Application.Queries.GetAllCurrencies;
using FinanceService.Domain.Entities;
using FinanceService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace FinanceService.UnitTests;

public class GetAllCurrenciesHandlerTests
{
    private readonly Mock<ICurrencyRepository> _currencyRepoMock = new();
    private readonly GetAllCurrenciesHandler _handler;

    public GetAllCurrenciesHandlerTests()
    {
        _handler = new GetAllCurrenciesHandler(_currencyRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsAllCurrencies()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 1, CharCode = "USD", Name = "US Dollar", Rate = 92.5m, Nominal = 1 },
            new() { Id = 2, CharCode = "EUR", Name = "Euro", Rate = 100.2m, Nominal = 1 }
        };

        _currencyRepoMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(currencies);

        var result = await _handler.Handle(
            new GetAllCurrenciesQuery(),
            CancellationToken.None);

        result.Should().HaveCount(2);
        result[0].CharCode.Should().Be("USD");
        result[1].CharCode.Should().Be("EUR");
    }

    [Fact]
    public async Task Handle_EmptyTable_ReturnsEmptyList()
    {
        _currencyRepoMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Currency>());

        var result = await _handler.Handle(
            new GetAllCurrenciesQuery(),
            CancellationToken.None);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_MapsFieldsCorrectly()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 5, CharCode = "JPY", Name = "Japanese Yen", Rate = 62.15m, Nominal = 100 }
        };

        _currencyRepoMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(currencies);

        var result = await _handler.Handle(
            new GetAllCurrenciesQuery(),
            CancellationToken.None);

        result.Should().ContainSingle();
        var dto = result[0];
        dto.Id.Should().Be(5);
        dto.CharCode.Should().Be("JPY");
        dto.Name.Should().Be("Japanese Yen");
        dto.Rate.Should().Be(62.15m);
        dto.Nominal.Should().Be(100);
    }
}

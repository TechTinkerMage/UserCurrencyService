using FinanceService.Application.Queries.GetCurrenciesByUser;
using FinanceService.Domain.Entities;
using FinanceService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace FinanceService.UnitTests;

public class GetCurrenciesByUserHandlerTests
{
    private readonly Mock<ICurrencyRepository> _currencyRepoMock = new();
    private readonly Mock<IUserFavoriteRepository> _favoriteRepoMock = new();
    private readonly GetCurrenciesByUserHandler _handler;

    public GetCurrenciesByUserHandlerTests()
    {
        _handler = new GetCurrenciesByUserHandler(
            _currencyRepoMock.Object,
            _favoriteRepoMock.Object);
    }

    [Fact]
    public async Task Handle_UserHasFavorites_ReturnsFavoriteCurrencies()
    {
        var favoriteIds = new List<int> { 1, 3 };
        var currencies = new List<Currency>
        {
            new() { Id = 1, CharCode = "USD", Name = "US Dollar", Rate = 92.5m, Nominal = 1 },
            new() { Id = 3, CharCode = "GBP", Name = "British Pound", Rate = 115.8m, Nominal = 1 }
        };

        _favoriteRepoMock
            .Setup(r => r.GetFavoriteCurrencyIdsAsync(1))
            .ReturnsAsync(favoriteIds);
        _currencyRepoMock
            .Setup(r => r.GetByIdsAsync(favoriteIds))
            .ReturnsAsync(currencies);

        var result = await _handler.Handle(
            new GetCurrenciesByUserQuery(1),
            CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(c => c.CharCode).Should().Contain(new[] { "USD", "GBP" });
    }

    [Fact]
    public async Task Handle_UserHasNoFavorites_ReturnsEmptyList()
    {
        _favoriteRepoMock
            .Setup(r => r.GetFavoriteCurrencyIdsAsync(1))
            .ReturnsAsync(new List<int>());

        var result = await _handler.Handle(
            new GetCurrenciesByUserQuery(1),
            CancellationToken.None);

        result.Should().BeEmpty();
        _currencyRepoMock.Verify(
            r => r.GetByIdsAsync(It.IsAny<List<int>>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_CallsRepositoriesInCorrectOrder()
    {
        var callOrder = new List<string>();

        _favoriteRepoMock
            .Setup(r => r.GetFavoriteCurrencyIdsAsync(1))
            .Callback(() => callOrder.Add("favorites"))
            .ReturnsAsync(new List<int> { 1 });

        _currencyRepoMock
            .Setup(r => r.GetByIdsAsync(It.IsAny<List<int>>()))
            .Callback(() => callOrder.Add("currencies"))
            .ReturnsAsync(new List<Currency>
            {
                new() { Id = 1, CharCode = "USD", Name = "US Dollar", Rate = 92.5m, Nominal = 1 }
            });

        await _handler.Handle(
            new GetCurrenciesByUserQuery(1),
            CancellationToken.None);

        callOrder.Should().ContainInOrder("favorites", "currencies");
    }
}

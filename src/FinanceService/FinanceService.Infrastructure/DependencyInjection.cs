using FinanceService.Domain.Interfaces;
using FinanceService.Infrastructure.Data;
using FinanceService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinanceService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFinanceInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<FinanceDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IUserFavoriteRepository, UserFavoriteRepository>();

        return services;
    }
}

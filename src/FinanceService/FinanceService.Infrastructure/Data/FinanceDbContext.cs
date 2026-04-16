using FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Data;

public class FinanceDbContext : DbContext
{
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<UserFavoriteCurrencyRef> UserFavoriteCurrencies => Set<UserFavoriteCurrencyRef>();

    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("currency");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CharCode).HasColumnName("char_code").HasMaxLength(10);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200);
            entity.Property(e => e.Rate).HasColumnName("rate").HasPrecision(18, 6);
            entity.Property(e => e.Nominal).HasColumnName("nominal");
        });

        modelBuilder.Entity<UserFavoriteCurrencyRef>(entity =>
        {
            entity.ToTable("user_favorite_currency");
            entity.HasKey(e => new { e.UserId, e.CurrencyId });
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id");
        });
    }
}

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfClient.Models;
using WpfClient.Services;

namespace WpfClient.ViewModels;

public partial class CurrencyViewModel : ObservableObject
{
    private readonly ApiService _apiService;
    private readonly Action<string, object?> _navigate;

    [ObservableProperty]
    private ObservableCollection<CurrencyDisplayModel> _currencies = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showFavoritesOnly;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    private List<CurrencyDisplayModel> _allCurrencies = new();

    public CurrencyViewModel(ApiService apiService, Action<string, object?> navigate)
    {
        _apiService = apiService;
        _navigate = navigate;
        _ = LoadDataAsync();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnShowFavoritesOnlyChanged(bool value) => ApplyFilter();

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        StatusMessage = "Loading currencies...";

        try
        {
            var currencies = await _apiService.GetAllCurrenciesAsync();
            var favoriteIds = await _apiService.GetFavoritesAsync();

            _allCurrencies = currencies
                .Select(c => new CurrencyDisplayModel
                {
                    Id = c.Id,
                    CharCode = c.CharCode,
                    Name = c.Name,
                    Rate = c.Rate,
                    Nominal = c.Nominal,
                    IsFavorite = favoriteIds.Contains(c.Id)
                })
                .ToList();

            ApplyFilter();
            StatusMessage = $"Loaded {_allCurrencies.Count} currencies";
        }
        catch (Exception ex)
        {
            StatusMessage = "Error loading data: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyFilter()
    {
        var filtered = _allCurrencies.AsEnumerable();

        if (ShowFavoritesOnly)
            filtered = filtered.Where(c => c.IsFavorite);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLowerInvariant();
            filtered = filtered.Where(c =>
                c.CharCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                c.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        Currencies = new ObservableCollection<CurrencyDisplayModel>(filtered);
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync(CurrencyDisplayModel currency)
    {
        try
        {
            if (currency.IsFavorite)
            {
                await _apiService.RemoveFavoriteAsync(currency.Id);
                currency.IsFavorite = false;
            }
            else
            {
                await _apiService.AddFavoriteAsync(currency.Id);
                currency.IsFavorite = true;
            }

            if (ShowFavoritesOnly)
                ApplyFilter();
        }
        catch (Exception ex)
        {
            StatusMessage = "Error: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        try
        {
            await _apiService.LogoutAsync();
        }
        catch { }
        _navigate("Login", null);
    }
}

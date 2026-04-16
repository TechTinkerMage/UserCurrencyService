using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfClient.Models;

public partial class CurrencyDisplayModel : ObservableObject
{
    public int Id { get; set; }
    public string CharCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public int Nominal { get; set; }

    [ObservableProperty]
    private bool _isFavorite;

    public string RateDisplay => $"{Rate:N4} RUB / {Nominal} {CharCode}";
}

using CommunityToolkit.Mvvm.ComponentModel;
using WpfClient.Services;

namespace WpfClient.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ApiService _apiService;

    [ObservableProperty]
    private ObservableObject _currentView;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private bool _isLoggedIn;

    public MainViewModel()
    {
        _apiService = new ApiService();
        _currentView = new LoginViewModel(_apiService, NavigateTo);
    }

    private void NavigateTo(string view, object? parameter = null)
    {
        switch (view)
        {
            case "Login":
                IsLoggedIn = false;
                UserName = string.Empty;
                CurrentView = new LoginViewModel(_apiService, NavigateTo);
                break;
            case "Register":
                CurrentView = new RegisterViewModel(_apiService, NavigateTo);
                break;
            case "Currency":
                IsLoggedIn = true;
                if (parameter is string name)
                    UserName = name;
                CurrentView = new CurrencyViewModel(_apiService, NavigateTo);
                break;
        }
    }
}

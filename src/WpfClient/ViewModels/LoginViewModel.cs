using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfClient.Services;

namespace WpfClient.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly ApiService _apiService;
    private readonly Action<string, object?> _navigate;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public string Password { private get; set; } = string.Empty;

    public LoginViewModel(ApiService apiService, Action<string, object?> navigate)
    {
        _apiService = apiService;
        _navigate = navigate;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please fill in all fields";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var result = await _apiService.LoginAsync(UserName, Password);
            _apiService.SetToken(result.Token);
            _navigate("Currency", result.UserName);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message.Contains("401") ? "Invalid credentials" : "Login failed: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GoToRegister()
    {
        _navigate("Register", null);
    }
}

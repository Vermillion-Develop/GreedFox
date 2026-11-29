using System.Threading.Tasks;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GreedFox.Services;
using GreedFox.Services.Api;
using GreedFox.Services.Interfaces;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace GreedFox.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    private IUserApi _userApi;

    [ObservableProperty]
    private bool _foxVisible = false;

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private string? _login;

    [ObservableProperty]
    private string? _password;
    public StartViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _userApi = new UserApi();
    }

    [RelayCommand]
    public async Task SignIn()
    {
        Error = "";
        FoxVisible = true;
        var result = await _userApi.GetLoginedAsync(Login, Password);
        await Task.Delay(3000);
        if (result == null)
        {
            Error = "Неверный логин или пароль";
            FoxVisible = false;
            return;
        }
        FoxVisible = false;
        LoginedUser.CurrentUser = result;
        await  _mainWindowModel.GoToPrimary();
    }

    [RelayCommand]
    public async Task ChangePageToReg()
    {
        await _mainWindowModel.GoToRegistration();
    }
}

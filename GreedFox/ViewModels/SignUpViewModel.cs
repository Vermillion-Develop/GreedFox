using System;
using System.Threading.Tasks;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GreedFox.Services.Api;
using GreedFox.Services.Interfaces;
using MsBox.Avalonia;

namespace GreedFox.ViewModels;

public partial class SignUpViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    private IUserApi _userApi;
    
    [ObservableProperty]
    private bool _foxVisible = false;

    [ObservableProperty]
    private string? _regText = "Регистрация.";

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private string? _name;

    [ObservableProperty]
    private string? _secondName;

    [ObservableProperty]
    private string? _patronymic;

    [ObservableProperty]
    private DateTimeOffset? _dateBirth;

    [ObservableProperty]
    private string? _login;

    [ObservableProperty]
    private string? _password;
    [ObservableProperty]
    private string? _aprovePassword;
    public SignUpViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _userApi = new UserApi();
    }

    [RelayCommand]
    public async Task ChangePageToStart()
    {
        await _mainWindowModel.GoToStart();
    }

    [RelayCommand]
    public async Task SignUpAsync()
    {
        FoxVisible = true;
        if(string.IsNullOrWhiteSpace(Name) || 
        string.IsNullOrWhiteSpace(SecondName) || 
        string.IsNullOrWhiteSpace(Patronymic) ||
        string.IsNullOrWhiteSpace(Login) ||
        string.IsNullOrWhiteSpace(Password)||
        DateBirth == null)
        {
            Error = "Проверьте корректность полей";
            FoxVisible = false;
            return;
        }
        DateTime birth = DateBirth.Value.UtcDateTime;
        int adult;

        if(DateTime.Now.Year - birth.Year < 6)
        {
            FoxVisible = false;
            Error = "Минимальный возвраст 6 лет";
            return;
        }
        else if(DateTime.Now.Year - birth.Year < 13)
        {
            adult = 1;
        }
        else if(DateTime.Now.Year - birth.Year < 18)
        {
            adult = 2;
        }
        else
        {
            adult = 3;
        }
        if(AprovePassword != Password)
        {
            Error = "Пароли не совпадают";
            return;
        }
        
        var response = await _userApi.GetSignUpAsync(Name,SecondName,Patronymic,birth, Login, Password, adult);
        if (response.IsSuccess)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
               "Успех",
               response.ErrorMessage,
               MsBox.Avalonia.Enums.ButtonEnum.Ok,
               MsBox.Avalonia.Enums.Icon.Plus
           ).ShowAsync();
            FoxVisible = false;
            _mainWindowModel.GoToStart();
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
               "Ошибка",
               response.ErrorMessage,
               MsBox.Avalonia.Enums.ButtonEnum.Ok,
               MsBox.Avalonia.Enums.Icon.Error
           ).ShowAsync();
            FoxVisible = false;
            return;
        }
    }
}

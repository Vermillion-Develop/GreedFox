using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GreedFox.Services;
using GreedFox.Services.Api;
using GreedFox.Services.HelpHashMethods;
using GreedFox.Services.Interfaces;
using GreedFox.Views;
using GreedFoxShared.SharedModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GreedFox.ViewModels;

public partial class AboutGameViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    [ObservableProperty]
    private GameUI _selectedGame;
    public ObservableCollection<GenresInGameDTO> GettedGenres { get; } = new ObservableCollection<GenresInGameDTO>();
    private IGameApi _gameApi;

    [ObservableProperty]
    private string? _janres;

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private DateTimeOffset? _selectedDate;

    [ObservableProperty]
    private bool _isArenda = false;

    public AboutGameViewModel(MainViewModel mainViewModel, GameUI selectedGame)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        SelectedGame = selectedGame;
        if(selectedGame.GameCategoryId == 1)
        {
            IsArenda = true;
        }
        else
        {
            IsArenda = false;
        }
        _ = GetGenresAsync();
    }

    [RelayCommand]
    public async Task OpenShopAsync()
    {
        await _mainWindowModel.GoToPrimary();
    }

    [RelayCommand]
    public async Task QuitAsync(Window current)
    {

        QuitView quitView = new QuitView()
        {
            DataContext = new QuitViewModel(_mainWindowModel)
        };
        bool result = await quitView.ShowDialog<bool>(current);
        if (result)
        {
            await _mainWindowModel.GoToStart();
        }
        else
        {
            return;
        }
    }

    private async Task GetGenresAsync()
    {
        try
        {
            var list = await _gameApi.GetGenresAsync(SelectedGame.Id);
            Janres = "";
            foreach (var item in list) 
            {
                Janres += " " + item.GenreName + ",";
            }
        }
        catch
        {
            return;
        }
    }

    [RelayCommand]
    private async Task BuyTheGameAsync()
    {
        DateTime? utcDate = null;
        if (IsArenda)
        {
            if(SelectedDate == null)
            {
                Error = "Выберите дату аренды!";
                return;
            }
           utcDate = SelectedDate.Value.UtcDateTime;
        }
        var result = await _gameApi.BuyGameAsync(LoginedUser.CurrentUser.Id, SelectedGame.Id, true, SelectedGame.GameCategoryId, utcDate);
        if (!result.IsSuccess)
        {
            var boxerr = MessageBoxManager.GetMessageBoxStandard
                ("Ошибка",
                result.ErrorMessage,
                ButtonEnum.Ok,
                Icon.Error
                ).ShowAsync();
            return;
        }
        var box = MessageBoxManager.GetMessageBoxStandard
               ("Успех",
               result.ErrorMessage,
               ButtonEnum.Ok,
               Icon.Plus
               ).ShowAsync();
        await _mainWindowModel.GoToPrimary();
    }
    [RelayCommand]
    public async Task OpenLibraryAsync()
    {
        await _mainWindowModel.GoToLibrary();
    }

    [RelayCommand]
    public async Task OpenRoomsList()
    {
        await _mainWindowModel.GoToRoom();
    }

    [RelayCommand]
    public async Task OpenOrderList()
    {
        await _mainWindowModel.GoToOrders();
    }

}

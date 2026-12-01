using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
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

namespace GreedFox.ViewModels;

public partial class GameLibraryViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    private IGameApi _gameApi;
    public ObservableCollection<ListGamesDTO> UserGames { get; } = new ObservableCollection<ListGamesDTO>();
    public ObservableCollection<GameUI> AllGames { get; } = new ObservableCollection<GameUI>();
    public ObservableCollection<GameUI> FiltredGames { get; set; } = new ObservableCollection<GameUI>();

    public GameLibraryViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        _ = GetAllGamesAsync();
    }

    private async Task GetUserGamesAsync()
    {
        var result = await _gameApi.GetUserGamesAsync(LoginedUser.CurrentUser.Id);
        UserGames.Clear();
        FiltredGames.Clear();
        foreach (var item in result)
        {
            UserGames.Add(item);
        }
        foreach (var item in UserGames)
        {
            var game = AllGames.FirstOrDefault(x => x.Id == item.GameId);
            if (game != null)
            {
                FiltredGames.Add(game);
            }
        }
    }

    [RelayCommand]
    public async Task OpenRoomsList()
    {
        await _mainWindowModel.GoToRoom();
    }

    private async Task GetAllGamesAsync()
    {
        var list = await _gameApi.GetAllGamesAsync();
        AllGames.Clear();
        foreach (var item in list)
        {
            AllGames.Add(new GameUI()
            {
                Id = item.Id,
                Name = item.Name,
                Cost = item.Cost,
                GameCategoryId = item.GameCategoryId,
                GameThemeId = item.GameThemeId,
                Description = item.Description,
                AdultRateId = item.AdultRateId,
                Photo = item.Photo,
                DehashedPhoto = RehashImage.ConvertToImage(item.Photo),
                GameCategoryName = item.GameCategoryName,
                GameThemeName = item.GameThemeName,
                AdultRateName = item.AdultRateName
            });
        }
        await GetUserGamesAsync();
    }

    [RelayCommand]
    public async Task OpenShopAsync()
    {
        await _mainWindowModel.GoToPrimary();
    }

    [RelayCommand]
    public async Task QuitAsync(Window current)
    {
        LoginedUser.CurrentUser = null;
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
    [RelayCommand]
    public async Task OpenLibraryAsync()
    {
        await _mainWindowModel.GoToLibrary();
    }

    [RelayCommand]
    public async Task OpenOptionsMenu(GameUI selectedGame)
    {
        PlayGameView win = new PlayGameView()
        {
            DataContext = new PlayGameViewModel(_mainWindowModel, selectedGame)
        };
        win.Show();
    }

    [RelayCommand]
    public async Task OpenOrderList()
    {
        await _mainWindowModel.GoToOrders();
    }
}

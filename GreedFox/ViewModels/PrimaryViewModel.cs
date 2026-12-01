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

public partial class PrimaryViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    private IGameApi _gameApi;
    public ObservableCollection<GameUI> UIGames { get; } = new ObservableCollection<GameUI>();

    public PrimaryViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        _ = GetAllGamesAsync();
    }

    public async Task GetAllGamesAsync()
    {
        var list = await _gameApi.GetAllGamesAsync();
        UIGames.Clear();
        foreach (var item in list)
        {
            UIGames.Add(new GameUI()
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
    }
    [RelayCommand]
    public async Task OpenAboutGamePageAsync(GameUI selected)
    {
        await _mainWindowModel.GoToAboutGame(selected);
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

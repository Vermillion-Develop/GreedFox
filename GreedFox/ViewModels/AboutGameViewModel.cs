using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GreedFox.Services;
using GreedFox.Services.Api;
using GreedFox.Services.HelpHashMethods;
using GreedFox.Services.Interfaces;
using GreedFoxShared.SharedModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace GreedFox.ViewModels;

public partial class AboutGameViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    [ObservableProperty]
    private GameUI _selectedGame;
    public ObservableCollection<GenresInGameDTO> GettedGenres { get; } = new ObservableCollection<GenresInGameDTO>();
    private IGameApi _gameApi;

    public AboutGameViewModel(MainViewModel mainViewModel, GameUI selectedGame)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        SelectedGame = selectedGame;
        _ = GetGenresAsync();
    }

    [RelayCommand]
    public async Task OpenShopAsync()
    {
        await _mainWindowModel.GoToPrimary();
    }

    [RelayCommand]
    public async Task QuitAsync()
    {
        LoginedUser.CurrentUser = null;
        await _mainWindowModel.GoToStart();
    }

    private async Task GetGenresAsync()
    {
        try
        {
            var list = await _gameApi.GetGenresAsync(SelectedGame.Id);
            var box = MessageBoxManager.GetMessageBoxStandard("Сука", list.Count.ToString(), ButtonEnum.Ok);
            await box.ShowAsync();
            GettedGenres.Clear();
            foreach (var item in list) 
            {
                GettedGenres.Add(item);
            }
        }
        catch
        {
            return;
        }
    }



}

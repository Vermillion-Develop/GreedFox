using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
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

public partial class PlayGameViewModel : ViewModelBase
{

    private MainViewModel _mainViewModel;
    private GameUI _selectedGame;
    public PlayGameViewModel(MainViewModel current, GameUI selectedGame)
    {
        _mainViewModel = current;
        _selectedGame = selectedGame;
    }
    [RelayCommand]
    public async Task GoToCreateRoom(Window current)
    {
        CreateRoomView createWin = new CreateRoomView()
        {
            DataContext = new CreateRoomViewModel(_mainViewModel, _selectedGame)
        };
       bool result = await createWin.ShowDialog<bool>(current);
        if (result)
        {
            current.Close();
        }
    }
    [RelayCommand]
    public async Task GoToSeeRoom(Window current)
    {
        await _mainViewModel.GoToRoom();
        current.Close();
    }
}

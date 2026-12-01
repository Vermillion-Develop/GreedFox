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

public partial class RoomListViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    public ObservableCollection<RoomDTO> GettedRoom { get; } = new ObservableCollection<RoomDTO>();
    private IGameApi _gameApi;

    public RoomListViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        _ = GetAllRoomsAsync();
    }

    private async Task GetAllRoomsAsync()
    {
        var result = await _gameApi.GetRoomsAsync();
        GettedRoom.Clear();
        foreach(var room in result)
        {
            GettedRoom.Add(room);
        }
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
    public async Task InsertToRoom(RoomDTO selectedRoom)
    {
        await _mainWindowModel.InsertToRoom(selectedRoom);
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

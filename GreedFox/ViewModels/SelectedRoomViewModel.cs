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

public partial class SelectedRoomViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    public ObservableCollection<PlayerInRoom> GettedUserList { get; } = new ObservableCollection<PlayerInRoom>();
    public ObservableCollection<UserDTO> GettedUsers { get; } = new ObservableCollection<UserDTO>();
    public ObservableCollection<UserDTO> FiltredUsers { get; } = new ObservableCollection<UserDTO>();

    [ObservableProperty]
    private bool _priv;
    [ObservableProperty]
    private bool _pub;

    [ObservableProperty]
    private RoomDTO _selectedRoom;
    private IGameApi _gameApi;
    private IUserApi _userApi;

    public SelectedRoomViewModel(MainViewModel mainViewModel, RoomDTO selectedRoom)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        _userApi = new UserApi();
        _selectedRoom = selectedRoom;
        if(selectedRoom.StatusRoomName == "Турнир" || selectedRoom.StatusRoomName == "Приватная")
        {
            Priv = true;
            Pub = false;
        }
        else { Priv = false; Pub = true; }
        _ = GetAllUsersAsync();
    }

    private async Task GetPlayersInRoomAsync()
    {
        var result = await _gameApi.GetPlayersInRoomAsync(_selectedRoom.Id);
        FiltredUsers.Clear();
        GettedUserList.Clear();
        foreach (var player in result) 
        {
            GettedUserList.Add(player);
        }
        foreach(var item in GettedUserList)
        {
            var player = GettedUsers.FirstOrDefault(x => x.Id == item.UserId);
            if(player != null)
            {
                FiltredUsers.Add(player);
            }
        }
    }

    private async Task GetAllUsersAsync()
    {
        var result = await _userApi.GetAllUsersAsync();
        GettedUsers.Clear();
        foreach (var user in result)
        {
            GettedUsers.Add(user);
        }
        await GetPlayersInRoomAsync();
    }

    [RelayCommand]
    public async Task InsertToRoomAsync()
    {
        if(LoginedUser.CurrentUser.AdultRateId != SelectedRoom.AdultDateId)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр","Вы не подходите по возрасту к этой комнате", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }
        var result = await _gameApi.InsertIntoRoomAsync(LoginedUser.CurrentUser.Id, SelectedRoom.Id);
        if (result.IsSuccess)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", result.ErrorMessage, ButtonEnum.Ok, Icon.Plus).ShowAsync();
            await GetPlayersInRoomAsync();
            return;
        }
        var box1 = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", result.ErrorMessage, ButtonEnum.Ok, Icon.Error).ShowAsync();
        return;
    }

    [RelayCommand]
    public async Task MakeOrderToRoom()
    {
        var result = await _userApi.MakeNewOrder(LoginedUser.CurrentUser.Id, SelectedRoom.Id);
        if (result.IsSuccess)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Ваша заявка успешно доставлена, ожидайте", ButtonEnum.Ok, Icon.Plus).ShowAsync();
            return;
        }
        var box1 = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", result.ErrorMessage, ButtonEnum.Ok, Icon.Plus).ShowAsync();
        return;
    }


    [RelayCommand]
    public async Task OpenShopAsync()
    {
        await _mainWindowModel.GoToPrimary();
    }

    [RelayCommand]
    public async Task OpenRoomsList()
    {
        await _mainWindowModel.GoToRoom();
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
    public async Task OpenOrderList()
    {
        await _mainWindowModel.GoToOrders();
    }
}

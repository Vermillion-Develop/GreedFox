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

public partial class SelectedOrderViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;

    [ObservableProperty]
    private OrderDTO? _selectedOrder;
    private IGameApi _gameApi;
    private IUserApi _userApi;

    [ObservableProperty]
    private string? _description = "";

    [ObservableProperty]
    private string? _error;

    public SelectedOrderViewModel(MainViewModel mainViewModel, OrderDTO order)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        _userApi = new UserApi();
        SelectedOrder = order;
    }

    [RelayCommand]
    public async Task ChangeStatusToAproveAsync()
    {
        var result = await _userApi.ChangeStatusOrder(SelectedOrder.UserId, SelectedOrder.RoomId, 3, Description);
        if (result.IsSuccess)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Статус изменен", ButtonEnum.Ok, Icon.Plus);
            return;
        }
        var box1 = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Статус не изменен", ButtonEnum.Ok, Icon.Error);
        return;
    }

    [RelayCommand]
    public async Task ChangeStatusToDeniedAsync()
    {
        if (string.IsNullOrWhiteSpace(Description))
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Напишите причину отказа", ButtonEnum.Ok, Icon.Plus);
            return;
        }
        var result = await _userApi.ChangeStatusOrder(SelectedOrder.UserId, SelectedOrder.RoomId, 2, Description);
        if (result.IsSuccess)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Статус изменен", ButtonEnum.Ok, Icon.Plus);
            return;
        }
        var box1 = MessageBoxManager.GetMessageBoxStandard("Фыр-фыр-фыр", "Статус не изменен", ButtonEnum.Ok, Icon.Error);
        return;
    }


    [RelayCommand]
    public async Task OpenRoomsList()
    {
        await _mainWindowModel.GoToRoom();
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
    public async Task OpenOrderList()
    {
        await _mainWindowModel.GoToOrders();
    }
}

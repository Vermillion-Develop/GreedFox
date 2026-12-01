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

public partial class OrdersViewModel : ViewModelBase
{
    private readonly MainViewModel _mainWindowModel;
    private IGameApi _gameApi;

    [ObservableProperty]
    private bool _roleManager;
    public ObservableCollection<OrderDTO> GettedOrders { get; } = new ObservableCollection<OrderDTO>();

    public OrdersViewModel(MainViewModel mainViewModel)
    {
        _mainWindowModel = mainViewModel;
        _gameApi = new GameApi();
        if (LoginedUser.CurrentUser.RoleName == "Игрок")
        {
            RoleManager = false;
        }
        else
        {
            RoleManager = true;
        }
        _ = GetOrdersAsync();
    }

    public async Task GetOrdersAsync()
    {
        var result = await _gameApi.GetOrdersAsync(LoginedUser.CurrentUser.Id, LoginedUser.CurrentUser.RoleId);
        GettedOrders.Clear();
        foreach(var order in result)
        {
            GettedOrders.Add(order);
        }
    }

    [RelayCommand]
    public async Task GoToSelectedOrder(OrderDTO selected)
    {
        await _mainWindowModel.GoToSelectedOrder(selected);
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

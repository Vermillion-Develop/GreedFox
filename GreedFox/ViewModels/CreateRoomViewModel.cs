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
using GreedFoxShared.SharedModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace GreedFox.ViewModels;

public partial class CreateRoomViewModel : ViewModelBase
{

    private MainViewModel _mainViewModel;
    public ObservableCollection<StatusRoom> GettedStatusesRoom { get; } = new ObservableCollection<StatusRoom>();
    public ObservableCollection<AdultRate> GettedAdult { get; } = new ObservableCollection<AdultRate>();

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private string? _roomName;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private int? _max;

    [ObservableProperty]
    private int? _min;

    [ObservableProperty]
    private AdultRate? _selectedAdult;

    [ObservableProperty]
    private StatusRoom? _selectedStatus;

    private IGameApi _gameApi;

    [ObservableProperty]
    private GameUI _selectedGame;
    public CreateRoomViewModel(MainViewModel current, GameUI selectedGame)
    {
        _mainViewModel = current;
        _selectedGame = selectedGame;
        _gameApi = new GameApi();
        _ = GetData();
    }

    [RelayCommand]
    public async Task CreateRoomAsync(Window current)
    {
        if (string.IsNullOrWhiteSpace(RoomName) || string.IsNullOrWhiteSpace(Description) || Max == null || Min == null || SelectedAdult == null || SelectedStatus == null)
        {
            Error = "Проверьте заполненность полей!";
            return;
        }
        if(SelectedStatus.Name == "Турнир")
        {
            if(LoginedUser.CurrentUser.RoleName != "Мастер" || LoginedUser.CurrentUser.RoleName != "Администратор")
            {
                Error = "Недостаточно полномочий!";
                return;
            }
        }
        var result = await _gameApi.CreateRoomAsync(RoomName, Description, SelectedStatus.Id, Min, Max, SelectedGame.Id, SelectedAdult.Id);
        if(result == null)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Произошла ошибка при создании комнаты", ButtonEnum.Ok, Icon.Error).ShowAsync();
        }

        await _gameApi.InsertIntoRoomAsync(LoginedUser.CurrentUser.Id, result);
        await _mainViewModel.GoToRoom();
        current.Close(true);
    }

    private async Task GetData()
    {
        var adults = await _gameApi.GetAdultsAsync();
        var statuses = await _gameApi.GetRoomStatuses();
        GettedAdult.Clear();
        GettedStatusesRoom.Clear();
        foreach (var adult in adults) 
        {
            GettedAdult.Add(adult);
        }
        foreach (var status in statuses) 
        {
            GettedStatusesRoom.Add(status);
        }

    }
}

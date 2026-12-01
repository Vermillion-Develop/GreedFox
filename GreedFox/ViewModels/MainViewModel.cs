using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using GreedFox.Services;
using GreedFox.Views;
using GreedFoxShared.SharedModels;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace GreedFox.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private object  _currentContentPage;

    public MainViewModel()
    {
        CurrentContentPage = new StartViewModel(this);
    }

    public async Task GoToRegistration()
    {
        CurrentContentPage = new SignUpViewModel(this);
    }

    public async Task GoToStart()
    {
        LoginedUser.CurrentUser = null;
        CurrentContentPage = new StartViewModel(this);
    }

    public async Task GoToPrimary()
    {
        CurrentContentPage = new PrimaryViewModel(this);
    }

    public async Task GoToAboutGame(GameUI selectedGame)
    {
        CurrentContentPage = new AboutGameViewModel(this, selectedGame);
    }
    public async Task GoToLibrary()
    {
        CurrentContentPage = new GameLibraryViewModel(this);
    }
    public async Task GoToRoom()
    {
        CurrentContentPage = new RoomListViewModel(this);
    }

    public async Task InsertToRoom(RoomDTO selectedRoom)
    {
        CurrentContentPage = new SelectedRoomViewModel(this, selectedRoom); 
    }

    public async Task GoToOrders()
    {
        CurrentContentPage = new OrdersViewModel(this);
    }

    public async Task GoToSelectedOrder(OrderDTO selectedOrder)
    {
        CurrentContentPage = new SelectedOrderViewModel(this, selectedOrder);
    }
}

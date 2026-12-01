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

public partial class QuitViewModel : ViewModelBase
{

    private MainViewModel _mainViewModel;
    public QuitViewModel(MainViewModel current)
    {
        _mainViewModel = current;
    }

    [RelayCommand]
    public async Task No(Window current)
    {
        
        current.Close(false);
    }

    [RelayCommand]
    public async Task Yes(Window current)
    {
        current.Close(true);
    }
}

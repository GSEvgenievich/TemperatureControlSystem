using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject _currentViewModel;

    [ObservableProperty]
    private User _currentUser;

    public MainWindowViewModel()
    {

    }

    public void SetCurrentUser(User user)
    {
        CurrentUser = user;
    }
}
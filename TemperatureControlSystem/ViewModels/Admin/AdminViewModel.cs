using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TemperatureControlSystem.Services;

namespace TemperatureControlSystem.ViewModels.Admin;

public partial class AdminViewModel : ObservableObject
{
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private object? _currentTabContent;

    [ObservableProperty]
    private int _selectedTabIndex = 0;

    [ObservableProperty]
    private List<string> _tabItems = new() { "Пользователи", "Холодильники", "Локации" };

    public AdminViewModel(
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    public async Task InitializeAsync()
    {
        // Проверка прав администратора
        if (_mainWindowViewModel.CurrentUser?.Role?.RoleName != "Admin")
        {
            _navigationService.GoBack();
            return;
        }

        // Загружаем первую вкладку по умолчанию
        await LoadTabContentAsync(SelectedTabIndex);
    }

    partial void OnSelectedTabIndexChanged(int value)
    {
        _ = LoadTabContentAsync(value);
    }

    private async Task LoadTabContentAsync(int tabIndex)
    {
        switch (tabIndex)
        {
            case 0: // Пользователи
                var usersVM = App.Services.GetService<UsersViewModel>();
                if (usersVM != null)
                {
                    await usersVM.LoadUsersAsync();
                    CurrentTabContent = usersVM;
                }
                break;
            case 1: // Холодильники
                var refrigeratorsVM = App.Services.GetService<RefrigeratorsViewModel>();
                if (refrigeratorsVM != null)
                {
                    await refrigeratorsVM.LoadRefrigeratorsAsync();
                    CurrentTabContent = refrigeratorsVM;
                }
                break;
            case 2: // Локации
                var locationsVM = App.Services.GetService<LocationsViewModel>();
                if (locationsVM != null)
                {
                    await locationsVM.LoadLocationsAsync();
                    CurrentTabContent = locationsVM;
                }
                break;
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}
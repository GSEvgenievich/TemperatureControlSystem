using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;
using BCrypt.Net;

namespace TemperatureControlSystem.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private string _login = "admin";

    [ObservableProperty]
    private string _password = "admin123";

    [ObservableProperty]
    private string _errorMessage;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    public LoginViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Login))
            {
                ErrorMessage = "Введите логин";
                HasError = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите пароль";
                HasError = true;
                return;
            }

            // Поиск пользователя в БД
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserLogin == Login);

            // Проверки
            if (user == null)
            {
                ErrorMessage = "Пользователь не найден";
                HasError = true;
                Password = string.Empty;
                return;
            }

            if (!user.IsActive)
            {
                ErrorMessage = "Пользователь заблокирован";
                HasError = true;
                Password = string.Empty;
                return;
            }

            // Проверяем пароль через BCrypt
            bool passwordValid = BCrypt.Net.BCrypt.Verify(Password, user.UserPassword);

            if (!passwordValid)
            {
                ErrorMessage = "Неверный пароль";
                HasError = true;
                Password = string.Empty;
                return;
            }

            // Успешная авторизация
            _mainWindowViewModel.SetCurrentUser(user);

            // Переходим на главную страницу
            _navigationService.NavigateTo<MainPageViewModel>();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка подключения к базе данных: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;
using BCrypt.Net;

namespace TemperatureControlSystem.ViewModels.Admin;

public partial class UserEditViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    private int? _userId;
    private string? _mode;

    [ObservableProperty]
    private string _login = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _fullName = string.Empty;

    [ObservableProperty]
    private string _position = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Role> _roles = new();

    [ObservableProperty]
    private Role? _selectedRole;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private string _title = "Добавление пользователя";

    [ObservableProperty]
    public string _passwordWatermark = "Введите пароль";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    public UserEditViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    public async Task InitializeAsync(object parameter)
    {
        if (parameter is string mode && mode == "add")
        {
            _mode = "add";
            Title = "Добавление пользователя";
            PasswordWatermark = "Введите пароль";
        }
        else if (parameter is int userId)
        {
            _userId = userId;
            _mode = "edit";
            Title = "Редактирование пользователя";
            PasswordWatermark = "Оставьте пустым, чтобы не менять";
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;

            // Загружаем роли
            var roles = await _context.Roles.ToListAsync();
            Roles = new ObservableCollection<Role>(roles);

            // Если режим редактирования - загружаем данные пользователя
            if (_mode == "edit" && _userId.HasValue)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == _userId.Value);

                if (user != null)
                {
                    Login = user.UserLogin;
                    FullName = user.UserFullName;
                    Position = user.UserPosition;
                    IsActive = user.IsActive;
                    SelectedRole = Roles.FirstOrDefault(r => r.RoleId == user.RoleId);

                    Password = string.Empty;
                }
            }

            // Выбираем первую роль по умолчанию для нового пользователя
            if (SelectedRole == null && Roles.Any())
            {
                SelectedRole = Roles.First();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(Login))
        {
            ErrorMessage = "Введите логин";
            HasError = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "Введите ФИО";
            HasError = true;
            return;
        }

        if (SelectedRole == null)
        {
            ErrorMessage = "Выберите роль";
            HasError = true;
            return;
        }

        try
        {
            IsLoading = true;
            HasError = false;

            // Проверка уникальности логина
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.UserLogin == Login);

            if (_mode == "add")
            {
                // Новый пользователь
                if (existingUser != null)
                {
                    ErrorMessage = "Пользователь с таким логином уже существует";
                    HasError = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Введите пароль";
                    HasError = true;
                    return;
                }

                // Хешируем пароль
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(Password);

                var newUser = new User
                {
                    UserLogin = Login,
                    UserPassword = passwordHash, // Сохраняем хеш
                    UserFullName = FullName,
                    UserPosition = Position,
                    RoleId = SelectedRole.RoleId,
                    IsActive = IsActive
                };

                _context.Users.Add(newUser);
            }
            else
            {
                // Существующий пользователь
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserId == _userId);

                if (user == null)
                {
                    ErrorMessage = "Пользователь не найден";
                    HasError = true;
                    return;
                }

                if (existingUser != null && existingUser.UserId != _userId)
                {
                    ErrorMessage = "Пользователь с таким логином уже существует";
                    HasError = true;
                    return;
                }

                user.UserLogin = Login;

                // Если ввели новый пароль - хешируем и сохраняем
                if (!string.IsNullOrWhiteSpace(Password))
                {
                    user.UserPassword = BCrypt.Net.BCrypt.HashPassword(Password);
                }

                user.UserFullName = FullName;
                user.UserPosition = Position;
                user.RoleId = SelectedRole.RoleId;
                user.IsActive = IsActive;
            }

            await _context.SaveChangesAsync();

            // Возвращаемся назад
            _navigationService.GoBack();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка сохранения: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.GoBack();
    }
}
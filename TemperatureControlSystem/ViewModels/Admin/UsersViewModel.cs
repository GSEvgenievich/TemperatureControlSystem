// ViewModels/Admin/UsersViewModel.cs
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

namespace TemperatureControlSystem.ViewModels.Admin;

public partial class UsersViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private ObservableCollection<UserDisplayModel> _users = new();

    [ObservableProperty]
    private UserDisplayModel? _selectedUser;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public UsersViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    public async Task LoadUsersAsync()
    {
        await LoadUsersAsync(SearchText);
    }

    private async Task LoadUsersAsync(string searchText = "")
    {
        try
        {
            IsLoading = true;

            var query = _context.Users
                .Include(u => u.Role)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var search = searchText.ToLower();
                query = query.Where(u =>
                    u.UserLogin.ToLower().Contains(search) ||
                    u.UserFullName.ToLower().Contains(search) ||
                    u.UserPosition.ToLower().Contains(search));
            }

            var users = await query
                .OrderBy(u => u.UserLogin)
                .ToListAsync();

            Users.Clear();

            foreach (var u in users)
            {
                Users.Add(new UserDisplayModel
                {
                    UserId = u.UserId,
                    UserLogin = u.UserLogin,
                    UserFullName = u.UserFullName,
                    UserPosition = u.UserPosition,
                    RoleName = u.Role?.RoleName ?? "Нет роли",
                    IsActive = u.IsActive,
                    UserObject = u
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadUsersAsync(value);
    }

    [RelayCommand]
    private void SelectUser(UserDisplayModel user)
    {
        if (SelectedUser == user)
        {
            SelectedUser = null;
        }
        else
        {
            SelectedUser = user;
        }
    }

    [RelayCommand]
    private void AddUser()
    {
        _navigationService.NavigateTo<UserEditViewModel>("add");
    }

    [RelayCommand]
    private void EditUser()
    {
        if (SelectedUser == null) return;

        _navigationService.NavigateTo<UserEditViewModel>(SelectedUser.UserId);
    }

    [RelayCommand]
    private async Task DeleteUserAsync()
    {
        if (SelectedUser == null) return;

        if (SelectedUser.UserId == _mainWindowViewModel.CurrentUser?.UserId)
        {
            return;
        }

        try
        {
            var user = await _context.Users.FindAsync(SelectedUser.UserId);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                await LoadUsersAsync(SearchText);
                SelectedUser = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка удаления: {ex.Message}");
        }
    }
}
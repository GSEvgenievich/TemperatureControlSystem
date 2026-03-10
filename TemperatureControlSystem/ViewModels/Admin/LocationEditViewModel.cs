using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;

namespace TemperatureControlSystem.ViewModels.Admin;

public partial class LocationEditViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    private int? _locationId;
    private string? _mode;

    [ObservableProperty]
    private string _locationName = string.Empty;

    [ObservableProperty]
    private string _title = "Добавление локации";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    public LocationEditViewModel(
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
            Title = "Добавление локации";
        }
        else if (parameter is int locationId)
        {
            _locationId = locationId;
            _mode = "edit";
            Title = "Редактирование локации";
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;

            if (_mode == "edit" && _locationId.HasValue)
            {
                var location = await _context.Locations
                    .FirstOrDefaultAsync(l => l.LocationId == _locationId.Value);

                if (location != null)
                {
                    LocationName = location.LocationName;
                }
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
        if (string.IsNullOrWhiteSpace(LocationName))
        {
            ErrorMessage = "Введите название локации";
            HasError = true;
            return;
        }

        try
        {
            IsLoading = true;
            HasError = false;

            // Проверка уникальности названия
            var existingLocation = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationName.ToLower() == LocationName.ToLower());

            if (_mode == "add")
            {
                if (existingLocation != null)
                {
                    ErrorMessage = "Локация с таким названием уже существует";
                    HasError = true;
                    return;
                }

                var newLocation = new Location
                {
                    LocationName = LocationName
                };

                _context.Locations.Add(newLocation);
            }
            else
            {
                var location = await _context.Locations
                    .FirstOrDefaultAsync(l => l.LocationId == _locationId);

                if (location == null)
                {
                    ErrorMessage = "Локация не найдена";
                    HasError = true;
                    return;
                }

                if (existingLocation != null && existingLocation.LocationId != _locationId)
                {
                    ErrorMessage = "Локация с таким названием уже существует";
                    HasError = true;
                    return;
                }

                location.LocationName = LocationName;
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
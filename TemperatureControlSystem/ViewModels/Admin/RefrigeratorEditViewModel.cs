using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;
using Location = TemperatureControlSystem.Models.Location;

namespace TemperatureControlSystem.ViewModels.Admin;

public partial class RefrigeratorEditViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;
    private int? _refrigeratorId;
    private string? _mode;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Location> _locations = new();

    [ObservableProperty]
    private Location? _selectedLocation;

    [ObservableProperty]
    private string _minTemp = "2.0";

    [ObservableProperty]
    private string _maxTemp = "8.0";

    [ObservableProperty]
    private int _reminderHours = 12;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private string _title = "Добавление холодильника";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private int _totalMeasurements;

    [ObservableProperty]
    private string? _lastMeasurementDate;

    [ObservableProperty]
    private bool _showStats;

    [ObservableProperty]
    private ReminderOption? _selectedReminderOption;

    [ObservableProperty]
    private ObservableCollection<ReminderOption> _reminderOptions = new()
    {
        new() { Hours = 6, DisplayName = "6 часов" },
        new() { Hours = 12, DisplayName = "12 часов" },
        new() { Hours = 24, DisplayName = "24 часа" },
        new() { Hours = 48, DisplayName = "48 часов" }
    };

    public RefrigeratorEditViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    partial void OnSelectedReminderOptionChanged(ReminderOption? value)
    {
        if (value != null)
        {
            ReminderHours = value.Hours;
        }
    }

    public async Task InitializeAsync(object parameter)
    {
        if (parameter is string mode && mode == "add")
        {
            _mode = "add";
            Title = "Добавление холодильника";
        }
        else if (parameter is int refrigeratorId)
        {
            _refrigeratorId = refrigeratorId;
            _mode = "edit";
            Title = "Редактирование холодильника";
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;

            // Загружаем локации
            var locations = await _context.Locations
                .OrderBy(l => l.LocationName)
                .ToListAsync();

            Locations = new ObservableCollection<Location>(locations);

            if (_mode == "edit" && _refrigeratorId.HasValue)
            {
                var refrigerator = await _context.Refrigerators
                    .Include(r => r.Location)
                    .FirstOrDefaultAsync(r => r.RefrigeratorId == _refrigeratorId.Value);

                if (refrigerator != null)
                {
                    Name = refrigerator.RefrigeratorName;
                    SelectedLocation = Locations.FirstOrDefault(l => l.LocationId == refrigerator.LocationId);
                    MinTemp = refrigerator.MinTemp.ToString("0.0", CultureInfo.InvariantCulture);
                    MaxTemp = refrigerator.MaxTemp.ToString("0.0", CultureInfo.InvariantCulture);
                    SelectedReminderOption = ReminderOptions.FirstOrDefault(r => r.Hours == refrigerator.ReminderHours);
                    IsActive = refrigerator.IsActive;

                    // Загружаем статистику
                    await LoadStatisticsAsync(refrigerator.RefrigeratorId);
                }
            }
            else
            {
                SelectedLocation = Locations.FirstOrDefault();
                SelectedReminderOption = ReminderOptions.FirstOrDefault(r => r.Hours == 12);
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

    private async Task LoadStatisticsAsync(int refrigeratorId)
    {
        var measurements = await _context.Measurements
            .Where(m => m.RefrigeratorId == refrigeratorId)
            .ToListAsync();

        TotalMeasurements = measurements.Count;

        var lastMeasurement = measurements
            .OrderByDescending(m => m.MeasurementDate)
            .FirstOrDefault();

        if (lastMeasurement != null)
        {
            LastMeasurementDate = lastMeasurement.MeasurementDate.ToString("dd.MM.yyyy HH:mm");
        }

        ShowStats = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "Введите название холодильника";
            HasError = true;
            return;
        }

        if (SelectedLocation == null)
        {
            ErrorMessage = "Выберите локацию";
            HasError = true;
            return;
        }

        if (!decimal.TryParse(MinTemp, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal minTemp))
        {
            ErrorMessage = "Введите корректную минимальную температуру";
            HasError = true;
            return;
        }

        if (!decimal.TryParse(MaxTemp, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal maxTemp))
        {
            ErrorMessage = "Введите корректную максимальную температуру";
            HasError = true;
            return;
        }

        if (minTemp >= maxTemp)
        {
            ErrorMessage = "Минимальная температура должна быть меньше максимальной";
            HasError = true;
            return;
        }

        try
        {
            IsLoading = true;
            HasError = false;

            if (_mode == "add")
            {
                var newRefrigerator = new Refrigerator
                {
                    RefrigeratorName = Name,
                    LocationId = SelectedLocation.LocationId,
                    MinTemp = minTemp,
                    MaxTemp = maxTemp,
                    ReminderHours = ReminderHours,
                    IsActive = IsActive
                };

                _context.Refrigerators.Add(newRefrigerator);
            }
            else
            {
                var refrigerator = await _context.Refrigerators
                    .FirstOrDefaultAsync(r => r.RefrigeratorId == _refrigeratorId);

                if (refrigerator == null)
                {
                    ErrorMessage = "Холодильник не найден";
                    HasError = true;
                    return;
                }

                refrigerator.RefrigeratorName = Name;
                refrigerator.LocationId = SelectedLocation.LocationId;
                refrigerator.MinTemp = minTemp;
                refrigerator.MaxTemp = maxTemp;
                refrigerator.ReminderHours = ReminderHours;
                refrigerator.IsActive = IsActive;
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
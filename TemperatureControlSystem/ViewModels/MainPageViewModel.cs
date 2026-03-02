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
using TemperatureControlSystem.ViewModels.Admin;

namespace TemperatureControlSystem.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private ObservableCollection<RefrigeratorInfoModel> _refrigerators;

    [ObservableProperty]
    private string _userFullName;

    [ObservableProperty]
    private string _userRole;

    [ObservableProperty]
    private bool _isAdmin;

    [ObservableProperty]
    private int _totalRefrigeratorsCount;

    [ObservableProperty]
    private int _needMeasurementCount;

    [ObservableProperty]
    private int _todayMeasurementsCount;

    [ObservableProperty]
    private int _currentViolationsCount;

    [ObservableProperty]
    private bool _isMenuOpen;

    public MainPageViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
        _refrigerators = new ObservableCollection<RefrigeratorInfoModel>();
    }

    public async Task LoadDataAsync()
    {
        try
        {
            if (_mainWindowViewModel.CurrentUser != null)
            {
                UserFullName = _mainWindowViewModel.CurrentUser.UserFullName;
                UserRole = _mainWindowViewModel.CurrentUser.Role?.RoleName ?? string.Empty;
                IsAdmin = UserRole == "Admin";
            }

            await LoadStatisticsAsync();
            await LoadRefrigeratorsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки данных: {ex.Message}");
        }
    }

    private async Task LoadStatisticsAsync()
    {
        var today = DateTime.Today;
        var now = DateTime.Now;

        TotalRefrigeratorsCount = await _context.Refrigerators
            .CountAsync(r => r.IsActive);

        var refrigerators = await _context.Refrigerators
            .Include(r => r.Location)
            .Include(r => r.Measurements)
            .Where(r => r.IsActive)
            .ToListAsync();

        var needMeasurement = 0;
        var currentViolations = 0;

        foreach (var r in refrigerators)
        {
            var lastMeasurement = r.Measurements
                .OrderByDescending(m => m.MeasurementDate)
                .FirstOrDefault();

            if (lastMeasurement == null)
            {
                needMeasurement++;
                continue;
            }

            var hoursSinceLastMeasurement = (now - lastMeasurement.MeasurementDate).TotalHours;
            if (hoursSinceLastMeasurement > r.ReminderHours)
            {
                needMeasurement++;
            }

            var isNormal = lastMeasurement.Temperature >= r.MinTemp &&
                          lastMeasurement.Temperature <= r.MaxTemp;
            if (!isNormal)
            {
                currentViolations++;
            }
        }

        NeedMeasurementCount = needMeasurement;
        CurrentViolationsCount = currentViolations;
        TodayMeasurementsCount = await _context.Measurements
            .CountAsync(m => m.MeasurementDate >= today);
    }

    private async Task LoadRefrigeratorsAsync()
    {
        var now = DateTime.Now;
        Refrigerators.Clear();

        var refrigerators = await _context.Refrigerators
            .Include(r => r.Location)
            .Include(r => r.Measurements)
            .Where(r => r.IsActive)
            .ToListAsync();

        foreach (var r in refrigerators)
        {
            var lastMeasurement = r.Measurements
                .OrderByDescending(m => m.MeasurementDate)
                .FirstOrDefault();

            string statusText;
            string statusColor;
            string statusColorLight;
            string statusColorDark;
            string measurementInfo;

            if (lastMeasurement == null)
            {
                statusText = "Требуется измерение";
                statusColor = "#F57C00";
                statusColorLight = "#FFF9C4";
                statusColorDark = "#F57C00";
                measurementInfo = "Нет измерений";
            }
            else
            {
                var hoursSinceLastMeasurement = (now - lastMeasurement.MeasurementDate).TotalHours;
                var isNormal = lastMeasurement.Temperature >= r.MinTemp &&
                              lastMeasurement.Temperature <= r.MaxTemp;

                if (!isNormal)
                {
                    statusText = $"НАРУШЕНИЕ! {lastMeasurement.Temperature}°C (норма: {r.MinTemp}-{r.MaxTemp}°C)";
                    statusColor = "#F44336";
                    statusColorLight = "#FFEBEE";
                    statusColorDark = "#C62828";
                }
                else if (hoursSinceLastMeasurement > r.ReminderHours)
                {
                    statusText = $"Требуется измерение (последнее: {lastMeasurement.Temperature}°C)";
                    statusColor = "#F57C00";
                    statusColorLight = "#FFF9C4";
                    statusColorDark = "#F57C00";
                }
                else
                {
                    statusText = $"Норма: {lastMeasurement.Temperature}°C";
                    statusColor = "#4CAF50";
                    statusColorLight = "#E8F5E8";
                    statusColorDark = "#2E7D32";
                }

                measurementInfo = $"Последнее: {lastMeasurement.Temperature}°C ({lastMeasurement.MeasurementDate:dd.MM.yyyy HH:mm})";
            }

            Refrigerators.Add(new RefrigeratorInfoModel
            {
                RefrigeratorId = r.RefrigeratorId,
                RefrigeratorName = r.RefrigeratorName,
                LocationName = r.Location?.LocationName ?? "Не указано",
                MeasurementInfo = measurementInfo,
                StatusText = statusText,
                StatusColor = statusColor,
                StatusColorLight = statusColorLight,
                StatusColorDark = statusColorDark
            });
        }
    }

    [RelayCommand]
    private void Logout()
    {
        _mainWindowViewModel.SetCurrentUser(null);
        _navigationService.NavigateTo<LoginViewModel>();
    }

    [RelayCommand]
    private void ToggleMenu()
    {
        IsMenuOpen = !IsMenuOpen;
    }

    [RelayCommand]
    private void GoToAdmin()
    {
        _navigationService.NavigateTo<AdminViewModel>();
    }

    [RelayCommand]
    private void GoToReports()
    {
        _navigationService.NavigateTo<ReportsViewModel>();
    }

    [RelayCommand]
    private void GoToHistory()
    {
        _navigationService.NavigateTo<MeasurementHistoryViewModel>();
    }

    [RelayCommand]
    public void OpenRefrigeratorDetails(int refrigeratorId)
    {
        _navigationService.NavigateTo<RefrigeratorDetailViewModel>(refrigeratorId);
    }
}
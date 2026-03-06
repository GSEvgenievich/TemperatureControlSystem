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

namespace TemperatureControlSystem.ViewModels;

public partial class AddMeasurementViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private int? _refrigeratorId;

    [ObservableProperty]
    private ObservableCollection<RefrigeratorDisplayModel> _refrigerators = new();

    [ObservableProperty]
    private RefrigeratorDisplayModel? _selectedRefrigerator;

    [ObservableProperty]
    private Refrigerator? _selectedRefrigeratorFull;

    [ObservableProperty]
    private string _temperatureText = "0";

    [ObservableProperty]
    private string _notes = string.Empty;

    [ObservableProperty]
    private string _statusPreviewText = string.Empty;

    [ObservableProperty]
    private string _statusPreviewColor = string.Empty;

    [ObservableProperty]
    private string _statusPreviewBackground = string.Empty;

    [ObservableProperty]
    private bool _hasStatusPreview;

    [ObservableProperty]
    private bool _isNormal;

    [ObservableProperty]
    private bool _canSave;

    [ObservableProperty]
    private string _messageText = string.Empty;

    [ObservableProperty]
    private bool _hasMessage;

    [ObservableProperty]
    private bool _isSuccess;

    [ObservableProperty]
    private bool _isRefrigeratorSelectorVisible = true;

    [ObservableProperty]
    private bool _isRefrigeratorInfoVisible;

    [ObservableProperty]
    private bool _isLoading;

    public AddMeasurementViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    // Для вызова без ID (выбор холодильника)
    public void Initialize()
    {
        IsRefrigeratorSelectorVisible = true;
        IsRefrigeratorInfoVisible = false;
        _ = LoadRefrigeratorsAsync();
    }

    // Для вызова с ID (конкретный холодильник)
    public void Initialize(int refrigeratorId)
    {
        RefrigeratorId = refrigeratorId;
        IsRefrigeratorSelectorVisible = false;
        _ = LoadRefrigeratorAsync(refrigeratorId);
    }

    private async Task LoadRefrigeratorsAsync()
    {
        try
        {
            using var context = new TempControlDBContext();
            var refrigerators = await context.Refrigerators
                .Include(r => r.Location)
                .Where(r => r.IsActive)
                .ToListAsync();

            Refrigerators.Clear();
            foreach (var r in refrigerators)
            {
                Refrigerators.Add(new RefrigeratorDisplayModel
                {
                    Id = r.RefrigeratorId,
                    Name = $"{r.RefrigeratorName} ({r.Location?.LocationName})"
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки холодильников: {ex.Message}");
        }
    }

    private async Task LoadRefrigeratorAsync(int id)
    {
        try
        {
            using var context = new TempControlDBContext();
            SelectedRefrigeratorFull = await context.Refrigerators
                .Include(r => r.Location)
                .FirstOrDefaultAsync(r => r.RefrigeratorId == id);

            if (SelectedRefrigeratorFull != null)
            {
                IsRefrigeratorInfoVisible = true;
                UpdateStatusPreview();
                ValidateForm();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки холодильника: {ex.Message}");
        }
    }

    partial void OnSelectedRefrigeratorChanged(RefrigeratorDisplayModel? value)
    {
        if (value != null)
        {
            RefrigeratorId = value.Id;
            _ = LoadRefrigeratorAsync(value.Id);
        }
    }

    partial void OnTemperatureTextChanged(string value)
    {
        UpdateStatusPreview();
        ValidateForm();
    }

    private void UpdateStatusPreview()
    {
        if (SelectedRefrigeratorFull == null || string.IsNullOrWhiteSpace(TemperatureText))
        {
            HasStatusPreview = false;
            return;
        }

        if (decimal.TryParse(TemperatureText, out decimal temp))
        {
            IsNormal = temp >= SelectedRefrigeratorFull.MinTemp &&
                       temp <= SelectedRefrigeratorFull.MaxTemp;

            if (IsNormal)
            {
                StatusPreviewBackground = "#E8F5E8";
                StatusPreviewText = $"✅ В норме: {temp}°C";
                StatusPreviewColor = "#2E7D32";
            }
            else
            {
                StatusPreviewBackground = "#FFEBEE";

                if (temp < SelectedRefrigeratorFull.MinTemp)
                {
                    StatusPreviewText = $"⚠️ Ниже нормы! (минимум: {SelectedRefrigeratorFull.MinTemp}°C)";
                }
                else
                {
                    StatusPreviewText = $"⚠️ Выше нормы! (максимум: {SelectedRefrigeratorFull.MaxTemp}°C)";
                }

                StatusPreviewColor = "#C62828";
            }

            HasStatusPreview = true;
        }
        else
        {
            HasStatusPreview = false;
        }
    }

    private void ValidateForm()
    {
        // Проверяем, выбран ли холодильник
        if (SelectedRefrigeratorFull == null)
        {
            CanSave = false;
            return;
        }

        // Проверяем корректность температуры
        if (string.IsNullOrWhiteSpace(TemperatureText))
        {
            CanSave = false;
            return;
        }

        if (!decimal.TryParse(TemperatureText, out decimal temp))
        {
            CanSave = false;
            return;
        }

        // Все проверки пройдены
        CanSave = true;
    }

    [RelayCommand]
    private void IncreaseTemperature()
    {
        if (string.IsNullOrWhiteSpace(TemperatureText))
        {
            TemperatureText = "0.0";
        }

        if (decimal.TryParse(TemperatureText, out decimal temp))
        {
            temp += 0.1m;
            TemperatureText = temp.ToString("0.0");
        }
    }

    [RelayCommand]
    private void DecreaseTemperature()
    {
        if (string.IsNullOrWhiteSpace(TemperatureText))
        {
            TemperatureText = "0.0";
        }

        if (decimal.TryParse(TemperatureText, out decimal temp))
        {
            temp -= 0.1m;
            TemperatureText = temp.ToString("0.0");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_mainWindowViewModel.CurrentUser == null)
        {
            _navigationService.NavigateTo<LoginViewModel>();
            return;
        }

        if (!RefrigeratorId.HasValue && SelectedRefrigerator != null)
        {
            RefrigeratorId = SelectedRefrigerator.Id;
        }

        if (!RefrigeratorId.HasValue)
        {
            MessageText = "Ошибка: выберите холодильник";
            HasMessage = true;
            IsSuccess = false;
            return;
        }

        if (!decimal.TryParse(TemperatureText, out decimal temperature))
        {
            MessageText = "Ошибка: введите корректную температуру";
            HasMessage = true;
            IsSuccess = false;
            return;
        }

        try
        {
            IsLoading = true;

            var measurement = new Measurement
            {
                RefrigeratorId = RefrigeratorId.Value,
                UserId = _mainWindowViewModel.CurrentUser.UserId,
                MeasurementDate = DateTime.Now,
                Temperature = temperature,
                Notes = Notes
            };

            using var context = new TempControlDBContext();
            context.Measurements.Add(measurement);
            await context.SaveChangesAsync();

            MessageText = "✅ Измерение успешно сохранено!";
            HasMessage = true;
            IsSuccess = true;

            // Очищаем форму
            TemperatureText = "";
            Notes = "";

            // Возвращаемся через 1.5 секунды
            await Task.Delay(1500);
            _navigationService.GoBack();
        }
        catch (Exception ex)
        {
            MessageText = $"Ошибка при сохранении: {ex.Message}";
            HasMessage = true;
            IsSuccess = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}
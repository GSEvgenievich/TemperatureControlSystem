using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;

namespace TemperatureControlSystem.ViewModels;

public partial class RefrigeratorDetailViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private int _refrigeratorId;

    [ObservableProperty]
    private string _pageTitle = string.Empty;

    [ObservableProperty]
    private string _locationText = string.Empty;

    [ObservableProperty]
    private string _tempRangeText = string.Empty;

    [ObservableProperty]
    private string _reminderText = string.Empty;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private string _statusColor = string.Empty;

    [ObservableProperty]
    private ObservableCollection<MeasurementDisplayModel> _measurements = new();

    [ObservableProperty]
    private bool _hasMeasurements;

    [ObservableProperty]
    private bool _noChartData;

    private LineSeries<DateTimePoint> _temperatureSeries;
    private LineSeries<DateTimePoint> _minSeries;
    private LineSeries<DateTimePoint> _maxSeries;

    [ObservableProperty]
    private ObservableCollection<ISeries> _chartSeries;

    [ObservableProperty]
    private Axis[] _xAxes;

    [ObservableProperty]
    private Axis[] _yAxes;

    private Refrigerator? _refrigerator;

    // Кисти для графиков
    private static readonly SolidColorPaint BlackTextPaint = new(SKColors.Black);
    private static readonly SolidColorPaint BluePaint = new(SKColor.Parse("#007ACC"), 3);
    private static readonly SolidColorPaint WhitePaint = new(SKColors.White, 2);
    private static readonly DashEffect DashEffect = new(new float[] { 5, 3 });
    private static readonly SolidColorPaint RedPaint = new(SKColor.Parse("#F44336"), 2) { PathEffect = DashEffect };

    partial void OnRefrigeratorIdChanged(int value) => _ = LoadDataAsync();

    public RefrigeratorDetailViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
        InitializeChartSeries();
    }

    private void InitializeChartSeries()
    {
        XAxes = new[]
                {
            new Axis
            {
                Name = "Дата",
                Labeler = value => new DateTime((long)value).ToString("dd.MM"),
                TextSize = 12,
                LabelsPaint = BlackTextPaint,
                NamePaint = BlackTextPaint
            }
        };

        YAxes = new[]
        {
            new Axis
            {
                Name = "Температура (°C)",
                TextSize = 12,
                LabelsPaint = BlackTextPaint,
                NamePaint = BlackTextPaint,
                Labeler = value => $"{value:F1}°C"
            }
        };

        // Создаем серии (один раз)
        _temperatureSeries = new LineSeries<DateTimePoint>
        {
            Name = "Температура",
            Stroke = BluePaint,
            GeometrySize = 8,
            GeometryStroke = BlackTextPaint,
            Fill = null,
            LineSmoothness = 0.7,
            Values = Array.Empty<DateTimePoint>()
        };

        _minSeries = new LineSeries<DateTimePoint>
        {
            GeometrySize = 0,
            Fill = null,
            Stroke = RedPaint,
            Values = Array.Empty<DateTimePoint>(),
            LineSmoothness = 0
        };

        _maxSeries = new LineSeries<DateTimePoint>
        {
            GeometrySize = 0,
            Fill = null,
            Stroke = RedPaint,
            Values = Array.Empty<DateTimePoint>(),
            LineSmoothness = 0
        };

        // Собираем все в одну коллекцию (один раз)
        ChartSeries = new ObservableCollection<ISeries>
        {
            _temperatureSeries,
            _maxSeries,
            _minSeries
        };
    }

    public async Task LoadDataAsync()
    {
        try
        {
            await LoadRefrigeratorAsync();
            if (_refrigerator == null) return;

            UpdateDisplayInfo();
            await LoadMeasurementsAsync();
            await LoadChartDataAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
    }

    private async Task LoadRefrigeratorAsync()
    {
        using (var context = new TempControlDBContext())
        {
            _refrigerator = await context.Refrigerators
                .Include(r => r.Location)
                .FirstOrDefaultAsync(r => r.RefrigeratorId == RefrigeratorId);
        }

        if (_refrigerator == null)
        {
            await ShowErrorAndGoBack("Холодильник не найден");
            return;
        }
    }

    private void UpdateDisplayInfo()
    {
        if (_refrigerator == null) return;

        PageTitle = _refrigerator.RefrigeratorName;
        LocationText = _refrigerator.Location?.LocationName ?? "Не указано";
        TempRangeText = $"{_refrigerator.MinTemp}°C — {_refrigerator.MaxTemp}°C";
        ReminderText = $"Каждые {_refrigerator.ReminderHours} часов";
        _ = UpdateStatusAsync();
    }

    private async Task UpdateStatusAsync()
    {
        if (_refrigerator == null) return;

        using (var context = new TempControlDBContext())
        {
            var lastMeasurement = await context.Measurements
                .Where(m => m.RefrigeratorId == RefrigeratorId)
                .OrderByDescending(m => m.MeasurementDate)
                .FirstOrDefaultAsync();

            if (lastMeasurement == null)
            {
                StatusColor = "#F57C00";
                StatusText = "Нет измерений";
                return;
            }

            var now = DateTime.Now;
            var hoursSinceLast = (now - lastMeasurement.MeasurementDate).TotalHours;
            var isNormal = lastMeasurement.Temperature >= _refrigerator.MinTemp &&
                          lastMeasurement.Temperature <= _refrigerator.MaxTemp;

            if (!isNormal)
            {
                StatusColor = "#F44336";
                StatusText = $"НАРУШЕНИЕ! {lastMeasurement.Temperature}°C";
            }
            else if (hoursSinceLast > _refrigerator.ReminderHours)
            {
                StatusColor = "#F57C00";
                StatusText = $"Требуется измерение ({lastMeasurement.Temperature}°C)";
            }
            else
            {
                StatusColor = "#4CAF50";
                StatusText = $"Норма ({lastMeasurement.Temperature}°C)";
            }
        }
    }

    private async Task LoadMeasurementsAsync()
    {
        if (_refrigerator == null) return;

        using (var context = new TempControlDBContext())
        {
            var measurements = await context.Measurements
                .Where(m => m.RefrigeratorId == RefrigeratorId)
                .Include(m => m.User)
                .OrderByDescending(m => m.MeasurementDate)
                .Take(30)
                .ToListAsync();

            Measurements.Clear();

            foreach (var m in measurements)
            {
                var isNormal = m.Temperature >= _refrigerator.MinTemp &&
                              m.Temperature <= _refrigerator.MaxTemp;

                Measurements.Add(new MeasurementDisplayModel
                {
                    MeasurementId = m.MeasurementId,
                    MeasurementDate = m.MeasurementDate,
                    Temperature = m.Temperature,
                    Notes = m.Notes ?? "",
                    UserFullName = m.User?.UserFullName ?? "Неизвестно",
                    StatusText = isNormal ? "Норма" : "Нарушение",
                    StatusColor = isNormal ? "#2E7D32" : "#C62828",
                    StatusBackground = isNormal ? "#E8F5E8" : "#FFEBEE"
                });
            }

            HasMeasurements = Measurements.Any();
        }
    }

    private async Task LoadChartDataAsync()
    {
        if (_refrigerator == null) return;

        var startDate = DateTime.Today.AddDays(-6);
        var endDate = DateTime.Today;

        using var context = new TempControlDBContext();

        var measurements = await context.Measurements
            .Where(m => m.RefrigeratorId == RefrigeratorId &&
                        m.MeasurementDate >= startDate)
            .OrderBy(m => m.MeasurementDate)
            .ToListAsync();

        var minNorm = (double)_refrigerator.MinTemp;
        var maxNorm = (double)_refrigerator.MaxTemp;

        // Все даты недели
        var allDates = Enumerable.Range(0, 7)
            .Select(i => startDate.AddDays(i))
            .ToList();

        // Линии границ на всю неделю
        _minSeries.Values = allDates
            .Select(d => new DateTimePoint(d, minNorm))
            .ToArray();

        _maxSeries.Values = allDates
            .Select(d => new DateTimePoint(d, maxNorm))
            .ToArray();

        if (!measurements.Any())
        {
            _temperatureSeries.Values = Array.Empty<DateTimePoint>();
            NoChartData = true;
            return;
        }

        NoChartData = false;

        var groupedData = measurements
            .GroupBy(m => m.MeasurementDate.Date)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                Date = g.Key,
                AvgTemp = g.Average(m => (double)m.Temperature)
            })
            .ToList();

        // Только точки с измерениями
        _temperatureSeries.Values = groupedData
            .Select(d => new DateTimePoint(d.Date, d.AvgTemp))
            .ToArray();
    }

    [RelayCommand]
    private void GoBack() => _navigationService.GoBack();

    [RelayCommand]
    private void GoToHistory()
    {
        _navigationService.NavigateTo<MeasurementHistoryViewModel>(_refrigeratorId);
    }

    [RelayCommand]
    private void AddMeasurement()
    {
        _navigationService.NavigateTo<AddMeasurementViewModel>(_refrigeratorId);
    }

    private async Task ShowErrorAndGoBack(string message)
    {
        System.Diagnostics.Debug.WriteLine(message);
        GoBack();
        await Task.CompletedTask;
    }
}
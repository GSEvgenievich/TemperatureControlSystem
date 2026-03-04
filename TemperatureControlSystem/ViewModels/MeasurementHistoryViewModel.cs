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
using System.IO;
using System.Text;
using Avalonia.Animation;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;

namespace TemperatureControlSystem.ViewModels;

public partial class MeasurementHistoryViewModel : ObservableObject
{
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private int? _refrigeratorId;

    [ObservableProperty]
    private ObservableCollection<RefrigeratorDisplayModel> _refrigerators = new();

    [ObservableProperty]
    private RefrigeratorDisplayModel? _selectedRefrigerator;

    [ObservableProperty]
    private ObservableCollection<PeriodFilterItem> _periods = new();

    [ObservableProperty]
    private PeriodFilterItem? _selectedPeriod;

    [ObservableProperty]
    private ObservableCollection<StatusFilterItem> _statuses = new();

    [ObservableProperty]
    private StatusFilterItem? _selectedStatus;

    [ObservableProperty]
    private DateTimeOffset? _customStartDate;

    [ObservableProperty]
    private DateTimeOffset? _customEndDate;

    [ObservableProperty]
    private bool _isCustomDateVisible;

    [ObservableProperty]
    private ObservableCollection<MeasurementHistoryDisplayModel> _measurements = new();

    [ObservableProperty]
    private int _totalRecords;

    [ObservableProperty]
    private int _violationsCount;

    [ObservableProperty]
    private string _averageTemperature = "-";

    [ObservableProperty]
    private string _resultsTitle = "Результаты";

    [ObservableProperty]
    private bool _hasData;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isExporting;

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _pageSize = 30;

    [ObservableProperty]
    private int _totalPages = 1;

    [ObservableProperty]
    private string _pageInfo = "Стр. 1 из 1";

    [ObservableProperty]
    private bool _canGoPrev;

    [ObservableProperty]
    private bool _canGoNext;

    private TopLevel? _topLevel;

    public MeasurementHistoryViewModel(
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;

        InitializeFilters();
    }

    private void InitializeFilters()
    {
        // Периоды
        Periods = new ObservableCollection<PeriodFilterItem>
        {
            new() { Id = "all", Name = "За все время" },
            new() { Id = "today", Name = "За сегодня" },
            new() { Id = "yesterday", Name = "За вчера" },
            new() { Id = "week", Name = "За последнюю неделю" },
            new() { Id = "month", Name = "За последний месяц" },
            new() { Id = "custom", Name = "Произвольный период" }
        };
        SelectedPeriod = Periods.First();

        // Статусы
        Statuses = new ObservableCollection<StatusFilterItem>
        {
            new() { Id = "all", Name = "Все измерения" },
            new() { Id = "normal", Name = "Только норма" },
            new() { Id = "violation", Name = "Только нарушения" }
        };
        SelectedStatus = Statuses.First();
    }

    public async Task InitializeAsync(int? refrigeratorId = null)
    {
        RefrigeratorId = refrigeratorId;
        await LoadRefrigeratorsAsync();
    }

    private async Task LoadRefrigeratorsAsync()
    {
        try
        {
            using var context = new TempControlDBContext();
            var refrigerators = await context.Refrigerators
                .Include(r => r.Location)
                .Where(r => r.IsActive)
                .OrderBy(r => r.RefrigeratorName)
                .ToListAsync();

            Refrigerators.Clear();

            Refrigerators.Add(new RefrigeratorDisplayModel
            {
                Id = 0,
                Name = "Все холодильники"
            });

            foreach (var r in refrigerators)
            {
                Refrigerators.Add(new RefrigeratorDisplayModel
                {
                    Id = r.RefrigeratorId,
                    Name = $"{r.RefrigeratorName} ({r.Location?.LocationName})"
                });
            }

            if (RefrigeratorId.HasValue)
            {
                SelectedRefrigerator = Refrigerators.FirstOrDefault(r => r.Id == RefrigeratorId.Value);
            }
            else
            {
                SelectedRefrigerator = Refrigerators.FirstOrDefault();
            }

            await LoadMeasurementsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки холодильников: {ex.Message}");
        }
    }

    partial void OnSelectedPeriodChanged(PeriodFilterItem? value)
    {
        try
        {
            IsCustomDateVisible = value?.Id == "custom";
            if (value?.Id != "custom")
            {
                CustomStartDate = null;
                CustomEndDate = null;
            }
            CurrentPage = 1;
            _ = LoadMeasurementsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при изменении периода: {ex.Message}");
        }
    }

    partial void OnSelectedRefrigeratorChanged(RefrigeratorDisplayModel? value)
    {
        try
        {
            CurrentPage = 1;
            _ = LoadMeasurementsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при изменении холодильника: {ex.Message}");
        }
    }

    partial void OnSelectedStatusChanged(StatusFilterItem? value)
    {
        try
        {
            CurrentPage = 1;
            _ = LoadMeasurementsAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка при изменении статуса: {ex.Message}");
        }
    }

    partial void OnCustomStartDateChanged(DateTimeOffset? value)
    {
        if (value.HasValue && CustomEndDate.HasValue)
        {
            _ = LoadMeasurementsAsync();
        }
    }

    partial void OnCustomEndDateChanged(DateTimeOffset? value)
    {
        if (value.HasValue && CustomStartDate.HasValue)
        {
            _ = LoadMeasurementsAsync();
        }
    }

    [RelayCommand]
    private async Task ResetFiltersAsync()
    {
        SelectedRefrigerator = Refrigerators.FirstOrDefault();
        SelectedPeriod = Periods.First();
        SelectedStatus = Statuses.First();
        CustomStartDate = null;
        CustomEndDate = null;
        CurrentPage = 1;

        await LoadMeasurementsAsync();
    }

    [RelayCommand]
    private async Task LoadMeasurementsAsync()
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            using var context = new TempControlDBContext();

            // Базовый запрос
            var query = context.Measurements
                .Include(m => m.Refrigerator)
                    .ThenInclude(r => r.Location)
                .Include(m => m.User)
                .AsQueryable();

            // Фильтр по холодильнику
            if (SelectedRefrigerator?.Id > 0)
            {
                query = query.Where(m => m.RefrigeratorId == SelectedRefrigerator.Id);
            }

            // Фильтр по дате
            var today = DateTime.Today;

            if (SelectedPeriod != null)
            {
                switch (SelectedPeriod.Id)
                {
                    case "today":
                        query = query.Where(m => m.MeasurementDate >= today);
                        break;
                    case "yesterday":
                        var yesterday = today.AddDays(-1);
                        query = query.Where(m => m.MeasurementDate >= yesterday && m.MeasurementDate < today);
                        break;
                    case "week":
                        query = query.Where(m => m.MeasurementDate >= today.AddDays(-7));
                        break;
                    case "month":
                        query = query.Where(m => m.MeasurementDate >= today.AddMonths(-1));
                        break;
                    case "custom":
                        if (CustomStartDate.HasValue)
                        {
                            var start = CustomStartDate.Value.Date;
                            query = query.Where(m => m.MeasurementDate >= start);
                        }
                        if (CustomEndDate.HasValue)
                        {
                            var end = CustomEndDate.Value.Date.AddDays(1);
                            query = query.Where(m => m.MeasurementDate <= end);
                        }
                        break;
                }
            }

            // Получаем все данные для фильтрации статуса
            var allMeasurements = await query
                .OrderByDescending(m => m.MeasurementDate)
                .ToListAsync();

            // Фильтр по статусу
            var filteredMeasurements = new List<Measurement>();
            var violations = new List<Measurement>();

            foreach (var m in allMeasurements)
            {
                if (m.Refrigerator != null)
                {
                    var isNormal = m.Temperature >= m.Refrigerator.MinTemp &&
                                  m.Temperature <= m.Refrigerator.MaxTemp;

                    if (SelectedStatus != null)
                    {
                        if (SelectedStatus.Id == "normal" && !isNormal) continue;
                        if (SelectedStatus.Id == "violation" && isNormal) continue;
                    }

                    filteredMeasurements.Add(m);
                    if (!isNormal) violations.Add(m);
                }
            }

            // Обновляем статистику
            TotalRecords = filteredMeasurements.Count;
            ViolationsCount = violations.Count;

            if (filteredMeasurements.Any())
            {
                var avgTemp = filteredMeasurements.Average(m => (double)m.Temperature);
                AverageTemperature = avgTemp.ToString("0.0") + "°C";
            }
            else
            {
                AverageTemperature = "-";
            }

            ResultsTitle = $"Результаты ({TotalRecords} записей)";

            if (TotalRecords == 0)
            {
                CurrentPage = 1;
                TotalPages = 1;
                PageInfo = "Стр. 1 из 1";
                CanGoPrev = false;
                CanGoNext = false;

                // Очищаем список
                Measurements.Clear();
                HasData = false;
                return;
            }

            // Пагинация
            TotalPages = (int)Math.Ceiling((double)TotalRecords / PageSize);
            CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
            PageInfo = $"Стр. {CurrentPage} из {TotalPages}";
            CanGoPrev = CurrentPage > 1;
            CanGoNext = CurrentPage < TotalPages;

            // Применяем пагинацию
            var pageMeasurements = filteredMeasurements
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            // Формируем отображаемые данные
            Measurements.Clear();

            foreach (var m in pageMeasurements)
            {
                var isNormal = m.Temperature >= m.Refrigerator.MinTemp &&
                              m.Temperature <= m.Refrigerator.MaxTemp;

                Measurements.Add(new MeasurementHistoryDisplayModel
                {
                    MeasurementId = m.MeasurementId,
                    MeasurementDate = m.MeasurementDate,
                    RefrigeratorName = m.Refrigerator?.RefrigeratorName ?? "Неизвестно",
                    LocationName = m.Refrigerator?.Location?.LocationName ?? "Не указано",
                    Temperature = m.Temperature,
                    UserFullName = m.User?.UserFullName ?? "Неизвестно",
                    Notes = m.Notes ?? "",
                    StatusText = isNormal ? "Норма" : "Нарушение",
                    StatusBackground = isNormal ? "#E8F5E8" : "#FFEBEE",
                    StatusForeground = isNormal ? "#2E7D32" : "#C62828"
                });
            }

            HasData = Measurements.Any();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки измерений: {ex.Message}");
            Measurements.Clear();
            HasData = false;
            TotalRecords = 0;
            TotalPages = 1;
            CurrentPage = 1;
            PageInfo = "Стр. 1 из 1";
            CanGoPrev = false;
            CanGoNext = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task PrevPageAsync()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            await LoadMeasurementsAsync();
        }
    }

    [RelayCommand]
    private async Task NextPageAsync()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            await LoadMeasurementsAsync();
        }
    }

    [RelayCommand]
    private async Task ExportToCsvAsync()
    {
        if (!Measurements.Any() || IsExporting) return;

        try
        {
            IsExporting = true;

            if (_topLevel == null) return;

            var storage = _topLevel.StorageProvider;

            if (storage.CanSave)
            {
                await SaveFileWithPickerAsync(storage);
            }
            else
            {
                await SaveFileAlternativeAsync(_topLevel);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка экспорта: {ex.Message}");
        }
        finally
        {
            IsExporting = false;
        }
    }

    private async Task SaveFileWithPickerAsync(IStorageProvider storage)
    {
        var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить отчет",
            DefaultExtension = "csv",
            SuggestedFileName = $"Измерения_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            FileTypeChoices = new[]
            {
            new FilePickerFileType("CSV файлы") { Patterns = new[] { "*.csv" } },
            new FilePickerFileType("Все файлы") { Patterns = new[] { "*.*" } }
        }
        });

        if (file != null)
        {
            // Создаем содержимое CSV
            var content = GenerateCsvContent();

            // Записываем в файл
            await using var stream = await file.OpenWriteAsync();
            await using var writer = new StreamWriter(stream, Encoding.UTF8);
            await writer.WriteAsync(content);
            await writer.FlushAsync(); 
        }
    }

    public void SetTopLevel(TopLevel? topLevel)
    {
        _topLevel = topLevel;
    }

    private async Task SaveFileAlternativeAsync(TopLevel topLevel)
    {
        var storage = topLevel.StorageProvider;

        if (storage.CanPickFolder)
        {
            var folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Выберите папку для сохранения",
                AllowMultiple = false
            });

            if (folders.Count > 0)
            {
                var folder = folders[0];
                var fileName = $"Измерения_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                var file = await folder.CreateFileAsync(fileName);

                if (file != null)
                {
                    var content = GenerateCsvContent();

                    await using var stream = await file.OpenWriteAsync();
                    await using var writer = new StreamWriter(stream, Encoding.UTF8);
                    await writer.WriteAsync(content);
                    await writer.FlushAsync();
                }
            }
        }
        else
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"Измерения_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

            var content = GenerateCsvContent();
            await File.WriteAllTextAsync(tempPath, content, Encoding.UTF8);
        }
    }

    private string GenerateCsvContent()
    {
        var sb = new StringBuilder();

        // Заголовки
        sb.AppendLine("Дата и время;Холодильник;Локация;Температура;Статус;Кто измерил;Примечание");

        // Данные
        foreach (var m in Measurements)
        {
            sb.AppendLine($"{m.MeasurementDate:dd.MM.yyyy HH:mm};{m.RefrigeratorName};{m.LocationName};{m.Temperature:F1}°C;{m.StatusText};{m.UserFullName};{m.Notes}");
        }

        return sb.ToString();
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}
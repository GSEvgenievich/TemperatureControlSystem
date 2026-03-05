// ViewModels/ReportsViewModel.cs
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Infrastructure;
using TemperatureControlSystem.Models;
using TemperatureControlSystem.Services;

namespace TemperatureControlSystem.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly IPlatformInfo _platformInfo;
    private TopLevel? _topLevel;

    [ObservableProperty]
    private ObservableCollection<ReportTypeItem> _reportTypes = new();

    [ObservableProperty]
    private ReportTypeItem? _selectedReportType;

    [ObservableProperty]
    private ObservableCollection<RefrigeratorDisplayModel> _refrigerators = new();

    [ObservableProperty]
    private RefrigeratorDisplayModel? _selectedRefrigerator;

    [ObservableProperty]
    private DateTimeOffset? _startDate;

    [ObservableProperty]
    private DateTimeOffset? _endDate;

    [ObservableProperty]
    private bool _isRefrigeratorSelectorVisible;

    [ObservableProperty]
    private bool _isPreviewVisible;

    [ObservableProperty]
    private string _reportTitle = string.Empty;

    [ObservableProperty]
    private string _periodInfo = string.Empty;

    [ObservableProperty]
    private ObservableCollection<object> _reportData = new();

    [ObservableProperty]
    private string _summaryText = string.Empty;

    [ObservableProperty]
    private bool _hasData;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isDesktop;

    [ObservableProperty]
    private bool _isMenuOpen;

    public ReportsViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        IPlatformInfo platformInfo)
    {
        _context = context;
        _navigationService = navigationService;
        _platformInfo = platformInfo;

        _isDesktop = _platformInfo.IsDesktop;

        InitializeReportTypes();
        InitializeDates();
    }

    public void SetTopLevel(TopLevel? topLevel)
    {
        _topLevel = topLevel;
    }

    private void InitializeReportTypes()
    {
        ReportTypes = new ObservableCollection<ReportTypeItem>
        {
            new() { Id = "journal", Name = "📋 Журнал учета температуры", Description = "Все измерения за период" },
            new() { Id = "current", Name = "⚠️ Текущие нарушения", Description = "Холодильники с последним нарушением" },
            new() { Id = "refrigerator", Name = "❄️ Отчет по холодильнику", Description = "Детальная информация по конкретному холодильнику" }
        };
        SelectedReportType = ReportTypes.First();
    }

    private void InitializeDates()
    {
        StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        EndDate = DateTime.Now;
    }

    public async Task InitializeAsync()
    {
        await LoadRefrigeratorsAsync();
    }

    private async Task LoadRefrigeratorsAsync()
    {
        try
        {
            var refrigerators = await _context.Refrigerators
                .Include(r => r.Location)
                .Where(r => r.IsActive)
                .OrderBy(r => r.RefrigeratorName)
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

            if (Refrigerators.Any())
            {
                SelectedRefrigerator = Refrigerators.First();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки холодильников: {ex.Message}");
        }
    }

    partial void OnSelectedReportTypeChanged(ReportTypeItem? value)
    {
        IsRefrigeratorSelectorVisible = value?.Id == "refrigerator";
        IsPreviewVisible = false;
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        if (SelectedReportType == null) return;

        IsLoading = true;
        IsPreviewVisible = false;
        ReportData.Clear();

        try
        {
            switch (SelectedReportType.Id)
            {
                case "journal":
                    await GenerateJournalReportAsync();
                    break;
                case "current":
                    await GenerateCurrentViolationsReportAsync();
                    break;
                case "refrigerator":
                    await GenerateRefrigeratorReportAsync();
                    break;
            }

            HasData = ReportData.Any();
            IsPreviewVisible = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка формирования отчета: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task GenerateJournalReportAsync()
    {
        if (!StartDate.HasValue || !EndDate.HasValue) return;

        var start = StartDate.Value.Date;
        var end = EndDate.Value.Date.AddDays(1);

        var measurements = await _context.Measurements
            .Include(m => m.Refrigerator)
                .ThenInclude(r => r.Location)
            .Include(m => m.User)
            .Where(m => m.MeasurementDate >= start && m.MeasurementDate <= end)
            .OrderBy(m => m.MeasurementDate)
            .ToListAsync();

        ReportTitle = "Журнал учета температуры";
        PeriodInfo = $"за период с {start:dd.MM.yyyy} по {EndDate:dd.MM.yyyy}";

        foreach (var m in measurements)
        {
            var isNormal = m.Temperature >= m.Refrigerator.MinTemp &&
                          m.Temperature <= m.Refrigerator.MaxTemp;

            ReportData.Add(new ReportJournalItem
            {
                MeasurementDate = m.MeasurementDate,
                RefrigeratorName = m.Refrigerator?.RefrigeratorName ?? "Неизвестно",
                LocationName = m.Refrigerator?.Location?.LocationName ?? "Не указано",
                Temperature = m.Temperature,
                UserFullName = m.User?.UserFullName ?? "Неизвестно",
                Notes = m.Notes ?? "",
                IsNormal = isNormal,
                StatusText = isNormal ? "Норма" : "Нарушение",
                StatusBackground = isNormal ? "#E8F5E8" : "#FFEBEE",
                StatusForeground = isNormal ? "#2E7D32" : "#C62828"
            });
        }

        var violationsCount = ReportData.Cast<ReportJournalItem>().Count(x => !x.IsNormal);
        var avgTemp = ReportData.Any() ? ReportData.Cast<ReportJournalItem>().Average(x => (double)x.Temperature) : 0;

        SummaryText = $"Всего записей: {ReportData.Count} | " +
                     $"Нарушений: {violationsCount} | " +
                     $"Средняя температура: {avgTemp:F1}°C";
    }

    private async Task GenerateCurrentViolationsReportAsync()
    {
        var refrigerators = await _context.Refrigerators
            .Include(r => r.Location)
            .Where(r => r.IsActive)
            .ToListAsync();

        foreach (var r in refrigerators)
        {
            var lastMeasurement = await _context.Measurements
                .Where(m => m.RefrigeratorId == r.RefrigeratorId)
                .OrderByDescending(m => m.MeasurementDate)
                .FirstOrDefaultAsync();

            r.Measurements = lastMeasurement != null
                ? new List<Measurement> { lastMeasurement }
                : new List<Measurement>();
        }

        ReportTitle = "Отчет о текущих нарушениях";
        PeriodInfo = $"по состоянию на {DateTime.Now:dd.MM.yyyy HH:mm}";
        ReportData.Clear();

        foreach (var r in refrigerators)
        {
            var lastMeasurement = r.Measurements.FirstOrDefault();
            if (lastMeasurement == null) continue;

            var isNormal = lastMeasurement.Temperature >= r.MinTemp &&
                          lastMeasurement.Temperature <= r.MaxTemp;

            if (!isNormal)
            {
                ReportData.Add(new CurrentViolationItem
                {
                    MeasurementDate = lastMeasurement.MeasurementDate,
                    RefrigeratorName = r.RefrigeratorName,
                    LocationName = r.Location?.LocationName ?? "Не указано",
                    Temperature = lastMeasurement.Temperature,
                    UserFullName = lastMeasurement.User?.UserFullName ?? "Неизвестно",
                    Notes = lastMeasurement.Notes ?? "",
                    IsNormal = false,
                    StatusText = "Нарушение",
                    StatusBackground = "#FFEBEE",
                    StatusForeground = "#C62828",
                    MinNormal = r.MinTemp,
                    MaxNormal = r.MaxTemp,
                    Deviation = lastMeasurement.Temperature < r.MinTemp
                        ? $"ниже на {r.MinTemp - lastMeasurement.Temperature:F1}°C"
                        : $"выше на {lastMeasurement.Temperature - r.MaxTemp:F1}°C"
                });
            }
        }

        SummaryText = $"Всего нарушений: {ReportData.Count}";
    }

    private async Task GenerateRefrigeratorReportAsync()
    {
        if (SelectedRefrigerator == null || !StartDate.HasValue || !EndDate.HasValue) return;

        var start = StartDate.Value.Date;
        var end = EndDate.Value.Date.AddDays(1);

        var refrigerator = await _context.Refrigerators
            .Include(r => r.Location)
            .FirstOrDefaultAsync(r => r.RefrigeratorId == SelectedRefrigerator.Id);

        if (refrigerator == null) return;

        var measurements = await _context.Measurements
            .Include(m => m.User)
            .Where(m => m.RefrigeratorId == SelectedRefrigerator.Id &&
                       m.MeasurementDate >= start && m.MeasurementDate <= end)
            .OrderBy(m => m.MeasurementDate)
            .ToListAsync();

        ReportTitle = $"Отчет по холодильнику: {refrigerator.RefrigeratorName}";
        PeriodInfo = $"за период с {start:dd.MM.yyyy} по {EndDate:dd.MM.yyyy}";

        foreach (var m in measurements)
        {
            var isNormal = m.Temperature >= refrigerator.MinTemp &&
                          m.Temperature <= refrigerator.MaxTemp;

            ReportData.Add(new ReportJournalItem
            {
                MeasurementDate = m.MeasurementDate,
                Temperature = m.Temperature,
                UserFullName = m.User?.UserFullName ?? "Неизвестно",
                Notes = m.Notes ?? "",
                IsNormal = isNormal,
                StatusText = isNormal ? "Норма" : "Нарушение",
                StatusBackground = isNormal ? "#E8F5E8" : "#FFEBEE",
                StatusForeground = isNormal ? "#2E7D32" : "#C62828"
            });
        }

        var violationsCount = ReportData.Cast<ReportJournalItem>().Count(x => !x.IsNormal);
        var avgTemp = ReportData.Any() ? ReportData.Cast<ReportJournalItem>().Average(x => (double)x.Temperature) : 0;

        SummaryText = $"Всего измерений: {ReportData.Count} | " +
                     $"Нарушений: {violationsCount} | " +
                     $"Норма: {refrigerator.MinTemp}°C - {refrigerator.MaxTemp}°C | " +
                     $"Средняя t°: {avgTemp:F1}°C";
    }

    [RelayCommand]
    private async Task ExportToPdfAsync()
    {
        if (!ReportData.Any() || _topLevel == null) return;

        try
        {
            var storage = _topLevel.StorageProvider;

            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить PDF отчет",
                DefaultExtension = "pdf",
                SuggestedFileName = $"report_{DateTime.Now:yyyyMMdd_HHmmss}",
                FileTypeChoices = new[]
                {
                new FilePickerFileType("PDF файлы") { Patterns = new[] { "*.pdf" } },
                new FilePickerFileType("Все файлы") { Patterns = new[] { "*.*" } }
            }
            });

            if (file != null)
            {
                var pdfBytes = await Task.Run(() =>
                    CreatePDFHelper.GeneratePdfBytes(
                        ReportTitle,
                        PeriodInfo,
                        SummaryText,
                        ReportData,
                        SelectedReportType?.Id ?? "journal"));

                await using var stream = await file.OpenWriteAsync();
                await stream.WriteAsync(pdfBytes, 0, pdfBytes.Length);
                await stream.FlushAsync();

                System.Diagnostics.Debug.WriteLine($"PDF успешно сохранен");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка создания PDF: {ex.Message}");
        }
    }


    [RelayCommand]
    private void ToggleMenu()
    {
        IsMenuOpen = !IsMenuOpen;
    }

    [RelayCommand]
    private async Task ExportToCsvAsync()
    {
        if (!ReportData.Any() || _topLevel == null) return;

        try
        {
            var storage = _topLevel.StorageProvider;

            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить отчет",
                DefaultExtension = "csv",
                SuggestedFileName = $"{ReportTitle}_{DateTime.Now:yyyyMMdd_HHmmss}",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("CSV файлы") { Patterns = new[] { "*.csv" } },
                    new FilePickerFileType("Все файлы") { Patterns = new[] { "*.*" } }
                }
            });

            if (file != null)
            {
                var content = GenerateCsvContent();
                await using var stream = await file.OpenWriteAsync();
                await using var writer = new StreamWriter(stream, Encoding.UTF8);
                await writer.WriteAsync(content);
                await writer.FlushAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка экспорта: {ex.Message}");
        }
    }

    private string GenerateCsvContent()
    {
        var sb = new StringBuilder();

        if (SelectedReportType?.Id == "journal")
        {
            sb.AppendLine("Дата и время;Холодильник;Локация;Температура;Статус;Кто измерил;Примечание");
            foreach (var item in ReportData.Cast<ReportJournalItem>())
            {
                sb.AppendLine($"{item.MeasurementDate:dd.MM.yyyy HH:mm};{item.RefrigeratorName};{item.LocationName};{item.Temperature:F1}°C;{item.StatusText};{item.UserFullName};{item.Notes}");
            }
        }
        else if (SelectedReportType?.Id == "current")
        {
            sb.AppendLine("Холодильник;Локация;Дата последнего измерения;Температура;Норма;Отклонение");
            foreach (var item in ReportData.Cast<CurrentViolationItem>())
            {
                sb.AppendLine($"{item.RefrigeratorName};{item.LocationName};{item.MeasurementDate:dd.MM.yyyy HH:mm};{item.Temperature:F1}°C;{item.MinNormal}°C-{item.MaxNormal}°C;{item.Deviation}");
            }
        }
        else if (SelectedReportType?.Id == "refrigerator")
        {
            sb.AppendLine("Дата и время;Температура;Статус;Кто измерил;Примечание");
            foreach (var item in ReportData.Cast<ReportJournalItem>())
            {
                sb.AppendLine($"{item.MeasurementDate:dd.MM.yyyy HH:mm};{item.Temperature:F1}°C;{item.StatusText};{item.UserFullName};{item.Notes}");
            }
        }

        return sb.ToString();
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigationService.GoBack();
    }
}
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

public partial class RefrigeratorsViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private ObservableCollection<RefrigeratorFullDisplayModel> _refrigerators = new();

    [ObservableProperty]
    private RefrigeratorFullDisplayModel? _selectedRefrigerator;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showInactive = true;

    [ObservableProperty]
    private bool _isLoading;

    public RefrigeratorsViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    public async Task LoadRefrigeratorsAsync()
    {
        await LoadRefrigeratorsAsync(SearchText);
    }

    private async Task LoadRefrigeratorsAsync(string searchText = "")
    {
        try
        {
            IsLoading = true;

            var query = _context.Refrigerators
                .Include(r => r.Location)
                .Include(r => r.Measurements)
                .AsQueryable();

            // Фильтр по поиску
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var search = searchText.ToLower();
                query = query.Where(r =>
                    r.RefrigeratorName.ToLower().Contains(search) ||
                    (r.Location != null && r.Location.LocationName.ToLower().Contains(search)));
            }

            // Фильтр по активности
            if (!ShowInactive)
            {
                query = query.Where(r => r.IsActive);
            }

            var refrigerators = await query
                .OrderBy(r => r.RefrigeratorName)
                .ToListAsync();

            Refrigerators.Clear();

            foreach (var r in refrigerators)
            {
                Refrigerators.Add(new RefrigeratorFullDisplayModel
                {
                    RefrigeratorId = r.RefrigeratorId,
                    RefrigeratorName = r.RefrigeratorName,
                    LocationId = r.LocationId,
                    LocationName = r.Location?.LocationName ?? "Не указано",
                    MinTemp = r.MinTemp,
                    MaxTemp = r.MaxTemp,
                    ReminderHours = r.ReminderHours,
                    IsActive = r.IsActive,
                    TotalMeasurements = r.Measurements?.Count ?? 0,
                    RefrigeratorObject = r
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки холодильников: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadRefrigeratorsAsync(value);
    }

    partial void OnShowInactiveChanged(bool value)
    {
        _ = LoadRefrigeratorsAsync(SearchText);
    }

    [RelayCommand]
    private void AddRefrigerator()
    {
        _navigationService.NavigateTo<RefrigeratorEditViewModel>("add");
    }

    [RelayCommand]
    private void EditRefrigerator()
    {
        if (SelectedRefrigerator == null) return;

        _navigationService.NavigateTo<RefrigeratorEditViewModel>(SelectedRefrigerator.RefrigeratorId);
    }

    [RelayCommand]
    private async Task DeleteRefrigeratorAsync()
    {
        if (SelectedRefrigerator == null) return;

        // Проверяем, есть ли измерения
        if (SelectedRefrigerator.TotalMeasurements > 0)
        {
            try
            {
                var refrigerator = await _context.Refrigerators.FindAsync(SelectedRefrigerator.RefrigeratorId);
                if (refrigerator != null)
                {
                    refrigerator.IsActive = false;
                    await _context.SaveChangesAsync();
                    await LoadRefrigeratorsAsync(SearchText);
                    SelectedRefrigerator = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Ошибка", $"Не удалось деактивировать холодильник: {ex.Message}");
            }
            return;
        }

        try
        {
            var refrigerator = await _context.Refrigerators.FindAsync(SelectedRefrigerator.RefrigeratorId);
            if (refrigerator != null)
            {
                _context.Refrigerators.Remove(refrigerator);
                await _context.SaveChangesAsync();
                await LoadRefrigeratorsAsync(SearchText);
                SelectedRefrigerator = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Ошибка", $"Не удалось удалить холодильник: {ex.Message}");
        }
    }

    [RelayCommand]
    private void SelectRefrigerator(RefrigeratorFullDisplayModel refrigerator)
    {
        SelectedRefrigerator = refrigerator;
    }
}
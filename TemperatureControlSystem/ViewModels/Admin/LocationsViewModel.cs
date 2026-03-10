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

public partial class LocationsViewModel : ObservableObject
{
    private readonly TempControlDBContext _context;
    private readonly NavigationService _navigationService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private ObservableCollection<LocationDisplayModel> _locations = new();

    [ObservableProperty]
    private LocationDisplayModel? _selectedLocation;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public LocationsViewModel(
        TempControlDBContext context,
        NavigationService navigationService,
        MainWindowViewModel mainWindowViewModel)
    {
        _context = context;
        _navigationService = navigationService;
        _mainWindowViewModel = mainWindowViewModel;
    }

    public async Task LoadLocationsAsync()
    {
        await LoadLocationsAsync(SearchText);
    }

    private async Task LoadLocationsAsync(string searchText = "")
    {
        try
        {
            IsLoading = true;

            var query = _context.Locations
                .Include(l => l.Refrigerators)
                .ThenInclude(r => r.Measurements)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var search = searchText.ToLower();
                query = query.Where(l => l.LocationName.ToLower().Contains(search));
            }

            var locations = await query
                .OrderBy(l => l.LocationName)
                .ToListAsync();

            Locations.Clear();

            foreach (var l in locations)
            {
                Locations.Add(new LocationDisplayModel
                {
                    LocationId = l.LocationId,
                    LocationName = l.LocationName,
                    RefrigeratorsCount = l.Refrigerators?.Count ?? 0,
                    MeasurementsCount = l.Refrigerators?
                        .SelectMany(r => r.Measurements)
                        .Count() ?? 0,
                    LocationObject = l
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки локаций: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadLocationsAsync(value);
    }

    [RelayCommand]
    private void AddLocation()
    {
        _navigationService.NavigateTo<LocationEditViewModel>("add");
    }

    [RelayCommand]
    private void EditLocation()
    {
        if (SelectedLocation == null) return;

        _navigationService.NavigateTo<LocationEditViewModel>(SelectedLocation.LocationId);
    }

    [RelayCommand]
    private async Task DeleteLocationAsync()
    {
        if (SelectedLocation == null) return;

        if (SelectedLocation.RefrigeratorsCount > 0)
        {
            System.Diagnostics.Debug.WriteLine("Невозможно удалить",
                $"В локации '{SelectedLocation.LocationName}' есть холодильники.\nСначала переместите или удалите их.");
            return;
        }

        try
        {
            var location = await _context.Locations.FindAsync(SelectedLocation.LocationId);
            if (location != null)
            {
                _context.Locations.Remove(location);
                await _context.SaveChangesAsync();
                await LoadLocationsAsync(SearchText);
                SelectedLocation = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Ошибка", $"Не удалось удалить локацию: {ex.Message}");
        }
    }

    [RelayCommand]
    private void SelectLocation(LocationDisplayModel location)
    {
        SelectedLocation = location;
    }
}
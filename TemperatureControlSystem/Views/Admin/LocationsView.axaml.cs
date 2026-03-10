using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using System;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Views.Admin;

public partial class LocationsView : UserControl
{
    private Border? _selectedBorder;

    public LocationsView()
    {
        InitializeComponent();
    }

    private void OnLocationRowPointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is LocationDisplayModel location)
        {
            if (DataContext is ViewModels.Admin.LocationsViewModel viewModel)
            {
                // Снимаем выделение с предыдущей строки
                if (_selectedBorder != null && _selectedBorder != border)
                {
                    _selectedBorder.Background = new SolidColorBrush(Colors.White);
                    _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#E0E0E0"));
                    _selectedBorder.BorderThickness = new Thickness(1);
                }

                // Выделяем текущую строку
                viewModel.SelectLocationCommand.Execute(location);

                border.Background = new SolidColorBrush(Color.Parse("#E3F2FD"));
                border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                border.BorderThickness = new Thickness(2);

                _selectedBorder = border;
                e.Handled = true;
            }
        }
    }

    private void OnLocationRowPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is LocationDisplayModel location)
        {
            if (DataContext is ViewModels.Admin.LocationsViewModel viewModel)
            {
                if (_selectedBorder == border)
                {
                    // Выделенный элемент при наведении
                    border.Background = new SolidColorBrush(Color.Parse("#BBDEFB"));
                }
                else
                {
                    // Обычный элемент при наведении
                    border.Background = new SolidColorBrush(Color.Parse("#F5F5F5"));
                    border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                    border.BorderThickness = new Thickness(2);
                }
            }
        }
    }

    private void OnLocationRowPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is LocationDisplayModel location)
        {
            if (DataContext is ViewModels.Admin.LocationsViewModel viewModel)
            {
                if (_selectedBorder == border)
                {
                    // Возвращаем стиль выделенного элемента
                    border.Background = new SolidColorBrush(Color.Parse("#E3F2FD"));
                    border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                    border.BorderThickness = new Thickness(2);
                }
                else
                {
                    // Возвращаем обычный стиль
                    border.Background = new SolidColorBrush(Colors.White);
                    border.BorderBrush = new SolidColorBrush(Color.Parse("#E0E0E0"));
                    border.BorderThickness = new Thickness(1);
                }
            }
        }
    }
}
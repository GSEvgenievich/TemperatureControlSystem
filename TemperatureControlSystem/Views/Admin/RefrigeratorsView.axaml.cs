using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using System;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Views.Admin;

public partial class RefrigeratorsView : UserControl
{
    private Border? _selectedBorder;

    public RefrigeratorsView()
    {
        InitializeComponent();
    }

    private void OnRefrigeratorRowPointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is RefrigeratorFullDisplayModel refrigerator)
        {
            if (DataContext is ViewModels.Admin.RefrigeratorsViewModel viewModel)
            {
                // Снимаем выделение с предыдущей строки
                if (_selectedBorder != null && _selectedBorder != border)
                {
                    _selectedBorder.Background = new SolidColorBrush(Colors.White);
                    _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#E0E0E0"));
                    _selectedBorder.BorderThickness = new Thickness(1);
                }

                // Выделяем текущую строку
                viewModel.SelectRefrigeratorCommand.Execute(refrigerator);

                border.Background = new SolidColorBrush(Color.Parse("#E3F2FD"));
                border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                border.BorderThickness = new Thickness(2);

                _selectedBorder = border;
                e.Handled = true;
            }
        }
    }

    private void OnRefrigeratorRowPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is RefrigeratorFullDisplayModel refrigerator)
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

    private void OnRefrigeratorRowPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is RefrigeratorFullDisplayModel refrigerator)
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
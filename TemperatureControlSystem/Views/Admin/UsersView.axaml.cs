using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Linq;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Views.Admin;

public partial class UsersView : UserControl
{
    private Border _selectedBorder;

    public UsersView()
    {
        InitializeComponent();
    }

    private void OnUserRowPointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is UserDisplayModel user)
        {
            if (DataContext is ViewModels.Admin.UsersViewModel viewModel)
            {
                // Снимаем выделение с предыдущей строки
                if (_selectedBorder != null)
                {
                    _selectedBorder.Background = new SolidColorBrush(Colors.White);
                    _selectedBorder.BorderBrush = new SolidColorBrush(Color.Parse("#E0E0E0"));
                    _selectedBorder.BorderThickness = new Thickness(1);
                }

                // Выделяем текущую строку
                viewModel.SelectUserCommand.Execute(user);
                border.Background = new SolidColorBrush(Color.Parse("#E3F2FD"));
                border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                border.BorderThickness = new Thickness(2);
                _selectedBorder = border;

                e.Handled = true;
            }
        }
    }

    private void OnUserRowPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is UserDisplayModel user)
        {
            if (DataContext is ViewModels.Admin.UsersViewModel viewModel)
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

    private void OnUserRowPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is UserDisplayModel user)
        {
            if (DataContext is ViewModels.Admin.UsersViewModel viewModel)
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
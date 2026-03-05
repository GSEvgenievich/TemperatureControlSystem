using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace TemperatureControlSystem.Views;

public partial class ReportsView : UserControl
{
    private Border? _selectedReportTypeBorder;

    public ReportsView()
    {
        InitializeComponent();

        AttachedToVisualTree += OnAttachedToVisualTree;
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (DataContext is ViewModels.ReportsViewModel viewModel)
        {
            viewModel.SetTopLevel(e.Root as TopLevel);
        }
    }

    private void OnReportTypePointerEntered(object sender, PointerEventArgs e)
    {
        if (sender is Border border)
        {
            if (border == _selectedReportTypeBorder)
            {
                border.BorderBrush = new SolidColorBrush(Color.Parse("#005A9E"));
            }
            else
            {
                border.BorderThickness = new Avalonia.Thickness(2);
                border.BorderBrush = new SolidColorBrush(Color.Parse("#005A9E"));
            }
        }
    }

    private void OnReportTypePointerExited(object sender, PointerEventArgs e)
    {
        if (sender is Border border && border.DataContext is Models.ReportTypeItem reportType)
        {
            if (_selectedReportTypeBorder == border)
            {
                border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
            }
            else
            {
                border.BorderThickness = new Avalonia.Thickness(0);
            }
        }
    }

    private void OnReportTypePointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is Models.ReportTypeItem reportType)
        {
            if (DataContext is ViewModels.ReportsViewModel viewModel)
            {
                if (_selectedReportTypeBorder != null && _selectedReportTypeBorder != border)
                {
                    if (_selectedReportTypeBorder.DataContext is Models.ReportTypeItem oldItem)
                    {
                        _selectedReportTypeBorder.BorderThickness = new Avalonia.Thickness(0);
                    }
                }

                // Выделяем текущий
                viewModel.SelectedReportType = reportType;
                border.BorderThickness = new Avalonia.Thickness(4);
                border.BorderBrush = new SolidColorBrush(Color.Parse("#007ACC"));
                _selectedReportTypeBorder = border;
            }
        }
    }
}
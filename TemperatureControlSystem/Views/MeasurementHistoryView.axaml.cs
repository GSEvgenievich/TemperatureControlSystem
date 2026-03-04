using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TemperatureControlSystem.Views;

public partial class MeasurementHistoryView : UserControl
{
    public MeasurementHistoryView()
    {
        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MeasurementHistoryViewModel viewModel)
        {
            viewModel.SetTopLevel(this.VisualRoot as TopLevel);
        }
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace TemperatureControlSystem.Views;

public partial class MainPageView : UserControl
{
    private Border? _hoveredBorder;

    public MainPageView()
    {
        InitializeComponent();

        Loaded += OnLoaded;
    }
    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.MainPageViewModel viewModel)
        {
            await viewModel.LoadDataAsync();
        }
    }
}
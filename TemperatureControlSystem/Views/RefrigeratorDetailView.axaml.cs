// RefrigeratorDetailView.axaml.cs
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TemperatureControlSystem.Views;

public partial class RefrigeratorDetailView : UserControl
{
    public RefrigeratorDetailView()
    {
        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.RefrigeratorDetailViewModel viewModel)
        {
            await viewModel.LoadDataAsync();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (DataContext is ViewModels.RefrigeratorDetailViewModel viewModel)
        {
            _ = viewModel.LoadDataAsync();
        }
    }
}
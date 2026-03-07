using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Templates;

namespace TemperatureControlSystem.Views.Admin;

public partial class AdminView : UserControl
{
    public AdminView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.Admin.AdminViewModel viewModel)
        {
            await viewModel.InitializeAsync();
        }
    }
}
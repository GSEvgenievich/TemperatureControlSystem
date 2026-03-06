using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace TemperatureControlSystem.Views;

public partial class AddMeasurementView : UserControl
{
    public AddMeasurementView()
    {
        InitializeComponent();

        KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is ViewModels.AddMeasurementViewModel viewModel)
        {
            // Enter сохраняет
            if (e.Key == Key.Enter && viewModel.CanSave)
            {
                viewModel.SaveCommand.Execute(null);
                e.Handled = true;
            }
            // Escape возвращает назад
            else if (e.Key == Key.Escape)
            {
                viewModel.GoBackCommand.Execute(null);
                e.Handled = true;
            }
        }
    }
}
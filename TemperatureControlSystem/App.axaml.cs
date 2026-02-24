using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using TemperatureControlSystem.Data;
using TemperatureControlSystem.Infrastructure;
using TemperatureControlSystem.Services;
using TemperatureControlSystem.ViewModels;
using TemperatureControlSystem.ViewModels.Admin;
using TemperatureControlSystem.Views;
using TemperatureControlSystem.Views.Admin;

namespace TemperatureControlSystem;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        DisableAvaloniaDataAnnotationValidation();

        var mainViewModel = Services.GetRequiredService<MainWindowViewModel>();
        var navigationService = Services.GetRequiredService<NavigationService>();
        navigationService.NavigateTo<LoginViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Для Desktop используем MainWindow
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            // Для Mobile/SingleView платформ (Android, iOS, Browser) используем MainView
            singleViewPlatform.MainView = new MainView
            {
                DataContext = mainViewModel,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<TempControlDBContext>();

        // Регистрируем сервисы
        services.AddSingleton<IPlatformInfo, PlatformInfo>();
        services.AddSingleton<NavigationService>();

        // Регистрируем ViewModels
        services.AddSingleton<MainWindowViewModel>(); // Singleton, так как это корневая VM
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainPageViewModel>();
        services.AddTransient<RefrigeratorDetailViewModel>();
        services.AddTransient<AddMeasurementViewModel>();
        services.AddTransient<MeasurementHistoryViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<AdminViewModel>();
        services.AddTransient<UsersViewModel>();
        services.AddTransient<UserEditViewModel>();
        services.AddTransient<LocationsViewModel>();
        services.AddTransient<LocationEditViewModel>();
        services.AddTransient<RefrigeratorsViewModel>();
        services.AddTransient<RefrigeratorEditViewModel>();

        // Регистрируем Views (как transient, чтобы создавались новые при каждой навигации)
        services.AddTransient<LoginView>();
        services.AddTransient<MainPageView>();
        services.AddTransient<MainView>();
        services.AddTransient<AddMeasurementView>();
        services.AddTransient<RefrigeratorDetailView>();
        services.AddTransient<MeasurementHistoryView>();
        services.AddTransient<ReportsView>();
        services.AddTransient<AdminView>();
        services.AddTransient<UsersView>();
        services.AddTransient<UserEditView>();
        services.AddTransient<LocationsView>();
        services.AddTransient<LocationEditView>();
        services.AddTransient<RefrigeratorsView>();
        services.AddTransient<RefrigeratorEditView>();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Отключаем стандартную валидацию Avalonia, чтобы использовать CommunityToolkit.Mvvm
        var dataValidationPluginsToRemove = BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToList();
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}

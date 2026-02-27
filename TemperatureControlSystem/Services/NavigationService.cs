using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using TemperatureControlSystem.Infrastructure;
using TemperatureControlSystem.ViewModels;
using TemperatureControlSystem.ViewModels.Admin;
using TemperatureControlSystem.Views.Admin;

namespace TemperatureControlSystem.Services;

public partial class NavigationService : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly Stack<ObservableObject> _navigationStack = new();

    [ObservableProperty]
    private ObservableObject _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider, MainWindowViewModel mainWindowViewModel)
    {
        _serviceProvider = serviceProvider;
        _mainWindowViewModel = mainWindowViewModel;

        this.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(CurrentViewModel))
            {
                _mainWindowViewModel.CurrentViewModel = CurrentViewModel;
            }
        };
    }

    public void NavigateTo<TViewModel>(object parameter = null) where TViewModel : ObservableObject
    {
        // Сохраняем текущую ViewModel в стек перед навигацией
        if (CurrentViewModel != null)
        {
            _navigationStack.Push(CurrentViewModel);
        }

        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

        switch (viewModel)
        {
            case ReportsViewModel reportsVM:
                _ = reportsVM.InitializeAsync();
                break;
            case MeasurementHistoryViewModel historyVM:
                _ = historyVM.InitializeAsync(parameter as int?);
                break;
            case UserEditViewModel userEditVM:
                _ = userEditVM.InitializeAsync(parameter);
                break;
            case LocationEditViewModel locationEditVM:
                _ = locationEditVM.InitializeAsync(parameter);
                break;
            case RefrigeratorEditViewModel refrigeratorEditVM:
                _ = refrigeratorEditVM.InitializeAsync(parameter);
                break;
            case RefrigeratorDetailViewModel detailVM when parameter is int id:
                detailVM.RefrigeratorId = id;
                _ = detailVM.LoadDataAsync();
                break;

            case AddMeasurementViewModel addVM:
                if (parameter is int addId)
                    addVM.Initialize(addId);
                else
                    addVM.Initialize();
                break;
        }

        CurrentViewModel = viewModel;
    }

    public void NavigateBackWithResult<T>(object result = null)
    {
        if (_navigationStack.Count > 0)
        {
            var previousViewModel = _navigationStack.Pop();

            if (previousViewModel is IResultReceiver resultReceiver && result != null)
            {
                resultReceiver.ReceiveResult(result);
            }

            CurrentViewModel = previousViewModel;
        }
        else
        {
            NavigateTo<MainPageViewModel>();
        }
    }

    public void NavigateTo(ObservableObject viewModel)
    {
        if (CurrentViewModel != null)
        {
            _navigationStack.Push(CurrentViewModel);
        }
        CurrentViewModel = viewModel;
    }

    public void GoBack()
    {
        if (_navigationStack.Count > 0)
        {
            var previousViewModel = _navigationStack.Pop();
            CurrentViewModel = previousViewModel;
        }
        else
        {
            NavigateTo<MainPageViewModel>();
        }
    }

    public void ClearHistory()
    {
        _navigationStack.Clear();
    }

    public bool CanGoBack => _navigationStack.Count > 0;
}

public interface IParameterReceiver
{
    void ReceiveParameter(object parameter);
}
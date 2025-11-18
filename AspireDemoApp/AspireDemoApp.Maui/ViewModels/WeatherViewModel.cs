using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AspireDemoApp.Maui.Models;
using AspireDemoApp.Maui.Services;
using System.Collections.ObjectModel;

namespace AspireDemoApp.Maui.ViewModels;

public partial class WeatherViewModel : ObservableObject
{
    private readonly WeatherApiClient _weatherApiClient;

    [ObservableProperty]
    private ObservableCollection<WeatherForecast> forecasts = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public WeatherViewModel(WeatherApiClient weatherApiClient)
    {
        _weatherApiClient = weatherApiClient;
    }

    [RelayCommand]
    private async Task LoadWeatherAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            
            var weatherData = await _weatherApiClient.GetWeatherAsync();
            
            Forecasts.Clear();
            foreach (var forecast in weatherData)
            {
                Forecasts.Add(forecast);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load weather data: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

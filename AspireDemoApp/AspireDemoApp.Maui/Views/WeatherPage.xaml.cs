using AspireDemoApp.Maui.ViewModels;

namespace AspireDemoApp.Maui.Views;

public partial class WeatherPage : ContentPage
{
    private readonly WeatherViewModel _viewModel;

    public WeatherPage(WeatherViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        // Load weather data every time the page appears
        if (!_viewModel.IsLoading && _viewModel.Forecasts.Count == 0)
        {
            await _viewModel.LoadWeatherCommand.ExecuteAsync(null);
        }
    }
}

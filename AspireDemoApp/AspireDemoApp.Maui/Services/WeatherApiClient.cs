using AspireDemoApp.Maui.Models;
using System.Net.Http.Json;

namespace AspireDemoApp.Maui.Services;

public class WeatherApiClient(HttpClient httpClient)
{
    public async Task<WeatherForecast[]> GetWeatherAsync(int maxItems = 10, CancellationToken cancellationToken = default)
    {
        var forecasts = await httpClient.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast", cancellationToken);
        return forecasts ?? [];
    }
}

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using AspireDemoApp.Maui.ViewModels;
using AspireDemoApp.Maui.Views;
using AspireDemoApp.Maui.Services;

namespace AspireDemoApp.Maui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif
		builder.AddServiceDefaults();

		// Register WeatherApiClient with HttpClient
		builder.Services.AddHttpClient<WeatherApiClient>(client =>
		{
			// Configure the base address for the API service
			// This will use service discovery to find the apiservice
			client.BaseAddress = new Uri("https+http://apiservice");
		});

		// Register ViewModels
		builder.Services.AddTransient<WeatherViewModel>();

		// Register Views
		builder.Services.AddTransient<WeatherPage>();

		return builder.Build();
	}
}

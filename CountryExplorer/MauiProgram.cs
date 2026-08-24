using System.Net.Http.Headers;
using CountryExplorer.Services;
using CountryExplorer.Views;
using Microsoft.Extensions.Logging;

namespace CountryExplorer
{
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

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri("https://api.restcountries.com/countries/v5/"),
                DefaultRequestHeaders =
                {
                    // This public, non-secret demo key returns one example country.
                    // Load a real key from secure configuration for production.
                    Authorization = new AuthenticationHeaderValue(
                        "Bearer",
                        "rc_live_demo")
                }
            });

            builder.Services.AddSingleton<CountryService>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}

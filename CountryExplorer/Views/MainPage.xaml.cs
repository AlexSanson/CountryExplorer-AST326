using CountryExplorer.Services;

namespace CountryExplorer.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly CountryService _countryService;

        public MainPage(CountryService countryService)
        {
            InitializeComponent();
            _countryService = countryService;
        }

        private async void OnLoadCountriesClicked(object? sender, EventArgs e)
        {
            CounterBtn.IsEnabled = false;
            CounterBtn.Text = "Loading...";

            try
            {
                var countries = await _countryService.GetCountriesAsync();
                var noun = countries.Count == 1 ? "country" : "countries";

                CounterBtn.Text = $"Loaded {countries.Count} {noun}";
            }
            catch (HttpRequestException exception)
            {
                CounterBtn.Text = $"Request failed: {exception.Message}";
            }
            finally
            {
                CounterBtn.IsEnabled = true;
            }
        }
    }
}

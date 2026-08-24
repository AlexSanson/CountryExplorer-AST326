using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CountryExplorer.Models;

namespace CountryExplorer.Services
{
    public class CountryService
    {
        private const string ResponseFields =
            "names,capitals,region,population,flag,currencies,languages";

        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;

        public CountryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<Country>> GetCountriesAsync(
            CancellationToken cancellationToken = default)
        {
            const int pageSize = 100;
            var offset = 0;
            var countries = new List<Country>();

            while (true)
            {
                var data = await GetApiDataAsync(
                    $"?response_fields={ResponseFields}&limit={pageSize}&offset={offset}",
                    cancellationToken);

                countries.AddRange(data.Objects.Select(ToCountry));

                var count = data.Meta?.Count ?? data.Objects.Count;
                if (data.Meta?.More != true || count == 0)
                {
                    break;
                }

                offset += count;
            }

            return countries;
        }

        public async Task<Country?> GetCountryByCodeAsync(
            string countryCode,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(countryCode);

            var normalizedCode = countryCode.Trim().ToUpperInvariant();
            var codeField = normalizedCode.Length switch
            {
                2 => "codes.alpha_2",
                3 => "codes.alpha_3",
                _ => throw new ArgumentException(
                    "A country code must contain two or three characters.",
                    nameof(countryCode))
            };

            var data = await GetApiDataAsync(
                $"{codeField}/{Uri.EscapeDataString(normalizedCode)}" +
                $"?response_fields={ResponseFields}",
                cancellationToken);

            return data.Objects.Select(ToCountry).FirstOrDefault();
        }

        private async Task<CountriesApiData> GetApiDataAsync(
            string requestUri,
            CancellationToken cancellationToken)
        {
            using var response = await _httpClient.GetAsync(
                requestUri,
                cancellationToken);

            CountriesApiResponse? payload;

            try
            {
                payload = await response.Content.ReadFromJsonAsync<CountriesApiResponse>(
                    JsonOptions,
                    cancellationToken);
            }
            catch (JsonException exception)
            {
                throw new HttpRequestException(
                    "The countries API returned invalid JSON.",
                    exception,
                    response.StatusCode);
            }

            var apiError = payload?.Errors?
                .Select(error => error.Message)
                .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message));

            if (!response.IsSuccessStatusCode || apiError is not null)
            {
                throw new HttpRequestException(
                    apiError ??
                    $"The countries API returned {(int)response.StatusCode} " +
                    $"({response.ReasonPhrase}).",
                    null,
                    response.StatusCode);
            }

            return payload?.Data ?? throw new HttpRequestException(
                "The countries API response did not contain any data.",
                null,
                response.StatusCode);
        }

        private static Country ToCountry(CountryDto country)
        {
            return new Country
            {
                Name = country.Names?.Common ?? "Unknown",
                OfficialName = country.Names?.Official ?? string.Empty,
                Capital = string.Join(", ", country.Capitals
                    .Select(capital => capital.Name)
                    .Where(name => !string.IsNullOrWhiteSpace(name))),
                Region = country.Region ?? string.Empty,
                Population = country.Population.ToString(CultureInfo.InvariantCulture),
                FlagUrl = country.Flag?.UrlPng ?? string.Empty,
                Currencies = string.Join(", ", country.Currencies
                    .Select(currency => currency.Name)
                    .Where(name => !string.IsNullOrWhiteSpace(name))),
                Languages = string.Join(", ", country.Languages
                    .Select(language => language.Name)
                    .Where(name => !string.IsNullOrWhiteSpace(name)))
            };
        }

        private sealed class CountriesApiResponse
        {
            public CountriesApiData? Data { get; init; }
            public List<CountriesApiError>? Errors { get; init; }
        }

        private sealed class CountriesApiData
        {
            public List<CountryDto> Objects { get; init; } = [];
            public CountriesApiMeta? Meta { get; init; }
        }

        private sealed class CountriesApiMeta
        {
            public int Count { get; init; }
            public bool More { get; init; }
        }

        private sealed class CountriesApiError
        {
            public string? Message { get; init; }
        }

        private sealed class CountryDto
        {
            public CountryNamesDto? Names { get; init; }
            public List<CapitalDto> Capitals { get; init; } = [];
            public string? Region { get; init; }
            public long Population { get; init; }
            public FlagDto? Flag { get; init; }
            public List<CurrencyDto> Currencies { get; init; } = [];
            public List<LanguageDto> Languages { get; init; } = [];
        }

        private sealed class CountryNamesDto
        {
            public string? Common { get; init; }
            public string? Official { get; init; }
        }

        private sealed class CapitalDto
        {
            public string? Name { get; init; }
        }

        private sealed class FlagDto
        {
            [JsonPropertyName("url_png")]
            public string? UrlPng { get; init; }
        }

        private sealed class CurrencyDto
        {
            public string? Name { get; init; }
        }

        private sealed class LanguageDto
        {
            public string? Name { get; init; }
        }
    }
}

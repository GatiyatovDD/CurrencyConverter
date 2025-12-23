using System.Text.Json;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly Dictionary<DateTime, CurrencyResponse> _cache = new();

        public CurrencyService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<CurrencyResponse?> GetCurrencyRatesAsync(DateTime date)
        {
            var dateOnly = date.Date;
            if (_cache.TryGetValue(dateOnly, out var cachedResponse))
            {
                return cachedResponse;
            }

            try
            {
                var url = date.Date == DateTime.Today
                    ? "https://www.cbr-xml-daily.ru/daily_json.js"
                    : $"https://www.cbr-xml-daily.ru/archive/{date.Year}/{date.Month:00}/{date.Day:00}/daily_json.js";

                var response = await new HttpClient().GetStringAsync(url);

                if(IsErrorResponse(response))
                {
                    while (IsErrorResponse(response))
                    {
                        date = date.AddDays(-1);
                        url = $"https://www.cbr-xml-daily.ru/archive/{date.Year}/{date.Month:00}/{date.Day:00}/daily_json.js";
                        response = await new HttpClient().GetStringAsync(url);
                    }
                }

                var currencyResponse = JsonSerializer.Deserialize<CurrencyResponse>(response);

                if (currencyResponse != null)
                {
                    currencyResponse.Valute["RUB"] = new Currency
                    {
                        Id = "R00001",
                        NumCode = "643",
                        CharCode = "RUB",
                        Nominal = 1,
                        Name = "Российский рубль",
                        Value = 1,
                        Previous = 1
                    };

                    _cache[dateOnly] = currencyResponse;
                }

                return currencyResponse;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public decimal ConvertCurrency(decimal amount, Currency fromCurrency, Currency toCurrency)
        {
            if (fromCurrency == null || toCurrency == null)
                return 0;
            var amountInRubles = amount * (fromCurrency.Value / fromCurrency.Nominal);
            var convertedAmount = amountInRubles / (toCurrency.Value / toCurrency.Nominal);

            return Math.Round(convertedAmount, 2);
        }

        private bool IsErrorResponse(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("error", out var errorElement))
                    return true;
                return false;
            }
            catch (JsonException)
            {
                return true;
            }
        }
    }
}
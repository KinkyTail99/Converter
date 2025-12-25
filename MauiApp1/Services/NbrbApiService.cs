using System.Text.Json;
using MauiApp1.Models;

namespace MauiApp1.Services;

public class NbrbApiService : INbrbApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public NbrbApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        // Устанавливаем базовый адрес API НБРБ
        _httpClient.BaseAddress = new Uri("https://api.nbrb.by/");
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "MauiApp/1.0");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);

        // Настройки для десериализации JSON
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    // 1. Получить все валюты
    public async Task<IEnumerable<Currency>> GetAllCurrenciesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("exrates/currencies");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<Currency>>(content, _jsonOptions)
                   ?? Enumerable.Empty<Currency>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении списка валют: {ex.Message}");
            return Enumerable.Empty<Currency>();
        }
    }

    // 2. Получить валюту по ID
    public async Task<Currency> GetCurrencyByIdAsync(int currencyId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"exrates/currencies/{currencyId}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Currency>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении валюты {currencyId}: {ex.Message}");
            return null;
        }
    }

    // 3. Получить курсы всех валют на определенную дату
    public async Task<IEnumerable<Rate>> GetRatesOnDateAsync(DateTime date)
    {
        try
        {
            string dateString = date.ToString("yyyy-MM-dd");
            var response = await _httpClient.GetAsync($"exrates/rates?ondate={dateString}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<Rate>>(content, _jsonOptions)
                   ?? Enumerable.Empty<Rate>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении курсов на {date:dd.MM.yyyy}: {ex.Message}");
            return Enumerable.Empty<Rate>();
        }
    }

    // 4. Получить курс конкретной валюты на определенную дату
    public async Task<Rate> GetRateOnDateAsync(int currencyId, DateTime date)
    {
        try
        {
            string dateString = date.ToString("yyyy-MM-dd");
            var response = await _httpClient.GetAsync($"exrates/rates/{currencyId}?ondate={dateString}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Rate>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении курса валюты {currencyId} на {date:dd.MM.yyyy}: {ex.Message}");
            return null;
        }
    }

    // 5. Получить курсы валют, указанных в задании
    public async Task<IEnumerable<Rate>> GetRequiredRatesAsync(DateTime date)
    {
        var requiredRates = new List<Rate>();

        // ID валют по заданию (внутренние коды НБРБ):
        // Российский рубль - 456
        // Евро - 451
        // Доллар США - 431
        // Швейцарский франк - 426
        // Китайский юань - 462
        // Фунт стерлингов - 429

        int[] requiredCurrencyIds = { 456, 451, 431, 426, 462, 429 };

        foreach (var currencyId in requiredCurrencyIds)
        {
            try
            {
                var rate = await GetRateOnDateAsync(currencyId, date);
                if (rate != null)
                {
                    requiredRates.Add(rate);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении курса валюты ID {currencyId}: {ex.Message}");
            }
        }

        return requiredRates;
    }
}

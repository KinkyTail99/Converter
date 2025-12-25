using MauiApp1.Models;

namespace MauiApp1.Services;

public interface INbrbApiService
{
    // Получить все валюты
    Task<IEnumerable<Currency>> GetAllCurrenciesAsync();

    // Получить валюту по ID
    Task<Currency> GetCurrencyByIdAsync(int currencyId);

    // Получить курсы всех валют на определенную дату
    Task<IEnumerable<Rate>> GetRatesOnDateAsync(DateTime date);

    // Получить курс конкретной валюты на определенную дату
    Task<Rate> GetRateOnDateAsync(int currencyId, DateTime date);

    // Получить курсы конкретных валют (по заданию)
    Task<IEnumerable<Rate>> GetRequiredRatesAsync(DateTime date);
}

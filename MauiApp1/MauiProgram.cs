using MauiApp1.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp1;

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

        // РЕГИСТРАЦИЯ СЕРВИСОВ

        // 1. Регистрируем HttpClient
        builder.Services.AddSingleton<HttpClient>(sp =>
        {
            var client = new HttpClient();
            // Базовый адрес будет установлен в NbrbApiService
            client.Timeout = TimeSpan.FromSeconds(30);
            return client;
        });

        // 2. Регистрируем сервис API НБРБ
        builder.Services.AddSingleton<INbrbApiService, NbrbApiService>();

        // 3. Регистрация страниц
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<IntegrationPage>();
        builder.Services.AddSingleton<CurrencyConverterPage>();

        // 4. Регистрация AppShell
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}
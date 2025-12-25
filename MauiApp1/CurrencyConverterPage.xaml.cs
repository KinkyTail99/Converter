using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1;

public partial class CurrencyConverterPage : ContentPage
{
    private readonly INbrbApiService _nbrbApiService;
    private List<Rate> _loadedRates;
    private Rate _selectedRate;

    public CurrencyConverterPage(INbrbApiService nbrbApiService)
    {
        InitializeComponent();
        _nbrbApiService = nbrbApiService;
        _loadedRates = new List<Rate>();

        // Устанавливаем начальную дату (вчера)
        datePicker.Date = DateTime.Today.AddDays(-1);

        // Инициализация UI
        InitializeUI();
    }

    private void InitializeUI()
    {
        // Скрываем CollectionView пока нет данных
        ratesCollectionView.IsVisible = false;
        ratesStatusLabel.IsVisible = true;

        // Блокируем элементы до загрузки курсов
        currencyPicker.IsEnabled = false;
        bynEntry.IsEnabled = false;
        currencyEntry.IsEnabled = false;
    }

    private async void OnLoadRatesClicked(object sender, EventArgs e)
    {
        await LoadRatesForSelectedDate();
    }

    private async void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        // Автоматически перезагружаем курсы при изменении даты
        await LoadRatesForSelectedDate();
    }

    private async Task LoadRatesForSelectedDate()
    {
        try
        {
            // Показываем индикатор загрузки
            loadingIndicator.IsRunning = true;
            ratesStatusLabel.Text = "Загрузка курсов...";
            ratesCollectionView.IsVisible = false;

            var selectedDate = datePicker.Date;

            // Загружаем курсы валют, указанных в задании
            _loadedRates = (await _nbrbApiService.GetRequiredRatesAsync(selectedDate)).ToList();

            // Обновляем UI
            if (_loadedRates.Any())
            {
                // Показываем курсы в CollectionView
                ratesCollectionView.ItemsSource = _loadedRates;
                ratesCollectionView.IsVisible = true;
                ratesStatusLabel.IsVisible = false;

                // Обновляем Picker с валютами
                currencyPicker.ItemsSource = _loadedRates;
                currencyPicker.IsEnabled = true;

                // Выбираем первую валюту по умолчанию
                if (currencyPicker.SelectedIndex == -1 && _loadedRates.Count > 0)
                {
                    currencyPicker.SelectedIndex = 0;
                    _selectedRate = _loadedRates[0];
                }

                // Активируем поля ввода
                bynEntry.IsEnabled = true;
                currencyEntry.IsEnabled = true;

                // Автоматически конвертируем начальную сумму
                ConvertBynToCurrency();

                await DisplayAlert("Успех",
                    $"Загружено {_loadedRates.Count} курсов валют на {selectedDate:dd.MM.yyyy}",
                    "OK");
            }
            else
            {
                ratesStatusLabel.Text = "Не удалось загрузить курсы. Возможно, выбран выходной день.";
                ratesStatusLabel.IsVisible = true;
                ratesCollectionView.IsVisible = false;

                await DisplayAlert("Внимание",
                    "Курсы валют на выбранную дату не найдены. Попробуйте выбрать другую дату.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            ratesStatusLabel.Text = $"Ошибка загрузки: {ex.Message}";
            ratesStatusLabel.IsVisible = true;
            ratesCollectionView.IsVisible = false;

            await DisplayAlert("Ошибка",
                $"Не удалось загрузить курсы валют: {ex.Message}",
                "OK");
        }
        finally
        {
            loadingIndicator.IsRunning = false;
        }
    }

    private void OnCurrencySelected(object sender, EventArgs e)
    {
        if (currencyPicker.SelectedIndex >= 0 && currencyPicker.SelectedItem is Rate selectedRate)
        {
            _selectedRate = selectedRate;

            // Обновляем результат при смене валюты
            if (!string.IsNullOrWhiteSpace(bynEntry.Text))
            {
                ConvertBynToCurrency();
            }
        }
    }

    private void ConvertBynToCurrency()
    {
        if (_selectedRate == null || string.IsNullOrWhiteSpace(bynEntry.Text))
            return;

        if (decimal.TryParse(bynEntry.Text, out decimal bynAmount))
        {
            // Формула: Сумма в валюте = (Сумма в BYN / Курс) × Масштаб
            decimal currencyAmount = (bynAmount / _selectedRate.CurOfficialRate) * _selectedRate.CurScale;
            currencyEntry.Text = currencyAmount.ToString("F4");

            resultLabel.Text = $"{bynAmount} BYN = {currencyAmount:F4} {_selectedRate.CurAbbreviation}";
        }
    }

    private void ConvertCurrencyToByn()
    {
        if (_selectedRate == null || string.IsNullOrWhiteSpace(currencyEntry.Text))
            return;

        if (decimal.TryParse(currencyEntry.Text, out decimal currencyAmount))
        {
            // Формула: Сумма в BYN = (Сумма в валюте × Курс) / Масштаб
            decimal bynAmount = (currencyAmount * _selectedRate.CurOfficialRate) / _selectedRate.CurScale;
            bynEntry.Text = bynAmount.ToString("F2");

            resultLabel.Text = $"{currencyAmount} {_selectedRate.CurAbbreviation} = {bynAmount:F2} BYN";
        }
    }

    private void OnBynAmountChanged(object sender, TextChangedEventArgs e)
    {
        if (_selectedRate != null && !string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            ConvertBynToCurrency();
        }
    }

    private void OnCurrencyAmountChanged(object sender, TextChangedEventArgs e)
    {
        if (_selectedRate != null && !string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            ConvertCurrencyToByn();
        }
    }

    private void OnConvertToCurrencyClicked(object sender, EventArgs e)
    {
        ConvertBynToCurrency();
    }

    private void OnConvertToBynClicked(object sender, EventArgs e)
    {
        ConvertCurrencyToByn();
    }
}
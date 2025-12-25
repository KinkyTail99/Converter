using System.ComponentModel;
using System.Windows.Input;

namespace MauiApp1;

public partial class IntegrationPage : ContentPage, INotifyPropertyChanged
{
    // Токен для отмены вычислений
    private CancellationTokenSource _cancellationTokenSource;

    // Переменная для отслеживания прогресса
    private double _progress;
    public double Progress
    {
        get => _progress;
        set
        {
            _progress = value;
            OnPropertyChanged(nameof(Progress));
        }
    }

    // Команды для кнопок
    public ICommand StartCommand { get; }
    public ICommand CancelCommand { get; }

    public IntegrationPage()
    {
        InitializeComponent();

        // Инициализация команд
        StartCommand = new Command(StartCalculation);
        CancelCommand = new Command(CancelCalculation);

        BindingContext = this;
    }

    // Метод запуска вычисления
    private async void StartCalculation()
    {
        StatusLabel.Text = "Вычисление...";
        StartButton.IsEnabled = false;
        CancelButton.IsEnabled = true;

        // Создаем новый токен отмены
        _cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = _cancellationTokenSource.Token;

        try
        {
            // Запускаем асинхронное вычисление интеграла
            double result = await Task.Run(() =>
                CalculateIntegral(cancellationToken), cancellationToken);

            // Если вычисление не было отменено
            if (!cancellationToken.IsCancellationRequested)
            {
                StatusLabel.Text = $"Результат: {result:F6}";
            }
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = "Задание отменено";
        }
        finally
        {
            StartButton.IsEnabled = true;
            CancelButton.IsEnabled = false;

            // Сброс прогресса
            Progress = 0;
            CalculationProgress.Progress = 0;
            ProgressLabel.Text = "0%";
        }
    }

    // Метод отмены вычисления
    private void CancelCalculation()
    {
        _cancellationTokenSource?.Cancel();
    }

    // Метод вычисления интеграла функции sin(x) от 0 до 1
    private double CalculateIntegral(CancellationToken cancellationToken)
    {
        double a = 0.0;      // Нижний предел
        double b = 1.0;      // Верхний предел
        double step = 0.00000001;  // Шаг интегрирования
        double sum = 0.0;

        // Уменьшим количество шагов для быстрой проверки
        // В реальном задании верните обратно: double step = 0.00000001;
        step = 0.0001; // УВЕЛИЧИМ шаг для тестирования

        int totalSteps = (int)((b - a) / step);
        int currentStep = 0;

        for (double x = a; x < b; x += step)
        {
            // Проверка отмены
            if (cancellationToken.IsCancellationRequested)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            // Вычисление значения функции sin(x)
            double y = Math.Sin(x);

            // Метод прямоугольников (левый)
            sum += y * step;

            currentStep++;

            // Обновление прогресса на UI потоке
            double progress = (double)currentStep / totalSteps;

            // Используем MainThread для обновления UI
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Progress = progress;
                CalculationProgress.Progress = progress;
                ProgressLabel.Text = $"{(progress * 100):F1}%";
            });

            // Уменьшим задержку для тестирования
            // В реальном задании верните: for (int i = 0; i < 100000; i++)
            for (int i = 0; i < 1000; i++) // УМЕНЬШИМ для теста
            {
                double dummy = i * i;  // Формальное вычисление
            }
        }

        return sum;
    }

    // Реализация INotifyPropertyChanged для привязки данных
    public new event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
namespace MauiApp1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Переход к заданию 1
    private async void OnGoToTask1Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Интеграл");
    }

    // Переход к конвертеру
    private async void OnGoToConverterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Конвертер");
    }
}
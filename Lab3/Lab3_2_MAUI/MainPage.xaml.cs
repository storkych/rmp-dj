namespace Lab3_2_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnColorChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton button)
            colorLabel.Text = $"Ваш любимый цвет: {button.Content}";
    }

    private void OnFruitChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (e.Value && sender is RadioButton button)
            fruitLabel.Text = $"Ваш любимый фрукт: {button.Content}";
    }
}

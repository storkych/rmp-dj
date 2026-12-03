namespace Lab2_1_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnPlus(object? sender, EventArgs e)
    {
        img.Scale = Math.Min(img.Scale + 0.1, 2);
    }

    private void OnMinus(object? sender, EventArgs e)
    {
        img.Scale = Math.Max(img.Scale - 0.1, 0.5);
    }
}

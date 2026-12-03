namespace Lab2_3_MAUI;

public partial class Page2aXaml : ContentPage
{
    public Page2aXaml()
    {
        InitializeComponent();
    }
    private async void OnNextPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new Page3Xaml());
    }
    private async void OnPreviousPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

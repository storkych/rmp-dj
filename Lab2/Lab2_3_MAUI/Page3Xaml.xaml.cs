namespace Lab2_3_MAUI;

public partial class Page3Xaml : ContentPage
{
    public Page3Xaml()
    {
        InitializeComponent();
    }
    private async void OnPreviousPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnRootPageButtonClicked(object? sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
    private void OnInsertPageButtonClicked(object? sender, EventArgs e)
    {

        bool hasPage2a = Navigation.NavigationStack.OfType<Page2aXaml>().Any();
        if (!hasPage2a)
        {
            Navigation.InsertPageBefore(new Page2aXaml(), this);
        }
    }
    private void OnRemovePageButtonClicked(object? sender, EventArgs e)
    {
        var page2 = Navigation.NavigationStack.OfType<Page2Xaml>().FirstOrDefault();
        if (page2 != null)
        {
            Navigation.RemovePage(page2);
        }
    }
}

namespace Lab2_Final;

public partial class DjSetPage : ContentPage
{
    public DjSetPage(DjSet set)
    {
        InitializeComponent();
        BindingContext = set;
    }

    private async void GoBack(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

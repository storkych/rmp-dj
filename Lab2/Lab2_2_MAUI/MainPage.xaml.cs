namespace Lab2_2_MAUI;

public partial class MainPage : FlyoutPage
{
    public MainPage()
    {
        InitializeComponent();
        flyoutPage.Menu.SelectionChanged += OnSelectionChanged;
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is FlyOutPageItem item)
        {
            var page = (Page)Activator.CreateInstance(item.TargetType)!;
            Detail = new NavigationPage(page);
            flyoutPage.Menu.SelectedItem = null;
            IsPresented = false;
        }
    }
}

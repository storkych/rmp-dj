namespace Lab1_7_MAUI_XAML.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        RequestedTheme = Microsoft.UI.Xaml.ApplicationTheme.Light;
        InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}

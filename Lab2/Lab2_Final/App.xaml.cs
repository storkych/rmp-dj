namespace Lab2_Final;

public class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var gallery = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#DDE8EF"),
            BarTextColor = Color.FromArgb("#2B1B48")
        };
        return new Window(gallery) { Title = "ЛР 2 · Каталог DJ-сетов" };
    }
}

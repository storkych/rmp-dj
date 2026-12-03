namespace Lab2_3_MAUI;

public class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new Page1Xaml())) { Title = "ЛР 2 · Стек NavigationPage" };
    }
}

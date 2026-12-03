namespace Lab3_4_MAUI;

public class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage()) { Title = "ЛР 3 · Оформление текста" };
    }
}

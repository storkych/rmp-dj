namespace Lab2_4_MAUI;

public class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new TabbedPageDemo()) { Title = "ЛР 2 · Обезьяны на вкладках" };
    }
}

namespace Lab1_4_MAUI_XAML;

public class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage()) { Title = "ЛР 1 · Телефонная клавиатура" };
    }
}

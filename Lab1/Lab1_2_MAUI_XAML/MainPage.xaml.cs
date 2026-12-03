namespace Lab1_2_MAUI_XAML;

public partial class MainPage : ContentPage
{
    private readonly IDispatcherTimer timer;

    public MainPage()
    {
        InitializeComponent();

        var clock = (ClockViewModel)BindingContext;
        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (_, _) => clock.UpdateTime();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ClockViewModel)BindingContext).UpdateTime();
        timer.Start();
    }

    protected override void OnDisappearing()
    {
        timer.Stop();
        base.OnDisappearing();
    }
}

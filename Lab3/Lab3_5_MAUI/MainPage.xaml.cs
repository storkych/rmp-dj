using System.Diagnostics;

namespace Lab3_5_MAUI;

public partial class MainPage : ContentPage
{
    private readonly Stopwatch stopwatch = new();
    private readonly IDispatcherTimer rotationTimer;

    public MainPage()
    {
        InitializeComponent();

        rotationTimer = Dispatcher.CreateTimer();
        rotationTimer.Interval = TimeSpan.FromMilliseconds(20);
        rotationTimer.Tick += (_, _) => label.Rotation = 360 * (stopwatch.Elapsed.TotalSeconds % 1);

        textColorPicker.SelectedItem = NamedColor.All.Find(item => item.Color == Colors.White);
        backgroundColorPicker.SelectedItem = NamedColor.All.Find(item => item.Color == Colors.DarkSlateBlue);
        borderColorPicker.SelectedItem = NamedColor.All.Find(item => item.Color == Colors.SlateGray);
    }

    private void OnButtonPressed(object? sender, EventArgs e)
    {
        stopwatch.Start();
        rotationTimer.Start();
    }

    private void OnButtonReleased(object? sender, EventArgs e)
    {
        stopwatch.Stop();
        rotationTimer.Stop();
    }

    private void OnSwitchToggled(object? sender, ToggledEventArgs e)
    {
        button.FontAttributes = e.Value ? FontAttributes.Bold : FontAttributes.None;
    }

    protected override void OnDisappearing()
    {
        rotationTimer.Stop();
        stopwatch.Stop();
        base.OnDisappearing();
    }
}

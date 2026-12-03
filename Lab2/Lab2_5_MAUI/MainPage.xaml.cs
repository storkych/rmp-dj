namespace Lab2_5_MAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnPrevious(object? sender, EventArgs e)
    {
        Move(-1);
    }

    private void OnNext(object? sender, EventArgs e)
    {
        Move(1);
    }

    private void Move(int offset)
    {
        int count = ((AnimalsViewModel)BindingContext).Animals.Count;
        animalsCarousel.Position = (animalsCarousel.Position + offset + count) % count;
    }
}

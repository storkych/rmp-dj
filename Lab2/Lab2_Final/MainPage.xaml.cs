namespace Lab2_Final;

public partial class MainPage : ContentPage
{
    private readonly Dictionary<string, DjSet> sets = new()
    {
        ["night_drive"] = new("Night Drive", "Deep House", 122, "Неторопливое начало с глубоким басом.", "night_drive.png"),
        ["warehouse"] = new("Warehouse", "Techno", 135, "Плотный ритм для середины ночи.", "warehouse.png"),
        ["friday_vinyl"] = new("Friday Vinyl", "Disco House", 120, "Диско-грув и тёплое виниловое звучание.", "friday_vinyl.png"),
        ["city_breaks"] = new("City Breaks", "Breakbeat", 132, "Ломаный бит и короткие вокальные вставки.", "city_breaks.png"),
        ["last_train"] = new("Last Train", "Drum & Bass", 174, "Быстрый финал с мелодичной подложкой.", "last_train.png")
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OpenSet(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: string key } && sets.TryGetValue(key, out var set))
            await Navigation.PushAsync(new DjSetPage(set));
    }
}

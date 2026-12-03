namespace Lab2_6_MAUI;

public class UserProfileViewModel
{
    public User User { get; } = new(
        "Неандерталец",
        "profile@example.com",
        ["abissincat.png", "bengalcat.png", "brownbear.png", "polarbear.png", "scfoldcat.png", "schwarzbear.png"],
        [".NET MAUI", "C#", "XAML", "iOS", "Android"]);
}

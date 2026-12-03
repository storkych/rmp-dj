using System.Reflection;
using System.Text.RegularExpressions;

namespace Lab1_5_MAUI_XAML;

public class NamedColor
{
    public string FriendlyName { get; }
    public Color Color { get; }
    public float Red => Color.Red;
    public float Green => Color.Green;
    public float Blue => Color.Blue;

    public static List<NamedColor> All { get; } = ReadSystemColors();

    private NamedColor(string name, Color color)
    {
        FriendlyName = Regex.Replace(name, "(?<!^)([A-Z])", " $1");
        Color = color;
    }

    private static List<NamedColor> ReadSystemColors()
    {
        var colors = new List<NamedColor>();

        foreach (FieldInfo field in typeof(Colors).GetFields())
        {
            if (field.IsStatic && field.GetValue(null) is Color color)
                colors.Add(new NamedColor(field.Name, color));
        }

        return colors;
    }
}

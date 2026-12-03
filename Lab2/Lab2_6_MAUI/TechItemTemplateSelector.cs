namespace Lab2_6_MAUI;

public class TechItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate DefaultTemplate { get; set; } = null!;
    public DataTemplate MAUITemplate { get; set; } = null!;

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        return item is ".NET MAUI" ? MAUITemplate : DefaultTemplate;
    }
}

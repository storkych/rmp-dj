using System.ComponentModel;
using System.Windows.Input;

namespace Lab1_4_MAUI_XAML;

public class KeyPadViewModel : INotifyPropertyChanged
{
    private string input = string.Empty;

    public ICommand AddCharCommand { get; }
    public Command DeleteCharCommand { get; }
    public string DisplayText => FormatNumber(input);

    public event PropertyChangedEventHandler? PropertyChanged;

    public KeyPadViewModel()
    {
        AddCharCommand = new Command<string>(key => SetInput(input + key));
        DeleteCharCommand = new Command(
            () => SetInput(input[..^1]),
            () => input.Length > 0);
    }

    private void SetInput(string value)
    {
        input = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DisplayText)));
        DeleteCharCommand.ChangeCanExecute();
    }

    private static string FormatNumber(string value)
    {
        if (value.Contains('*') || value.Contains('#') || value.Length is < 4 or > 10)
            return value;

        if (value.Length < 8)
            return $"{value[..3]}-{value[3..]}";

        return $"({value[..3]}) {value[3..6]}-{value[6..]}";
    }
}

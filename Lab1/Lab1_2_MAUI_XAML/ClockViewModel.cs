using System.ComponentModel;

namespace Lab1_2_MAUI_XAML;

public class ClockViewModel : INotifyPropertyChanged
{
    public DateTime DateTime { get; private set; } = DateTime.Now;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void UpdateTime()
    {
        DateTime = DateTime.Now;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DateTime)));
    }
}

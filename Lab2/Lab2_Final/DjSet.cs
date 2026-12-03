namespace Lab2_Final;

public record DjSet(string Name, string Genre, int Bpm, string Description, string Cover)
{
    public string Details => $"{Genre} · {Bpm} BPM";
}

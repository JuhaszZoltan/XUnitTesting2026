#nullable disable
// Percből „2 óra 15 perc” alakú szöveg.
public static class UnitConverter
{
    public static string FormatMinutes(int minutes)
    {
        return $"{minutes / 60} óra {minutes % 60} perc";
    }
}

#nullable disable
// Munkaidő két időpont között. Van benne egy hiba: az éjszakai műszakról hibajegy érkezett.
public static class WorkTime
{
    // két időpont („22:00”) között eltelt percek
    public static int Minutes(string from, string to)
    {
        return ToMinutes(to) - ToMinutes(from);
    }

    private static int ToMinutes(string time)
    {
        string[] parts = time.Split(':');
        return int.Parse(parts[0]) * 60 + int.Parse(parts[1]);
    }
}

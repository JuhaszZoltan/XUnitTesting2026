#nullable disable
// Menetidő a távolságból.
public static class HikePlanner
{
    // óránként 4 kilométerrel számolva, egész percre kerekítve
    public static int MinutesFor(double distance)
    {
        return (int)Math.Round(distance / 4 * 60);
    }
}

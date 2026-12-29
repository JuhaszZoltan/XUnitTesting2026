#nullable disable
// A 9.1 feladat végállapota a hatodik kör után. A jegyzet körről körre mutatja meg, hogyan jutunk el idáig.
public static class DurationText
{
    public static string Format(int minutes)
    {
        // 6. kör: negatív perc nincs
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);

        // 5. kör, rendrakás: az osztás és a maradék csak egyszer szerepel
        int hours = minutes / 60;
        int rest = minutes % 60;

        if (hours == 0)
        {
            return $"{rest} perc";
        }
        if (rest == 0)
        {
            return $"{hours} óra";
        }
        return $"{hours} óra {rest} perc";
    }
}

#nullable disable
// Medián: páros darabszámnál a két középső szám átlaga.
public static class Statistics
{
    public static double Median(List<int> values)
    {
        List<int> sorted = values.Order().ToList();
        int middle = sorted.Count / 2;
        if (sorted.Count % 2 == 1)
        {
            return sorted[middle];
        }
        return (sorted[middle - 1] + sorted[middle]) / 2.0;
    }
}

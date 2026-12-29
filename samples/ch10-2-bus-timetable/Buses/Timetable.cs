#nullable disable
// Két busz menetrendjének összefésülése. Van benne egy hiba, ezt keresed; a megjegyzések a szándékot írják le.
public static class Timetable
{
    // két növekvő sorrendű lista összefésülése egyetlen növekvő listába
    public static List<int> Merge(List<int> first, List<int> second)
    {
        List<int> result = [];
        int i = 0;
        int j = 0;
        // amíg mindkét listában van elem, a kisebbik kerül az eredménybe
        while (i < first.Count && j < second.Count)
        {
            if (first[i] < second[j])
            {
                result.Add(first[i]);
                i++;
            }
            else
            {
                result.Add(second[j]);
                j++;
                if (first[i] == second[j - 1])
                {
                    i++;
                }
            }
        }
        while (i < first.Count)
        {
            result.Add(first[i]);
            i++;
        }
        while (j < second.Count)
        {
            result.Add(second[j]);
            j++;
        }
        return result;
    }
}

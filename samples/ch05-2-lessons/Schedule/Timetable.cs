#nullable disable
// Szünetek hossza percben.
public static class Timetable
{
    public static int LongestBreak(List<int> breaks)      // a leghosszabb szünet percben; 0, ha nincs szünet
    {
        int longest = 0;
        foreach (int minutes in breaks)
        {
            if (minutes > longest)
            {
                longest = minutes;
            }
        }
        return longest;
    }
}

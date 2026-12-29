#nullable disable
// Ötös lottó. A véletlenszám-generátort kívülről kapja: a teszt rögzített kezdőértékűt ad neki.
public static class LotteryDraw
{
    public const int Count = 5;
    public const int Max = 90;

    // öt különböző szám 1 és 90 között, növekvő sorrendben
    public static List<int> Draw(Random random)
    {
        List<int> numbers = [];
        while (numbers.Count < Count)
        {
            int number = random.Next(1, Max + 1);
            if (!numbers.Contains(number))
            {
                numbers.Add(number);
            }
        }
        numbers.Sort();
        return numbers;
    }
}

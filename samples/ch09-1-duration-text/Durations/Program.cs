#nullable disable
foreach (int minutes in new int[] { 0, 45, 60, 75 })
{
    Console.WriteLine($"{minutes} -> {DurationText.Format(minutes)}");
}

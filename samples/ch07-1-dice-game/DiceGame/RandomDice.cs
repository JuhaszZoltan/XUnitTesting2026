#nullable disable
// Az igazi kocka: a kész programban ezt kapja a játék.
public class RandomDice : IDice
{
    private readonly Random random = new();

    public int Roll()
    {
        return random.Next(1, 7);
    }
}

#nullable disable
// Osztók és prímszámok listája. A PrimesUpTo a Divisors metódusra épül, ezért egy hiba az osztóknál a prímeket is elrontja.
public static class NumberTools
{
    public static List<int> Divisors(int n)
    {
        List<int> result = [];
        for (int d = 1; d <= n; d++)
        {
            if (n % d == 0)
            {
                result.Add(d);
            }
        }
        return result;
    }

    public static List<int> PrimesUpTo(int limit)
    {
        List<int> result = [];
        for (int n = 2; n <= limit; n++)
        {
            // a prímnek pontosan két osztója van: az 1 és önmaga
            if (Divisors(n).Count == 2)
            {
                result.Add(n);
            }
        }
        return result;
    }
}

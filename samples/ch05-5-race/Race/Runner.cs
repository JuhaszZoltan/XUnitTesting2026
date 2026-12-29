#nullable disable
// SZÁNDÉKOSAN rossz megoldás: a rajtszámot egy közös (static) számláló adja, amely sosem indul újra.
public class Runner
{
    private static int lastNumber = 0;                // közös: az összes futóé

    public string Name { get; }
    public int Number { get; }

    public Runner(string name)
    {
        lastNumber++;
        Name = name;
        Number = lastNumber;
    }
}

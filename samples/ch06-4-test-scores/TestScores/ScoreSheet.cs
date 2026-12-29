#nullable disable
namespace TestScores;

// Dolgozatpontok: a számolás külön osztályban van, de az ablak projektjében. Ezért public, és a tesztprojekt célja is net10.0-windows.
public class ScoreSheet
{
    private int sum;

    public int Count { get; private set; }
    public int Best { get; private set; }

    public void Record(int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score));
        }
        sum += score;
        Count++;
        if (score > Best)
        {
            Best = score;
        }
    }

    public double Average()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Még nincs rögzített pontszám.");
        }
        return (double)sum / Count;
    }
}

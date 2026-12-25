#nullable disable
// Zenegép. A szabály:
//   - Insert: a bedobott pénz hozzáadódik az egyenleghez;
//   - Play: egy szám 100 Ft; ha van rá pénz, levonja, felveszi a címet a lejátszottak közé, és igazat ad;
//     ha nincs, hamisat ad, és semmi sem változik.
public class Jukebox
{
    public const int PricePerSong = 100;

    private readonly List<string> played = [];

    public int Credit { get; private set; }
    public List<string> Played => played.ToList();

    public void Insert(int amount)
    {
        Credit += amount;
    }

    public bool Play(string title)
    {
        if (Credit < PricePerSong)
        {
            return false;
        }
        Credit -= PricePerSong;
        played.Add(title);
        return true;
    }
}

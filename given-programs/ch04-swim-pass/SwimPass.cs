#nullable disable
// Uszodabérlet. A szabály:
//   - a tulajdonos neve nem lehet üres: ArgumentException;
//   - a bérlet 1–50 alkalomra szól, más számra ArgumentOutOfRangeException;
//   - Use: egy alkalom felhasználása; ha nincs több alkalom: InvalidOperationException,
//     és a hátralévő alkalmak száma nem változik;
//   - Extend: további alkalmak (felső határ nélkül); nem pozitív számra ArgumentOutOfRangeException.
public class SwimPass
{
    public const int MaxEntries = 50;

    public string Owner { get; }
    public int EntriesLeft { get; private set; }

    public SwimPass(string owner, int entries)
    {
        if (owner == "")
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(owner));
        }
        if (entries < 0 || entries > MaxEntries)
        {
            throw new ArgumentOutOfRangeException(nameof(entries), entries, "1 és 50 közötti szám kell.");
        }
        Owner = owner;
        EntriesLeft = entries;
    }

    public void Use()
    {
        EntriesLeft--;
        if (EntriesLeft < 0)
        {
            throw new InvalidOperationException("Nincs több alkalom a bérleten.");
        }
    }

    public void Extend(int entries)
    {
        if (entries <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entries), entries, "Csak pozitív szám adható hozzá.");
        }
        EntriesLeft += entries;
    }
}

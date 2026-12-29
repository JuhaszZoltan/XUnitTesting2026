#nullable disable
// Adomány (4.1 és 4.2 feladat). A konstruktor őrzi a szabályt: hibás adattal nem jöhet létre objektum.
public class Donation
{
    public string Name { get; }
    public DateOnly Date { get; }
    public int Amount { get; }

    public Donation(string name, DateOnly date, int amount)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A név nem lehet üres.", nameof(name));
        }
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Az adomány csak pozitív lehet.");
        }
        Name = name;
        Date = date;
        Amount = amount;
    }
}

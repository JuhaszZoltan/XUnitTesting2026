#nullable disable
// A „Zöld vagy piros?” kérdés osztálya; hiba is lehet benne.
public class MoneyBox
{
    public int Amount { get; private set; }

    public void Put(int coin)
    {
        if (coin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(coin));
        }
        Amount += coin;
    }

    public void Take(int amount)
    {
        Amount -= amount;
        if (Amount < 0)
        {
            throw new InvalidOperationException("Nincs ennyi pénz a perselyben.");
        }
    }
}

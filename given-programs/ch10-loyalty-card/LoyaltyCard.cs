#nullable disable

// Hűségkártya. A szabály:
// - Minden teljes 100 Ft után 1 pont jár. A legalább 10 000 Ft-os vásárlás dupla pontot ér.
// - A fokozat az összes valaha szerzett ponttól függ: 500-tól ezüst, 1000-től arany. A beváltás nem ront rajta.
// - Fizetéskor 1 pont 1 Ft-ot ér, de az árnak legfeljebb a fele (lefelé kerekítve) fizethető ponttal.

public class LoyaltyCard
{
    public int Points { get; private set; }
    public int TotalPoints { get; private set; }

    public string Level
    {
        get
        {
            if (Points >= 1000)
            {
                return "arany";
            }
            if (Points >= 500)
            {
                return "ezüst";
            }
            return "alap";
        }
    }

    public void AddPurchase(int price)
    {
        int points = price / 100;
        if (price > 10_000)
        {
            points *= 2;
        }
        Points += points;
        TotalPoints += points;
    }

    // visszaadja, mennyit kell még pénzben fizetni
    public int PayWithPoints(int price)
    {
        int used = Math.Min(Points, price);
        Points -= used;
        return price - used;
    }
}

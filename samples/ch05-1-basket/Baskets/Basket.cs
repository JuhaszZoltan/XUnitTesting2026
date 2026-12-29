#nullable disable
// Bevásárlókosár: csak az árakat tárolja, a darabszámot és az összeget abból számolja.
public class Basket
{
    private readonly List<int> prices = [];

    public int Count => prices.Count;
    public int Total => prices.Sum();

    public void Add(int price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }
        prices.Add(price);
    }

    public void Clear()
    {
        prices.Clear();
    }
}

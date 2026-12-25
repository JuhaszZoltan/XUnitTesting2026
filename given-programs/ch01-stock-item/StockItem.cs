#nullable disable
// Raktári termék. A szabály:
//   - rendelni kell, ha a készlet 5 db alatt van;
//   - annyit kell rendelni, hogy a készlet 15 db legyen;
//   - amiből nem kell rendelni, annál a rendelendő mennyiség 0.
public class StockItem
{
    public const int MinStock = 5;
    public const int TargetStock = 15;

    public string Name { get; }
    public int Stock { get; }

    public StockItem(string name, int stock)
    {
        Name = name;
        Stock = stock;
    }

    public bool NeedsOrder()
    {
        return Stock <= MinStock;
    }

    public int OrderAmount()
    {
        return TargetStock - Stock;
    }
}

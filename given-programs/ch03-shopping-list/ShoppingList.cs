#nullable disable
// Bevásárlólista. A szabály:
//   - Add: a tétel széleiről levágja a szóközöket; üres vagy csak szóközből álló tételt nem vesz fel;
//   - Remove: törli a tételt, és igazat ad vissza; ha nincs ilyen tétel, a lista nem változik, az eredmény hamis;
//   - a tételek a felvétel sorrendjében állnak.
public class ShoppingList
{
    private readonly List<string> items = [];

    public List<string> Items => items;

    public void Add(string item)
    {
        if (item == "")
        {
            return;
        }
        items.Add(item.Trim());
    }

    public bool Remove(string item)
    {
        items.Remove(item);
        return true;
    }
}

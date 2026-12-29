#nullable disable
// Bolti termék. A Remove előbb mindent ellenőriz, és csak a végén nyúl a készlethez.
public class Product
{
    public string Name { get; }
    public int UnitPrice { get; }
    public int Stock { get; private set; }

    public Product(string name, int unitPrice, int stock)
    {
        Name = name;
        UnitPrice = unitPrice;
        Stock = stock;
    }

    public void Remove(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "A mennyiség csak pozitív lehet.");
        }
        if (quantity > Stock)
        {
            throw new InvalidOperationException($"Csak {Stock} db {Name} van raktáron.");
        }
        Stock -= quantity;
    }
}

#nullable disable
// Pénztár. A sorrend fontos: előbb a készlet, utána a bevétel. Így egy elutasított eladásnak nem marad nyoma.
public class Register
{
    public int Revenue { get; private set; }
    public int SaleCount { get; private set; }

    public void Sell(Product product, int quantity)
    {
        product.Remove(quantity);               // ha nem lehet, kivételt dob, és innen már nem fut tovább
        Revenue += product.UnitPrice * quantity;
        SaleCount++;
    }
}

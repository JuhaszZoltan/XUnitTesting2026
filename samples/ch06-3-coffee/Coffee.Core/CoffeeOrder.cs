#nullable disable
namespace Coffee.Core;

// Kávérendelés: itt van az állapot és a szabály is (citrom csak teához jár). Az ablak ezt mutatja meg.
public class CoffeeOrder
{
    public const int CoffeePrice = 300;
    public const int CocoaPrice = 350;
    public const int TeaPrice = 250;
    public const int ExtraPrice = 50;

    public Drink Drink { get; private set; } = Drink.Coffee;
    public bool HasSugar { get; set; }
    public bool HasMilk { get; set; }
    public bool HasLemon { get; private set; }

    public bool CanHaveLemon => Drink == Drink.Tea;

    public void ChooseDrink(Drink drink)
    {
        Drink = drink;
        if (!CanHaveLemon)
        {
            // a teáról átváltva a citrom sem maradhat benne
            HasLemon = false;
        }
    }

    public void SetLemon(bool wanted)
    {
        if (wanted && !CanHaveLemon)
        {
            throw new InvalidOperationException("Citrom csak teához kérhető.");
        }
        HasLemon = wanted;
    }

    public int Total
    {
        get
        {
            // alapár az ital szerint; a feltétek egységesen 50 Ft-ba kerülnek
            int total = Drink switch
            {
                Drink.Coffee => CoffeePrice,
                Drink.Cocoa => CocoaPrice,
                _ => TeaPrice,
            };
            total += HasSugar ? ExtraPrice : 0;
            total += HasMilk ? ExtraPrice : 0;
            total += HasLemon ? ExtraPrice : 0;
            return total;
        }
    }
}

#nullable disable
// Víztartály. A Fill vagy az egész mennyiséget betölti, vagy semmit; az eredmény megmondja, melyik történt.
public class WaterTank
{
    public int Capacity { get; }
    public int Liters { get; private set; }

    public WaterTank(int capacity)
    {
        Capacity = capacity;
    }

    public bool Fill(int liters)                       // csak akkor tölt, ha az egész belefér
    {
        if (Liters + liters > Capacity)
        {
            return false;
        }
        Liters += liters;
        return true;
    }
}

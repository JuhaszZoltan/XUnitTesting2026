#nullable disable
// Vízforraló: két különböző hiba, két különböző kivétel.
public class Kettle
{
    public const int CapacityMl = 1700;

    public int WaterMl { get; private set; }

    public void Fill(int ml)
    {
        if (ml <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ml), ml, "Csak pozitív mennyiség tölthető.");
        }
        if (WaterMl + ml > CapacityMl)
        {
            throw new InvalidOperationException($"Legfeljebb {CapacityMl - WaterMl} ml fér még bele.");
        }
        WaterMl += ml;
    }
}

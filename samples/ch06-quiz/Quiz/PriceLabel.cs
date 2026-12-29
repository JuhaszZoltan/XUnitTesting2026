#nullable disable
using System.Globalization;

// A „Zöld vagy piros?” kérdés osztálya: ugyanaz a szám, háromféle formázással.
public static class PriceLabel
{
    private static readonly CultureInfo Hungarian = new("hu-HU");

    public static string Unit(double price) => price.ToString("F1", Hungarian);

    public static string Local(double price) => price.ToString("F1");

    public static string Grouped(int price) => price.ToString("N0", Hungarian);
}

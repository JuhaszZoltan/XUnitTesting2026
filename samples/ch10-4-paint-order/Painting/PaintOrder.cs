#nullable disable
namespace Painting;

// Festékrendelés. Van benne egy hiba, amelyet a százszázalékos lefedettség sem mutat meg.
public static class PaintOrder
{
    public const int SquareMetersPerCan = 8;

    // hány doboz festék kell; legalább egyet mindig venni kell
    public static int Cans(int squareMeters, bool twoCoats)
    {
        if (twoCoats)
        {
            squareMeters *= 2;
        }
        int cans = squareMeters / SquareMetersPerCan;
        if (cans < 1)
        {
            cans = 1;
        }
        return cans;
    }
}

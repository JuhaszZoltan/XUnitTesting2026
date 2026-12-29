#nullable disable
// Mértékegységek: double, mert a mérés úgyis közelítő. Tesztben tizedesjegyre kerekítve hasonlítjuk.
public static class UnitConverter
{
    private const double KmPerMile = 1.609344;

    public static double KmToMiles(double km)
    {
        return km / KmPerMile;
    }

    public static double CelsiusToFahrenheit(double celsius)
    {
        return celsius * 1.8 + 32;
    }
}

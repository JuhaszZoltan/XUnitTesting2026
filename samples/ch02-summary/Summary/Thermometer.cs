#nullable disable
// A víz halmazállapota és egy napi átlag: egész határokhoz és tört eredményhez is kell teszt.
public static class Thermometer
{
    // -273 °C alatt nincs hőmérséklet; 0 °C-ig jég, 1–99 °C között víz, 100 °C-tól gőz
    public static string StateOfWater(int celsius)
    {
        if (celsius < -273)
        {
            return "nincs ilyen";
        }
        if (celsius <= 0)
        {
            return "jég";
        }
        return celsius < 100 ? "víz" : "gőz";
    }

    public static double Average(double morning, double noon, double evening)
    {
        return (morning + noon + evening) / 3;
    }
}

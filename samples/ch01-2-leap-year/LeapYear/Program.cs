#nullable disable
// 1.1 feladat: teszt keretrendszer nélkül. Az elvárt értéket a naptárból tudjuk, nem a programból.
Check("2024: néggyel osztható", 29, YearCalculator.FebruaryDays(2024));
Check("2026: néggyel nem osztható", 28, YearCalculator.FebruaryDays(2026));
Check("1900: százzal is osztható", 28, YearCalculator.FebruaryDays(1900));
Check("2000: 400-zal is osztható", 29, YearCalculator.FebruaryDays(2000));

static void Check(string name, int expected, int actual)
{
    if (expected == actual)
    {
        Console.WriteLine($"rendben  {name}");
    }
    else
    {
        Console.WriteLine($"HIBA     {name}: elvárt {expected}, tényleges {actual}");
    }
}

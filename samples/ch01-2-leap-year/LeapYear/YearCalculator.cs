#nullable disable
// Szökőév: a néggyel osztható évek, kivéve a százzal oszthatókat; a 400-zal oszthatók mégis szökőévek.
public static class YearCalculator
{
    public static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
    }

    public static int FebruaryDays(int year)
    {
        return IsLeapYear(year) ? 29 : 28;
    }
}

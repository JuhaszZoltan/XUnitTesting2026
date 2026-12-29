#nullable disable
namespace Garden;

// Öntözőrendszer: eső után és hidegben nem öntöz, melegben tovább, gyepnél öt perccel többet.
public static class Irrigation
{
    // hány percig menjen ma az öntöző
    public static int Minutes(int temperature, bool rainedToday, bool isLawn)
    {
        if (rainedToday || temperature < 10)
        {
            return 0;
        }

        int minutes = temperature >= 30 ? 20 : 10;
        if (isLawn)
        {
            minutes += 5;
        }
        return minutes;
    }
}

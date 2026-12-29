#nullable disable
// Témazáró osztályzása (2.1 és 2.2 feladat): 43 ponttól 2, 58-tól 3, 73-tól 4, 88-tól 5.
// A feltételek felülről lefelé haladnak, ezért elég az alsó határt nézni.
public static class Grader
{
    public static int GradeFor(int points)          // 0: érvénytelen pontszám, nincs jegy
    {
        if (points < 0 || points > 100)
        {
            return 0;
        }
        if (points >= 88)
        {
            return 5;
        }
        if (points >= 73)
        {
            return 4;
        }
        if (points >= 58)
        {
            return 3;
        }
        if (points >= 43)
        {
            return 2;
        }
        return 1;
    }
}

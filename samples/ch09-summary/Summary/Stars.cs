#nullable disable
// Értékelés csillagokkal; a program a tesztek után készült.
public static class Stars
{
    public static string Of(int rating)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rating, 0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rating, 5);
        return new string('*', rating) + new string('-', 5 - rating);
    }
}

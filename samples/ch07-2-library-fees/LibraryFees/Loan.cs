#nullable disable
// Könyvtári késedelmi díj: naponta 50 Ft, legfeljebb 2000 Ft. A mai napot paraméterben kapja, nem az órától kérdezi.
public class Loan
{
    public const int FeePerDay = 50;
    public const int MaxFee = 2000;

    public string Title { get; }
    public DateOnly Due { get; }                       // eddig kell visszahozni

    public Loan(string title, DateOnly due)
    {
        Title = title;
        Due = due;
    }

    public int LateFee(DateOnly today)
    {
        int daysLate = today.DayNumber - Due.DayNumber;
        if (daysLate <= 0)
        {
            return 0;
        }
        return Math.Min(daysLate * FeePerDay, MaxFee);
    }
}

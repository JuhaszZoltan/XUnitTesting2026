#nullable disable
namespace GameClub.Core;

public class Loan
{
    public const int LoanDays = 14;
    public const int ExtensionDays = 7;
    public const int FeePerDay = 50;
    public const int MaxFee = 1500;

    public Game Game { get; }
    public Member Member { get; }
    public DateOnly DueDate { get; private set; }
    public bool IsExtended { get; private set; }

    public Loan(Game game, Member member, DateOnly start)
    {
        Game = game;
        Member = member;
        DueDate = start.AddDays(LoanDays);
    }

    public void Extend(DateOnly today)
    {
        if (IsExtended)
        {
            throw new InvalidOperationException("A kölcsönzés csak egyszer hosszabbítható.");
        }
        DueDate = DueDate.AddDays(ExtensionDays);
        IsExtended = true;
    }

    public int FeeOn(DateOnly returned)
    {
        int lateDays = returned.DayNumber - DueDate.DayNumber;
        if (lateDays <= 0)
        {
            return 0;
        }
        return lateDays * FeePerDay;
    }
}

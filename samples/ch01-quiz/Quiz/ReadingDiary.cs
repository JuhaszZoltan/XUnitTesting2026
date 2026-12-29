#nullable disable
// A „Zöld vagy piros?” kérdés osztálya; hiba is lehet benne.
public class ReadingDiary
{
    public const int WeeklyGoal = 100;

    public int Pages { get; private set; }

    public void Read(int pages)
    {
        Pages = Pages + pages;
    }

    public bool IsGoalReached()
    {
        return Pages > WeeklyGoal;
    }

    public int Missing()
    {
        return WeeklyGoal - Pages;
    }
}

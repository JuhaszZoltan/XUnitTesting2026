#nullable disable
// A „Zöld vagy piros?” kérdés osztálya. A Boards minden eredményjelzőé közösen.
public class Scoreboard
{
    public static int Boards { get; private set; }

    public int Home { get; private set; }
    public int Away { get; private set; }

    public Scoreboard()
    {
        Boards++;
    }

    public void HomeGoal()
    {
        Home++;
    }

    public void AwayGoal()
    {
        Away++;
    }
}

#nullable disable
// Kockajáték: aki hatost dob, újra dob, amíg el nem éri a 20 pontot. A kockát kívülről, a konstruktorban kapja.
public class Game
{
    public const int Goal = 20;

    private readonly IDice dice;
    private readonly List<string> players;
    private readonly int[] scores;
    private int current;

    public string Winner { get; private set; }

    public Game(IDice dice, List<string> players)
    {
        this.dice = dice;
        this.players = players;
        // minden játékos nulla ponttal indul
        scores = new int[players.Count];
    }

    public int ScoreOf(string player)
    {
        return scores[players.IndexOf(player)];
    }

    // egy játékos köre: hatos után újra dob, amíg el nem éri a célt
    public void PlayTurn()
    {
        if (Winner != null)
        {
            throw new InvalidOperationException("A játéknak már vége.");
        }

        int roll;
        do
        {
            roll = dice.Roll();
            scores[current] += roll;
        }
        while (roll == 6 && scores[current] < Goal);

        if (scores[current] >= Goal)
        {
            Winner = players[current];
        }
        // a következő játékos jön; az utolsó után újra az első
        current = (current + 1) % players.Count;
    }
}

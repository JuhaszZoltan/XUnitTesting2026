#nullable disable
namespace DiceGame.Tests;

// Az első teszt; a többi négyhez a jegyzet megadja a dobássorozatot.
public class GameTests
{
    // rövidebb tesztek: a dobások elég a segédmetódusnak átadni
    private static Game NewGame(params int[] rolls)
    {
        return new Game(new ScriptedDice(rolls), ["Anna", "Bence"]);
    }

    [Fact]
    public void PlayTurn_NoSix_RollsOnce()
    {
        Game game = NewGame(4, 5);

        game.PlayTurn();

        Assert.Equal(4, game.ScoreOf("Anna"));
        Assert.Equal(0, game.ScoreOf("Bence"));
    }
}

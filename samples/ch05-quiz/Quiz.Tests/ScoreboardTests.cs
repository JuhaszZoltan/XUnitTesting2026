#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class ScoreboardTests
{
    private readonly Scoreboard board = new();

    public ScoreboardTests()
    {
        board.HomeGoal();
    }

    [Fact]
    public void A()
    {
        Assert.Equal(1, board.Home);
    }

    [Fact]
    public void B()
    {
        board.HomeGoal();

        Assert.Equal(2, board.Home);
    }

    [Fact]
    public void C()
    {
        Assert.Equal(0, board.Home);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void D(int goals)
    {
        for (int i = 0; i < goals; i++)
        {
            board.AwayGoal();
        }

        Assert.Equal(goals, board.Away);
    }

    [Fact]
    public void E()
    {
        Assert.Equal(1, Scoreboard.Boards);
    }
}

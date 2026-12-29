#nullable disable
namespace BoardGames.Tests;

// Oda és vissza: amit elmentettünk, azt kell visszakapnunk.
public class BoardGameStoreTests
{
    private static readonly List<BoardGame> Games =
    [
        new("Betűvihar", 2, 8, 20, 4990, 6.5),
        new("Piaci Nap", 2, 4, 30, 6490, 7),
    ];

    [Fact]
    public void SaveThenLoad_ReturnsSameGames()
    {
        StringWriter writer = new();
        BoardGameStore.Save(writer, Games);

        List<BoardGame> loaded = BoardGameStore.Load(new StringReader(writer.ToString()));

        Assert.Equal(Games, loaded);
    }
}

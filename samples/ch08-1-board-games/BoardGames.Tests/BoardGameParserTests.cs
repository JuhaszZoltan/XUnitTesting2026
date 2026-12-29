#nullable disable
namespace BoardGames.Tests;

// A legegyszerűbb eset. A többi három tesztet a 8.1 feladat írja le.
public class BoardGameParserTests
{
    [Fact]
    public void ParseLines_NoLines_IsEmpty()
    {
        Assert.Empty(BoardGameParser.ParseLines([]));
    }
}

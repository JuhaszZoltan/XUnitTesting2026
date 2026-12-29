#nullable disable
namespace Summary.Tests;

// A 8. fejezet mintái: fájl helyett StringReader.
public class HighScoresTests
{
    [Fact]
    public void TopNames_ThreeScores_ReturnsBestTwo()
    {
        StringReader reader = new("Anna;120\nBence;310\nCsilla;250\n");

        Assert.Equal(["Bence", "Csilla"], HighScores.TopNames(reader, 2));
    }

    [Fact]
    public void TopNames_EmptyFile_IsEmpty()
    {
        Assert.Empty(HighScores.TopNames(new StringReader(""), 3));
    }
}

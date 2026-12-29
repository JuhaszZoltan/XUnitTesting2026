#nullable disable
namespace BoardGames.Tests;

// Integrációs tesztek: igazi fájllal dolgoznak, saját ideiglenes mappában, amelyet a Dispose töröl.
[Trait("Category", "Integration")]
public class BoardGameFileTests : IDisposable
{
    private readonly DirectoryInfo folder;
    private readonly BoardGameFile file;

    public BoardGameFileTests()
    {
        folder = Directory.CreateTempSubdirectory("boardgames-");
        file = new BoardGameFile(Path.Combine(folder.FullName, "games.csv"));
    }

    public void Dispose()
    {
        folder.Delete(recursive: true);
    }

    [Fact]
    public void Load_NoFile_IsEmpty()
    {
        Assert.Empty(file.Load());
    }

    [Fact]
    public void Load_SampleFile_HasThreeGames()
    {
        // a data mappa a fordításkor a lefordított tesztek mellé kerül
        BoardGameFile sample = new(Path.Combine(AppContext.BaseDirectory, "data", "games.csv"));

        Assert.Equal(3, sample.Load().Count);
    }
}

#nullable disable
namespace Music.Tests;

// A jó sor. A rossz sorokat a feladat sorolja fel.
public class AlbumParserTests
{
    [Fact]
    public void FromCsv_ValidLine_FillsEveryProperty()
    {
        Album album = AlbumParser.FromCsv("Hazafelé;Borostyán;2019;41");

        Assert.Equal("Hazafelé", album.Title);
        Assert.Equal("Borostyán", album.Performer);
        Assert.Equal(2019, album.Year);
        Assert.Equal(41, album.Minutes);
    }
}

#nullable disable
namespace Summary.Tests;

// A 3. fejezet mintái: szöveg, lista, null.
public class PlaylistTests
{
    [Fact]
    public void NewPlaylist_IsEmpty()
    {
        Playlist playlist = new();

        Assert.Empty(playlist.Titles);
        Assert.Null(playlist.First());
    }

    [Fact]
    public void Add_TwoTitles_KeepsOrder()
    {
        Playlist playlist = new();
        playlist.Add("Papírhajó");
        playlist.Add("Két megálló");

        List<string> expected = ["Papírhajó", "Két megálló"];
        Assert.Equal(expected, playlist.Titles);                  // lista: elemek és sorrend
        Assert.StartsWith("2 szám", playlist.Describe());         // szöveg eleje
        Assert.Contains("Két megálló", playlist.Describe());      // szövegrészlet
    }
}

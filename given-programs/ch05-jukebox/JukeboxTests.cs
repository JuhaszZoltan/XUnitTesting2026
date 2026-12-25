#nullable disable
namespace Music.Tests;

public class JukeboxTests
{
    private static readonly Jukebox jukebox = new();

    [Fact]
    public void Test1_NewJukebox_HasNoCredit()
    {
        Assert.Equal(0, jukebox.Credit);
    }

    [Fact]
    public void Test2_Insert_IncreasesCredit()
    {
        jukebox.Insert(200);

        Assert.Equal(200, jukebox.Credit);
    }

    [Fact]
    public void Test3_Play_DecreasesCredit()
    {
        jukebox.Play("Papírhajó");

        Assert.Equal(100, jukebox.Credit);
    }

    [Fact]
    public void Test4_Play_TitleIsRemembered()
    {
        jukebox.Play("Két megálló");

        List<string> expected = ["Papírhajó", "Két megálló"];
        Assert.Equal(expected, jukebox.Played);
    }

    [Fact]
    public void Test5_Play_NoCredit_IsRefused()
    {
        Assert.False(jukebox.Play("Glass"));
    }
}

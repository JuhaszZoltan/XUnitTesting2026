#nullable disable
namespace Diary.Tests;

// IDisposable: a Dispose minden teszt után lefut, és kitakarítja, amit a teszt létrehozott.
public class DiaryFileTests : IDisposable
{
    private readonly string path;
    private readonly DiaryFile diary;

    public DiaryFileTests()                          // minden teszt előtt
    {
        // a Guid miatt minden teszt más fájlnévvel dolgozik
        path = Path.Combine(Path.GetTempPath(), $"diary-{Guid.NewGuid()}.txt");
        diary = new DiaryFile(path);
    }

    public void Dispose()                            // minden teszt után, a piros után is
    {
        File.Delete(path);
    }

    [Fact]
    public void ReadAll_NoFileYet_IsEmpty()
    {
        Assert.Empty(diary.ReadAll());
    }
}

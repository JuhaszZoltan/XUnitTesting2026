#nullable disable
using Xunit.Abstractions;

namespace SpellChecker.Tests;

// IClassFixture: a szótár egyszer készül el, és az osztály összes tesztje ugyanazt kapja. Csak akkor jó, ha a tesztek nem módosítják.
public class WordListTests : IClassFixture<WordList>
{
    private readonly WordList words;
    private readonly ITestOutputHelper output;

    public WordListTests(WordList words, ITestOutputHelper output)
    {
        this.words = words;
        this.output = output;
    }

    [Fact]
    public void IsKnown_WordInList_IsTrue()
    {
        Assert.True(words.IsKnown("alma"));
    }

    [Fact]
    public void Count_IsThree()
    {
        output.WriteLine($"A szótárban {words.Count} szó van.");

        Assert.Equal(3, words.Count);
    }
}

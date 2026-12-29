#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class QuizTests
{
    [Fact]
    public void A()
    {
        List<int> expected = [3, 1, 2];
        List<int> actual = [1, 2, 3];
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void B()
    {
        Assert.Equal("Tüskevár", "tüskevár");
    }

    [Fact]
    public void C()
    {
        Book first = new("Tüskevár", "Fekete István", 1957);
        Book second = new("Tüskevár", "Fekete István", 1957);
        Assert.Equal(first, second);
    }

    [Fact]
    public void D()
    {
        Book first = new("Tüskevár", "Fekete István", 1957);
        Book second = first;
        second.Borrow();
        Assert.Same(first, second);
        Assert.True(first.IsBorrowed);
    }

    [Fact]
    public void E()
    {
        List<string> names = [""];
        Assert.Empty(names);
    }

    [Fact]
    public void F()
    {
        Assert.Contains("vár", "Tüskevár");
    }
}

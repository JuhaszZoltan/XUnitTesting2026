#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class TodoFileTests
{
    private static List<TodoItem> SaveThenLoad(List<TodoItem> items)
    {
        return TodoFile.Load(new StringReader(TodoFile.Save(items)));
    }

    [Fact]
    public void A() => Assert.Equal("tej;False\nkenyér;True", TodoFile.Save([new("tej", false), new("kenyér", true)]));

    [Fact]
    public void B()
    {
        List<TodoItem> items = [new("tej", false)];

        Assert.Equal(items, SaveThenLoad(items));
    }

    [Fact]
    public void C()
    {
        TodoItem item = Assert.Single(SaveThenLoad([new("tej", true)]));

        Assert.Equal("tej", item.Text);
        Assert.True(item.Done);
    }

    [Fact]
    public void D() => Assert.Single(SaveThenLoad([new("kenyér; vaj", false)]));

    [Fact]
    public void E() => Assert.Empty(SaveThenLoad([]));

    [Fact]
    public void F() => Assert.Single(TodoFile.Load(new StringReader("tej;False\n\n")));
}

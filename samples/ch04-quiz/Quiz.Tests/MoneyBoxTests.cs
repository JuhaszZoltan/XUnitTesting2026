#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class MoneyBoxTests
{
    [Fact]
    public void A()
    {
        MoneyBox box = new();

        Assert.Throws<ArgumentException>(() => box.Put(0));
    }

    [Fact]
    public void B()
    {
        MoneyBox box = new();

        Assert.ThrowsAny<ArgumentException>(() => box.Put(0));
    }

    [Fact]
    public void C()
    {
        MoneyBox box = new();
        box.Put(200);

        Assert.Throws<InvalidOperationException>(() => box.Take(200));
    }

    [Fact]
    public void D()
    {
        MoneyBox box = new();
        box.Put(200);

        Assert.Throws<InvalidOperationException>(() => box.Take(300));
        Assert.Equal(200, box.Amount);
    }

    [Fact]
    public void E()
    {
        MoneyBox box = new();
        box.Put(-100);

        Assert.Throws<ArgumentOutOfRangeException>(() => box.Put(0));
    }

    [Fact]
    public void F()
    {
        MoneyBox box = new();
        box.Put(200);

        box.Take(200);
    }
}

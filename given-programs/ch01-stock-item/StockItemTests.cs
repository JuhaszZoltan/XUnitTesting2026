#nullable disable
namespace StockRoom.Tests;

public class StockItemTests
{
    [Fact]
    public void NeedsOrder_BelowMinimum_IsTrue()
    {
        StockItem item = new("vonalzó", 4);

        Assert.True(item.NeedsOrder());
    }

    [Fact]
    public void NeedsOrder_ExactlyMinimum_IsFalse()
    {
        StockItem item = new("olló", 5);

        Assert.False(item.NeedsOrder());
    }

    [Fact]
    public void OrderAmount_BelowMinimum_FillsUpTo15()
    {
        StockItem item = new("golyóstoll", 3);

        Assert.Equal(12, item.OrderAmount());
    }

    [Fact]
    public void OrderAmount_EmptyStock_Is15()
    {
        StockItem item = new("radír", 0);

        Assert.Equal(15, item.OrderAmount());
    }

    [Fact]
    public void OrderAmount_EnoughStock_IsZero()
    {
        StockItem item = new("füzet", 17);

        Assert.Equal(0, item.OrderAmount());
    }
}

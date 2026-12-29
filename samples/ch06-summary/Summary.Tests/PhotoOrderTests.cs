#nullable disable
namespace Summary.Tests;

// A 6. fejezet mintái.
public class PhotoOrderTests
{
    private readonly PhotoOrder order = new();

    [Theory]
    [InlineData(1, 90)]
    [InlineData(49, 4410)]
    [InlineData(50, 3000)]
    public void Total_OneBatch_UsesRightPrice(int photos, int expected)
    {
        order.Add(photos);

        Assert.Equal(expected, order.Total);
    }

    [Fact]
    public void Total_TwoBatches_ReachDiscountTogether()
    {
        order.Add(30);
        order.Add(20);

        Assert.Equal(3000, order.Total);
    }
}

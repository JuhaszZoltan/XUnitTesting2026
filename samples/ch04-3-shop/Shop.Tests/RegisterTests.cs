#nullable disable
namespace Shop.Tests;

// A kivétel után azt is megnézzük, hogy sem a pénztár, sem a készlet nem változott.
public class RegisterTests
{
    [Fact]
    public void Sell_NotEnoughStock_NothingChanges()
    {
        Product bread = new("kenyér", 890, 10);
        Register register = new();
        register.Sell(bread, 4);

        Assert.Throws<InvalidOperationException>(() => register.Sell(bread, 8));

        Assert.Multiple(
            () => Assert.Equal(3560, register.Revenue),
            () => Assert.Equal(1, register.SaleCount),
            () => Assert.Equal(6, bread.Stock));
    }
}

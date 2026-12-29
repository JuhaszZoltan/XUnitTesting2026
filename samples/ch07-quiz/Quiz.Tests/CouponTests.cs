#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class CouponTests
{
    [Fact]
    public void A() => Assert.True(new Coupon(new DateTime(2027, 6, 30)).IsValid);

    [Fact]
    public void B() => Assert.True(new Coupon(DateTime.Today).IsValid);

    [Fact]
    public void C() => Assert.InRange(new Random().Next(1, 7), 1, 6);

    [Fact]
    public void D() => Assert.NotEqual(new Random().Next(1, 7), new Random().Next(1, 7));

    [Fact]
    public void E() => Assert.Equal(new Random(5).Next(1, 7), new Random(5).Next(1, 7));
}

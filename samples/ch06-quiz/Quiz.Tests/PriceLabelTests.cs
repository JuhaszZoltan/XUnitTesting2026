#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class PriceLabelTests
{
    [Fact]
    public void A() => Assert.Equal("12,5", PriceLabel.Unit(12.5));

    [Fact]
    public void B() => Assert.Equal("12,5", PriceLabel.Local(12.5));

    [Fact]
    public void C() => Assert.Equal("1 250 000", PriceLabel.Grouped(1250000));

    [Fact]
    public void D() => Assert.Equal(12.5, double.Parse("12.5"));

    [Fact]
    public void E() => Assert.Equal("90", PriceLabel.Unit(90));
}

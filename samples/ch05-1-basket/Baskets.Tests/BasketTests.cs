#nullable disable
namespace Baskets.Tests;

// Közös előkészítés: a konstruktor minden teszt előtt lefut, így mindegyik saját, kéttételes kosárral indul.
public class BasketTests
{
    private readonly Basket basket;

    public BasketTests()                        // minden teszt előtt lefut
    {
        basket = new Basket();
        basket.Add(500);
        basket.Add(300);
    }

    [Fact]
    public void Clear_RemovesEveryItem()
    {
        basket.Clear();

        Assert.Equal(0, basket.Count);
        Assert.Equal(0, basket.Total);
    }
}

#nullable disable
using Coffee.Core;

namespace Coffee.Tests;

// A mező is minden teszthez újra létrejön, mint a konstruktorban készített objektum.
public class CoffeeOrderTests
{
    private readonly CoffeeOrder order = new();

    [Theory]
    [InlineData(Drink.Coffee, 300)]
    [InlineData(Drink.Cocoa, 350)]
    [InlineData(Drink.Tea, 250)]
    public void Total_DrinkOnly_IsDrinkPrice(Drink drink, int expected)
    {
        order.ChooseDrink(drink);

        Assert.Equal(expected, order.Total);
    }
}

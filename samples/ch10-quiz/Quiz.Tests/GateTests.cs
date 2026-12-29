#nullable disable
namespace Quiz.Tests;

// Előbb gondold végig, melyik teszt lesz zöld, és melyik piros! Csak utána futtasd.
public class GateTests
{
    [Fact]
    public void A_NoCard_CannotEnter()
    {
        Assert.False(Gate.CanEnter("", 12));
    }

    [Fact]
    public void B_CardAtNight_CannotEnter()
    {
        Assert.False(Gate.CanEnter("K-17", 23));
    }

    [Fact]
    public void C_CardAtNoon_CanEnter()
    {
        Assert.True(Gate.CanEnter("K-17", 12));
    }
}

#nullable disable
namespace Painting.Tests;

// Minden sor és minden ág lefut, minden teszt zöld, a program mégis rossz.
public class PaintOrderTests
{
    [Theory]
    [InlineData(16, false, 2)]
    [InlineData(16, true, 4)]
    [InlineData(4, false, 1)]
    public void Cans_Area_ReturnsCount(int squareMeters, bool twoCoats, int expected)
    {
        Assert.Equal(expected, PaintOrder.Cans(squareMeters, twoCoats));
    }
}

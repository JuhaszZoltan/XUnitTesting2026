#nullable disable
namespace Converters.Tests;

// A harmadik paraméter: hány tizedesjegyig egyezzen a két érték.
public class UnitConverterTests
{
    [Theory]
    [InlineData(100, 62.14)]
    public void KmToMiles_ReturnsMiles(double km, double expected)
    {
        Assert.Equal(expected, UnitConverter.KmToMiles(km), 2);
    }
}

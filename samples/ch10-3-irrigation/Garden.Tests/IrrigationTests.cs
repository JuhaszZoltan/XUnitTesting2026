#nullable disable
namespace Garden.Tests;

// Egyetlen eset, mérésre: mekkora részét futtatja le a programnak?
public class IrrigationTests
{
    [Theory]
    [InlineData(35, false, true, 25)]
    public void Minutes_Weather_ReturnsTime(int temperature, bool rainedToday, bool isLawn, int expected)
    {
        Assert.Equal(expected, Irrigation.Minutes(temperature, rainedToday, isLawn));
    }
}

#nullable disable
namespace Summary.Tests;

// A 2. fejezet mintái: adatsorok, határértékek, tört számok összehasonlítása.
public class ThermometerTests
{
    [Theory]                                             // egy teszt, több adatsor
    [InlineData(-274, "nincs ilyen")]                    // minden határ mindkét oldala
    [InlineData(-273, "jég")]
    [InlineData(0, "jég")]
    [InlineData(1, "víz")]
    [InlineData(99, "víz")]
    [InlineData(100, "gőz")]
    public void StateOfWater_Boundaries(int celsius, string expected)
    {
        Assert.Equal(expected, Thermometer.StateOfWater(celsius));
    }

    [Fact]
    public void Average_ThreeValues()
    {
        Assert.Equal(4.67, Thermometer.Average(2, 7, 5), 2);   // tört szám: két tizedesjegyig
    }
}

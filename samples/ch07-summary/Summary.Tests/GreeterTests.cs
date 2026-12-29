#nullable disable
namespace Summary.Tests;

// A 7. fejezet mintái: próbaóra és határértékek.
public class GreeterTests
{
    [Theory]
    [InlineData(9, 59, "Jó reggelt, Anna!")]
    [InlineData(10, 0, "Jó napot, Anna!")]
    [InlineData(17, 59, "Jó napot, Anna!")]
    [InlineData(18, 0, "Jó estét, Anna!")]
    public void Greet_DependsOnTime(int hour, int minute, string expected)
    {
        Greeter greeter = new(new FakeClock(2027, 1, 14, hour, minute));

        Assert.Equal(expected, greeter.Greet("Anna"));
    }
}
